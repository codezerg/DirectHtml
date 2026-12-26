// Writes src/Codezerg.DirectHtml/Html.Elements.cs from elements.txt. From the root of the repo: dotnet run tools/elements.cs
using System.Runtime.CompilerServices;
using System.Text;

var tools = Path.GetDirectoryName(ThisFile())!;
var types = new List<(string Type, string Name, bool IsVerbatim)>();
var code = new StringBuilder();

foreach (var line in File.ReadLines(Path.Combine(tools, "elements.txt")))
{
    if (line.StartsWith("## "))
        code.Append($"\n    // {line[3..]}\n");
    if (line.StartsWith('#') || line.Length == 0)
        continue;

    var (name, kind, what) = line.Split(" | ") is [var a, var b, var c] ? (a, b, c) : throw new FormatException($"Not name | kind | what it is for: {line}");
    var at = name is "base" or "object" or "var" ? "@" + name : name;
    var type = char.ToUpperInvariant(name[0]) + name[1..];
    var tag = $"<c>&lt;{name}&gt;</c>";
    var text = kind switch { "pre" or "textarea" => "Verbatim", _ => "Element" };
    what = what.Replace("&", "&amp;").Replace("<", "&lt;");
    code.Append('\n');

    switch (kind)
    {
        case "void":
            Function($"{tag}: {what}", $"Written {at}(params ReadOnlySpan<Attr> attrs) => Void(\"{name}\", attrs);");
            continue;
        case "empty":
            Function($"{tag}: {what}", $"Written {at}(params ReadOnlySpan<Attr> attrs) => Element(\"{name}\", attrs, null);");
            continue;
    }

    types.Add((type, name, text == "Verbatim"));
    var holes = kind == "element" || kind == "pre" ? "values and elements in the holes" : "values in the holes";
    Function($"{tag} with text: {what}", $"Written {at}(string? text) => {text}(\"{name}\", default, text);");
    Function($"{tag} with an attribute and text: {what}", $"Written {at}(Attr attr, string? text) => {text}(\"{name}\", new(in attr), text);");
    Function($"{tag} with attributes and text: {what}", $"Written {at}(scoped ReadOnlySpan<Attr> attrs, string? text) => {text}(\"{name}\", attrs, text);");
    Function($"{tag} with text, and {holes}: {what}", $"Written {at}([InterpolatedStringHandlerArgument(\"\")] Content<Elements.{type}> text) => text.End();");
    Function($"{tag} with an attribute and text, and {holes}: {what}", $"Written {at}(Attr attr, [InterpolatedStringHandlerArgument(\"\", \"attr\")] Content<Elements.{type}> text) => text.End();");
    Function($"{tag} with attributes and text, and {holes}: {what}", $"Written {at}(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument(\"\", \"attrs\")] Content<Elements.{type}> text) => text.End();");
    if (kind == "element")
        Function($"Opens {tag}, for a <c>using</c> block: {what}", $"Tag {at}(params ReadOnlySpan<Attr> attrs) => Open(\"{name}\", attrs);");
    if (kind == "pre")
        Function($"Opens {tag}, for a <c>using</c> block: {what}", $"Tag {at}(params ReadOnlySpan<Attr> attrs) => OpenVerbatim(\"{name}\", attrs);");
    if (kind == "textarea")
        Function($"{tag}, empty: {what}", $"Written {at}(params ReadOnlySpan<Attr> attrs) => Verbatim(\"{name}\", attrs, null);");
}

File.WriteAllText(Path.Combine(tools, "../src/Codezerg.DirectHtml/Html.Elements.cs"), $$"""
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    namespace Codezerg.DirectHtml;

    // Written by tools/elements.cs from tools/elements.txt. Change those, not this file.
    //
    // Every element of the HTML Standard. What follows the name says what is written:
    //   h.p("text")                        complete: <p>text</p>
    //   h.p(_id("a"), "text")              with an attribute, or several: h.p([_id("a"), _class("b")], "text")
    //   h.p(_id("a"), $"text {h.b("x")}")  with values and elements in the holes
    //   using (h.p(_id("a"))) { }          no text: open until the end of the block
    // Elements that can't have content (img, input) are complete without text.
    public sealed partial class Html
    {
    {{code.ToString().TrimStart('\n')}}
        // The names as types, so that a $"..." can write its start tag. See Content.

        /// <summary>The names of the elements as types, for <see cref="Content{TElement}"/>. You never need one.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static class Elements
        {
    #pragma warning disable CS1591   // nothing to say about a name
    {{string.Concat(types.Select(n => $"        public readonly struct {n.Type} : IElement {{ public static string Name => \"{n.Name}\";{(n.IsVerbatim ? " public static bool IsVerbatim => true;" : "")} }}\n"))}}#pragma warning restore CS1591
        }
    }

    """.ReplaceLineEndings("\n"));
Console.WriteLine($"{types.Count} elements with text.");

void Function(string summary, string signature) => code.Append($"    /// <summary>{summary}</summary>\n    public {signature}\n");

static string ThisFile([CallerFilePath] string path = "") => path;
