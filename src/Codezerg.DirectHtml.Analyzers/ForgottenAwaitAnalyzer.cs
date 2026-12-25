using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Codezerg.DirectHtml.Analyzers;

/// <summary>
/// DH0002: a part of the page that nothing waits for. The page is sent without it, and what it writes later has nowhere to go.
/// Either its task is thrown away, as in <c>ProductsAsync(h);</c>, or it has none: <c>Layout(h, async () => ...)</c> where
/// Layout takes an <c>Action</c>, which C# turns into "async void" without a word.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ForgottenAwaitAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: "DH0002",
        title: "A part of the page that nothing waits for",
        messageFormat: "{0}",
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
            if (html == null)
                return;

            var tasks = new[] { "Task", "Task`1", "ValueTask", "ValueTask`1" }
                .Select(name => start.Compilation.GetTypeByMetadataName("System.Threading.Tasks." + name))
                .Where(type => type != null).ToImmutableHashSet(SymbolEqualityComparer.Default);

            start.RegisterOperationAction(operation => CheckTask(operation, html, tasks), OperationKind.ExpressionStatement);
            start.RegisterOperationAction(operation => CheckLambda(operation, html), OperationKind.AnonymousFunction);
            start.RegisterOperationAction(operation => CheckMethod(operation.ReportDiagnostic, ((ILocalFunctionOperation)operation.Operation).Symbol, html), OperationKind.LocalFunction);
            start.RegisterSymbolAction(symbol => CheckMethod(symbol.ReportDiagnostic, (IMethodSymbol)symbol.Symbol, html), SymbolKind.Method);
        });
    }

    // ProductsAsync(h);  h.FlushAsync();
    private static void CheckTask(OperationAnalysisContext context, INamedTypeSymbol html, ImmutableHashSet<ISymbol?> tasks)
    {
        var value = ((IExpressionStatementOperation)context.Operation).Operation;
        if (value is ISimpleAssignmentOperation { Target: IDiscardOperation } discard)
            value = discard.Value;

        if (value is IInvocationOperation && value.Type != null && tasks.Contains(value.Type.OriginalDefinition) && Uses(value, html))
            context.ReportDiagnostic(Diagnostic.Create(Rule, value.Syntax.GetLocation(),
                $"Nothing waits for '{Code.Shorten(value.Syntax)}', so the page ends without it. Write await in front, in an async page: async h => {{ ... }}."));
    }

    // Layout(h, async () => { ... }), where Layout takes an Action
    private static void CheckLambda(OperationAnalysisContext context, INamedTypeSymbol html)
    {
        var lambda = (IAnonymousFunctionOperation)context.Operation;
        if (lambda.Symbol.IsAsync && lambda.Symbol.ReturnsVoid && Uses(lambda.Body, html))
            context.ReportDiagnostic(Diagnostic.Create(Rule, lambda.Syntax.GetLocation(),
                "Nothing waits for this async function, because what it is passed to takes an Action, so the page ends without it. Take a Func<Task> there, and await it."));
    }

    // static async void Products(Html h)
    private static void CheckMethod(System.Action<Diagnostic> report, IMethodSymbol method, INamedTypeSymbol html)
    {
        if (method.IsAsync && method.ReturnsVoid && method.Parameters.Any(p => SymbolEqualityComparer.Default.Equals(p.Type, html)))
            report(Diagnostic.Create(Rule, method.Locations[0],
                $"Nothing can wait for '{method.Name}', because it is async void, so the page ends without it. Return a Task, and await it."));
    }

    private static bool Uses(IOperation operation, INamedTypeSymbol html) =>
        operation.DescendantsAndSelf().Any(o => o is IParameterReferenceOperation or ILocalReferenceOperation or IFieldReferenceOperation or IPropertyReferenceOperation
            && SymbolEqualityComparer.Default.Equals(o.Type, html));
}
