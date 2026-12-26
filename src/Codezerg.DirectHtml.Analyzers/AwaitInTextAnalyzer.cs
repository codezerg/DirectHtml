using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Codezerg.DirectHtml.Analyzers;

/// <summary>
/// DH0005: <c>h.p([_id("x"), _class("y")], $"Hi {await Name()}")</c>. The attributes in [ ] are on the stack, which an await gives up.
/// C# says so too (CS4007), in words that don't help.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AwaitInTextAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: "DH0005",
        title: "An await in the text of an element with several attributes",
        messageFormat: "The attributes in [ ] can't wait for an await in the text. Await first, and use the value: var value = {0}; or give the element one attribute.",
        category: "DirectHtml",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        helpLinkUri: "https://github.com/codezerg/DirectHtml#pages-that-await");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.RegisterCompilationStartAction(start =>
        {
            var html = start.Compilation.GetTypeByMetadataName("Codezerg.DirectHtml.Html");
            if (html != null)
                start.RegisterOperationAction(operation => Check(operation, html), OperationKind.Invocation);
        });
    }

    private static void Check(OperationAnalysisContext context, INamedTypeSymbol html)
    {
        var call = (IInvocationOperation)context.Operation;
        if (!SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType, html) || !call.TargetMethod.Parameters.Any(p => p.Name == "attrs"))
            return;

        var text = call.Arguments.FirstOrDefault(a => a.Value is IInterpolatedStringHandlerCreationOperation);
        // An await in a function inside the text is that function's own.
        var wait = text?.Syntax.DescendantNodes(node => node is not AnonymousFunctionExpressionSyntax).OfType<AwaitExpressionSyntax>().FirstOrDefault();
        if (wait != null)
            context.ReportDiagnostic(Diagnostic.Create(Rule, wait.GetLocation(), Code.Shorten(wait)));
    }
}
