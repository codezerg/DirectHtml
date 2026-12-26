using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Codezerg.DirectHtml.Analyzers;

/// <summary>
/// DH0001: an element was opened and its Tag thrown away, as in <c>h.div(_class("card"));</c>. Nothing can close it.
/// It is the one mistake the types can't catch, so this makes it a compile error too.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp, LanguageNames.VisualBasic)]
public sealed class ForgottenUsingAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: "DH0001",
        title: "An open element needs a using",
        messageFormat: "'{0}' opens an element that nothing closes. Write using ({0}) {{ ... }}, or give it text to make it complete (\"\" for an empty element).",
        category: "DirectHtml",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        helpLinkUri: "https://github.com/codezerg/DirectHtml#the-one-rule-to-remember");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.RegisterCompilationStartAction(start =>
        {
            var tag = start.Compilation.GetTypeByMetadataName("Codezerg.DirectHtml.Html+Tag");
            if (tag != null)
                start.RegisterOperationAction(operation => Check(operation, tag), OperationKind.ExpressionStatement);
        });
    }

    private static void Check(OperationAnalysisContext context, INamedTypeSymbol tag)
    {
        var value = ((IExpressionStatementOperation)context.Operation).Operation;

        // _ = h.div(); but not _ = tag; which only mentions one.
        if (value is ISimpleAssignmentOperation { Target: IDiscardOperation } discard && discard.Value is IInvocationOperation)
            value = discard.Value;

        // h?.div(); is a Tag?.
        var type = value.Type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : value.Type;

        // h.p("text", _id("x")) has the text in the wrong place. C# says so, and it isn't about a using.
        if (value.Descendants().Any(o => o is IConversionOperation { OperatorMethod.ContainingType.Name: "Attr" }))
            return;

        if (SymbolEqualityComparer.Default.Equals(type, tag) && value is not IAssignmentOperation)
            context.ReportDiagnostic(Diagnostic.Create(Rule, value.Syntax.GetLocation(), Code.Shorten(value.Syntax)));
    }
}

internal static class Code
{
    /// <summary>The code for a message: its first line, at most 80 characters.</summary>
    public static string Shorten(SyntaxNode syntax)
    {
        var code = syntax.ToString();
        int line = code.IndexOfAny(new[] { '\r', '\n' });
        if (line >= 0)
            code = code.Substring(0, line) + "...";
        return code.Length <= 80 ? code : code.Substring(0, 77) + "...";
    }
}
