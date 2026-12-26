using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Codezerg.DirectHtml.Analyzers;

/// <summary>
/// DH0003: a mistake in the HTML of <c>h.markup($"...")</c>. To C# it is only text, so this reads it as a browser would, and finds
/// elements that aren't closed, names that don't exist, and values in places where encoding doesn't make them safe.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class MarkupAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: "DH0003",
        title: "A mistake in the HTML of h.markup",
        messageFormat: "{0}",
        category: "DirectHtml",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        helpLinkUri: "https://github.com/codezerg/DirectHtml#or-write-html");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.RegisterCompilationStartAction(start =>
        {
            var html = start.Compilation.GetTypeByMetadataName("Codezerg.DirectHtml.Html");
            var markup = start.Compilation.GetTypeByMetadataName("Codezerg.DirectHtml.Html+Markup");
            var attr = start.Compilation.GetTypeByMetadataName("Codezerg.DirectHtml.Attr");
            if (html == null || markup == null || attr == null)
                return;

            // Every element is a function of Html, so there is no second list to keep.
            var elements = html.GetMembers().OfType<IMethodSymbol>()
                .Where(m => char.IsLower(m.Name[0]) && !(m.Name is "text" or "raw" or "comment" or "tag" or "markup" or "each"))
                .Select(m => m.Name).ToImmutableHashSet(StringComparer.OrdinalIgnoreCase)
                .Union(Obsolete);

            start.RegisterOperationAction(operation =>
            {
                if (SymbolEqualityComparer.Default.Equals(operation.Operation.Type, markup))
                    new Reader(operation, elements, attr).Read();
            }, OperationKind.InterpolatedStringHandlerCreation);
        });
    }

    // Not in the standard any more, but browsers know them and emails need them.
    private static readonly string[] Obsolete =
        { "acronym", "applet", "basefont", "bgsound", "big", "center", "dir", "font", "frame", "frameset", "marquee", "nobr", "noframes", "param", "strike", "tt" };

    private static readonly HashSet<string> Void = new(StringComparer.OrdinalIgnoreCase)
        { "area", "base", "basefont", "bgsound", "br", "col", "embed", "frame", "hr", "img", "input", "link", "meta", "param", "source", "track", "wbr" };

    // Attributes that are JavaScript: onclick, hx-on:click, and @click and x-on:click of Alpine and Vue.
    private static readonly string[] JavaScript = { "on", "hx-on", "@", "x-on:", "v-on:" };

    private sealed class Reader
    {
        // Stands for a hole in the HTML.
        private const char Hole = '\uE000';

        private readonly OperationAnalysisContext _context;
        private readonly ImmutableHashSet<string> _elements;
        private readonly INamedTypeSymbol _attr;

        private readonly string _html;
        private readonly List<int> _places = new();
        private readonly Dictionary<int, InterpolationSyntax> _holes = new();
        private readonly List<(string Name, int Start)> _open = new();

        public Reader(OperationAnalysisContext context, ImmutableHashSet<string> elements, INamedTypeSymbol attr)
        {
            _context = context;
            _elements = elements;
            _attr = attr;

            var html = new StringBuilder();
            foreach (var text in context.Operation.Syntax.DescendantNodesAndSelf(node => node is not InterpolationSyntax).OfType<InterpolatedStringExpressionSyntax>())
            {
                foreach (var part in text.Contents)
                {
                    if (part is InterpolationSyntax hole)
                    {
                        _holes[html.Length] = hole;
                        html.Append(Hole);
                        _places.Add(hole.SpanStart);
                    }
                    else if (part is InterpolatedStringTextSyntax literal)
                    {
                        AddLiteral(html, literal.TextToken, text.StringStartToken.Text);
                    }
                }
            }
            _html = html.ToString();
        }

        // Keeps where each character is in the code, so that an error can point at it.
        private void AddLiteral(StringBuilder html, SyntaxToken token, string start)
        {
            bool raw = start.Contains("\"\"\""), verbatim = start.Contains("@");
            if (raw || token.Text.Length == token.ValueText.Length)
            {
                html.Append(token.Text);
                for (int i = 0; i < token.Text.Length; i++)
                    _places.Add(token.SpanStart + i);
                return;
            }

            // \" and "" are one character. A longer escape shifts the rest a little, which only moves the red line.
            html.Append(token.ValueText);
            for (int i = 0, at = 0; i < token.ValueText.Length; i++)
            {
                _places.Add(token.SpanStart + Math.Min(at, token.Text.Length - 1));
                at += at < token.Text.Length && token.Text[at] == (verbatim ? '"' : '\\') ? 2 : 1;
            }
        }

        public void Read()
        {
            int i = 0;
            while (i >= 0 && i < _html.Length)
            {
                if (_html[i] == Hole)
                    InText(i++);
                else if (_html[i] != '<')
                    i++;
                else if (StartsWith(i, "<!--"))
                    i = Skip(i, "-->", "This comment isn't closed. Write --> at its end.");
                else if (StartsWith(i, "<!"))
                    i = Skip(i, ">", "This has no > at its end.");
                else if (At(i + 1) == Hole || At(i + 1) == '/' && At(i + 2) == Hole)
                    i = Stop(i, "The name of an element can't be a value. Write h.tag(name, ...). For a < in the text, write &lt;.");
                else if (IsLetter(At(i + 1)))
                    i = StartTag(i);
                else if (At(i + 1) == '/' && IsLetter(At(i + 2)))
                    i = EndTag(i);
                else
                    i++;
            }

            // After a mistake that ended the reading, what is open says nothing.
            if (i < 0)
                return;
            foreach (var (name, start) in _open)
                Report(start, name.Length + 1, $"<{name}> isn't closed. What a markup opens, it closes: write </{name}>. To leave it open, use a block: using (h.{name}(...)) {{ ... }}.");
        }

        private int StartTag(int start)
        {
            int i = start + 1;
            while (i < _html.Length && !(char.IsWhiteSpace(_html[i]) || _html[i] is '/' or '>' or Hole or '<'))
                i++;
            var name = _html.Substring(start + 1, i - start - 1);
            if (At(i) == Hole && !IsAttribute(_holes[i]))
                return Stop(start, "The name of an element can't be a value. Write h.tag(name, ...).");

            bool foreign = name is "svg" or "math" || _open.Any(o => o.Name is "svg" or "math");
            if (!foreign && !name.Contains("-") && !_elements.Contains(name))
                Report(start, name.Length + 1, $"<{name}> isn't an HTML element.");

            var attributes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool closesItself = false;
            while (true)
            {
                while (i < _html.Length && (char.IsWhiteSpace(_html[i]) || _html[i] == '/'))
                    closesItself = _html[i++] == '/';
                if (i == _html.Length || _html[i] == '<')
                    return Stop(start, $"<{name}> has no > at the end of its tag.");
                if (_html[i] == '>')
                    break;
                closesItself = false;

                if (_html[i] == Hole)
                {
                    if (!IsAttribute(_holes[i]))
                        ReportHole(i, "A value by itself in a tag could add attributes of its own. Write an attribute, name=\"{value}\", or a function, {_disabled(isLocked)}.");
                    else if (_holes[i].Expression is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: var function } }
                        && !(function is "_attr" or "_data" or "_aria" or "_hx_on" or "_hx_status") && !attributes.Add(function.TrimStart('_').Replace('_', '-')))
                        ReportHole(i, Twice(function.TrimStart('_').Replace('_', '-')));
                    i++;
                    continue;
                }

                i = Attribute(i, name, attributes);
                if (i < 0)
                    return i;
            }
            i++;

            if (Void.Contains(name) && !foreign)
                return i;
            if (closesItself && foreign)
                return i;
            if (closesItself)
                Report(start, name.Length + 1, $"In HTML, <{name}/> doesn't close the element: everything after it ends up inside. Write <{name}></{name}>.");
            else
                _open.Add((name, start));

            return name.ToLowerInvariant() is "script" or "style" or "title" or "textarea" && !foreign && !closesItself ? PlainText(i, name) : i;
        }

        private int Attribute(int start, string element, HashSet<string> attributes)
        {
            int i = start;
            while (i < _html.Length && !(char.IsWhiteSpace(_html[i]) || _html[i] is '/' or '>' or '=' or Hole or '<'))
                i++;
            var name = _html.Substring(start, i - start);
            if (At(i) == Hole)
                return Stop(i, "The name of an attribute can't be a value here. Write a function: {_attr(name, value)}, or {_data(name, value)}.");
            if (name.Length == 0 || name.IndexOfAny(new[] { '"', '\'' }) >= 0)
                return Stop(start, $"This doesn't belong in the tag of <{element}>. Is there a quote too many, or one missing before it?");
            if (!attributes.Add(name))
                Report(start, name.Length, Twice(name));

            int next = i;
            while (next < _html.Length && char.IsWhiteSpace(_html[next]))
                next++;
            if (At(next) != '=')
                return i;
            i = next + 1;
            while (i < _html.Length && char.IsWhiteSpace(_html[i]))
                i++;

            if (At(i) is '"' or '\'')
            {
                int end = _html.IndexOf(_html[i], i + 1);
                if (end < 0)
                    return Stop(start, $"The value of {name} has no quote at its end.");
                for (int hole = _html.IndexOf(Hole, i, end - i); hole >= 0; hole = _html.IndexOf(Hole, hole + 1, end - hole - 1))
                    InValue(hole, name);
                return end + 1;
            }

            while (i < _html.Length && !(char.IsWhiteSpace(_html[i]) || _html[i] == '>'))
            {
                if (_html[i] == Hole)
                    ReportHole(i, $"Put quotes around the value: {name}=\"{{...}}\". Without them, a space in it would start another attribute.");
                i++;
            }
            return i;
        }

        private int EndTag(int start)
        {
            int i = start + 2;
            while (i < _html.Length && !(char.IsWhiteSpace(_html[i]) || _html[i] is '>' or Hole or '<'))
                i++;
            var name = _html.Substring(start + 2, i - start - 2);
            while (i < _html.Length && char.IsWhiteSpace(_html[i]))
                i++;
            if (At(i) != '>')
                return Stop(start, $"</{name}> has no > at its end.");

            int open = _open.FindLastIndex(o => o.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (open >= 0)
            {
                for (int inner = _open.Count - 1; inner > open; inner--)
                    Report(_open[inner].Start, _open[inner].Name.Length + 1, $"<{_open[inner].Name}> isn't closed before </{name}>.");
                _open.RemoveRange(open, _open.Count - open);
            }
            else if (Void.Contains(name))
            {
                Report(start, name.Length + 3, $"<{name}> never has content, so it has no end tag.");
            }
            else
            {
                Report(start, name.Length + 3, $"</{name}> closes nothing: no <{name}> is open here.");
            }
            return i + 1;
        }

        // In these four, browsers look for nothing but the end tag.
        private int PlainText(int start, string name)
        {
            int end = _html.IndexOf("</" + name, start, StringComparison.OrdinalIgnoreCase);
            if (end < 0)
                return _html.Length;    // reported as not closed
            bool code = name.ToLowerInvariant() is "script" or "style";
            for (int hole = _html.IndexOf(Hole, start, end - start); hole >= 0; hole = _html.IndexOf(Hole, hole + 1, end - hole - 1))
            {
                if (code)
                    ReportHole(hole, $"A value in <{name}> isn't safe: browsers don't decode it there, so encoding can't help. Put it in a data- attribute, or as JSON in a hole of its own: {{h.script(_type(\"application/json\"), JsonSerializer.Serialize(data))}}.");
                else if (Kind(hole) is Value.Element or Value.Attribute)
                    ReportHole(hole, $"Only text can go in <{name}>. Browsers would show the tags.");
            }
            return end;
        }

        private void InText(int hole)
        {
            if (Kind(hole) == Value.Attribute)
                ReportHole(hole, "An attribute goes in a tag, not in the text: <button {_disabled(isLocked)}>.");
        }

        private void InValue(int hole, string name)
        {
            var kind = Kind(hole);
            if (kind is Value.Element or Value.Attribute)
                ReportHole(hole, $"The value of {name} can only be text. {(kind == Value.Element ? "An element" : "An attribute")} can't go in it.");
            else if (kind != Value.Safe && JavaScript.Any(start => name.StartsWith(start, StringComparison.OrdinalIgnoreCase)))
                ReportHole(hole, $"Text in JavaScript isn't safe: the browser decodes it before it runs {name}, so it could add code of its own. Put it in a data- attribute and read that: data-name=\"{{name}}\" {name}=\"go(this.dataset.name)\". Numbers are fine.");
        }

        private enum Value { Text, Safe, Element, Attribute }

        private Value Kind(int hole)
        {
            var expression = _holes[hole].Expression;
            if (IsAttribute(_holes[hole]))
                return Value.Attribute;

            var model = _context.Operation.SemanticModel!;
            var type = model.GetTypeInfo(expression).Type;
            if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
                type = nullable.TypeArguments[0];
            if (type is { Name: "Written" or "Tag", ContainingType: { Name: "Html", ContainingNamespace.Name: "DirectHtml" } } or { TypeKind: TypeKind.Delegate } || expression is AnonymousFunctionExpressionSyntax)
                return Value.Element;
            if (type is { TypeKind: TypeKind.Enum } or { Name: "Guid" } or { SpecialType: SpecialType.System_Boolean or >= SpecialType.System_SByte and <= SpecialType.System_Double }
                || model.GetConstantValue(expression).HasValue)
                return Value.Safe;
            return Value.Text;
        }

        // Attr, Attr[] or ReadOnlySpan<Attr>
        private bool IsAttribute(InterpolationSyntax hole)
        {
            var type = _context.Operation.SemanticModel!.GetTypeInfo(hole.Expression).Type;
            type = type switch
            {
                IArrayTypeSymbol array => array.ElementType,
                INamedTypeSymbol { Name: "ReadOnlySpan" or "Span", TypeArguments.Length: 1 } span => span.TypeArguments[0],
                _ => type,
            };
            return SymbolEqualityComparer.Default.Equals(type, _attr);
        }

        private static string Twice(string name) =>
            $"This tag already has {name}, and browsers use only the first." + (name == "class" ? " Put both in one: class=\"card {(isOpen ? \"open\" : null)}\"." : "");

        private char At(int i) => i < _html.Length ? _html[i] : '\0';

        private static bool IsLetter(char c) => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z';

        private bool StartsWith(int i, string text) => string.CompareOrdinal(_html, i, text, 0, text.Length) == 0;

        private int Skip(int start, string to, string mistake)
        {
            int end = _html.IndexOf(to, start, StringComparison.Ordinal);
            return end < 0 ? Stop(start, mistake) : end + to.Length;
        }

        // For a mistake after which the rest can't be read.
        private int Stop(int at, string message)
        {
            Report(at, 1, message);
            return -1;
        }

        private void ReportHole(int hole, string message) => _context.ReportDiagnostic(Diagnostic.Create(Rule, _holes[hole].GetLocation(), message));

        private void Report(int start, int length, string message)
        {
            if (_html[start] == Hole)
            {
                ReportHole(start, message);
                return;
            }
            int last = Math.Min(start + length, _places.Count) - 1;
            var span = Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(_places[start], Math.Max(_places[last], _places[start]) + 1);
            _context.ReportDiagnostic(Diagnostic.Create(Rule, _context.Operation.Syntax.SyntaxTree.GetLocation(span), message));
        }
    }
}
