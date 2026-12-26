using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Codezerg.DirectHtml.Analyzers;

/// <summary>
/// DH0004: <c>new Html(response.Body)</c>. A full buffer is written without <c>await</c>, which ASP.NET Core refuses. A short page
/// never fills the buffer, so without this the first long one would fail, in production.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ResponseBodyAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new(
        id: "DH0004",
        title: "A page can't go to the Body of a response",
        messageFormat: "ASP.NET Core refuses to write to the Body of a response without await, so a long page would fail. Return Results.Html(h => ...), or write to the response's BodyWriter: new Html(response.BodyWriter).",
        category: "DirectHtml",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        helpLinkUri: "https://github.com/codezerg/DirectHtml#aspnet-core");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } = ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.EnableConcurrentExecution();
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
        context.RegisterCompilationStartAction(start =>
        {
            var html = start.Compilation.GetTypeByMetadataName("Codezerg.DirectHtml.Html");
            var body = start.Compilation.GetTypeByMetadataName("Microsoft.AspNetCore.Http.HttpResponse")?.GetMembers("Body").FirstOrDefault();
            if (html == null || body == null)
                return;

            start.RegisterOperationAction(operation =>
            {
                var (method, arguments) = operation.Operation switch
                {
                    IObjectCreationOperation creation => (creation.Constructor, creation.Arguments),
                    IInvocationOperation call => (call.TargetMethod, call.Arguments),
                    _ => default,
                };
                if (!SymbolEqualityComparer.Default.Equals(method?.ContainingType, html))
                    return;
                foreach (var argument in arguments)
                    if (argument.Value is IPropertyReferenceOperation property && SymbolEqualityComparer.Default.Equals(property.Property.OriginalDefinition, body))
                        operation.ReportDiagnostic(Diagnostic.Create(Rule, argument.Syntax.GetLocation()));
            }, OperationKind.ObjectCreation, OperationKind.Invocation);
        });
    }
}
