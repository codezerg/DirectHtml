using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;

namespace Codezerg.DirectHtml;

/// <summary>
/// A page as an ASP.NET Core result. Make one with <c>Results.Html(h => Home(h, products))</c>.
/// The page runs when the response is sent. Nothing leaves before it's complete, so an exception midway still gives a proper
/// error page, unless the page sends its first part early with <see cref="Html.FlushAsync"/>.
/// </summary>
public sealed class HtmlResult : IResult, IStatusCodeHttpResult, IContentTypeHttpResult, IEndpointMetadataProvider
{
    private readonly Action<Html>? _page;
    private readonly Func<Html, Task>? _asyncPage;

    /// <summary>A result for a page.</summary>
    public HtmlResult(Action<Html> page, int? statusCode = null)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
        StatusCode = statusCode;
    }

    /// <summary>A result for a page that awaits.</summary>
    public HtmlResult(Func<Html, Task> page, int? statusCode = null)
    {
        _asyncPage = page ?? throw new ArgumentNullException(nameof(page));
        StatusCode = statusCode;
    }

    /// <summary>
    /// The status code to answer with. Null keeps the one the response already has: 200, or the error's own on an error page.
    /// </summary>
    public int? StatusCode { get; }

    /// <summary><c>text/html; charset=utf-8</c></summary>
    public string ContentType => "text/html; charset=utf-8";

    /// <summary>Runs the page and sends it.</summary>
    public async Task ExecuteAsync(HttpContext httpContext)
    {
        var response = httpContext.Response;
        if (StatusCode != null)
            response.StatusCode = StatusCode.Value;
        response.ContentType = ContentType;

        using var h = new Html(response.BodyWriter, httpContext.RequestAborted);
        if (_page != null)
            _page(h);
        else
            await _asyncPage!(h);
        h.CheckClosed();

        if (!h.HasFlushed && !response.HasStarted)
        {
            int length = h.GetByteCount();
            if (response.StatusCode is 204 or 205 or 304)
            {
                if (length > 0)
                    throw new InvalidOperationException($"A response with status {response.StatusCode} has no body, so it can't have a page. Use another status code, or Results.StatusCode({response.StatusCode}).");
                response.ContentType = null;
                return;
            }

            response.ContentLength = length;
            // The headers first: if something fails there, the page hasn't been handed over yet, and an error page can still be sent.
            await response.StartAsync(httpContext.RequestAborted);
        }
        await h.FlushAsync();
    }

    // Tells OpenAPI and other readers of the endpoint that it answers with HTML.
    static void IEndpointMetadataProvider.PopulateMetadata(MethodInfo method, EndpointBuilder builder) =>
        builder.Metadata.Add(new ProducesResponseTypeMetadata(StatusCodes.Status200OK, typeof(void), ["text/html"]));
}

/// <summary><c>Results.Html(...)</c>, next to ASP.NET Core's own <c>Results.Json</c> and <c>Results.Text</c>.</summary>
public static class HtmlResults
{
    extension(Results)
    {
        /// <summary>Answers with a page: <c>app.MapGet("/", () => Results.Html(h => Home(h, products)))</c>.</summary>
        public static HtmlResult Html(Action<Html> page, int? statusCode = null) => new(page, statusCode);

        /// <summary>
        /// Answers with a page that awaits: <c>Results.Html(async h => { ... })</c>.
        /// <c>await h.FlushAsync()</c> sends what has been written so far.
        /// </summary>
        public static HtmlResult Html(Func<Html, Task> page, int? statusCode = null) => new(page, statusCode);
    }
}

/// <summary><c>TypedResults.Html(...)</c>: the same as <c>Results.Html(...)</c>.</summary>
public static class HtmlTypedResults
{
    extension(TypedResults)
    {
        /// <summary>Answers with a page: <c>app.MapGet("/", () => TypedResults.Html(h => Home(h, products)))</c>.</summary>
        public static HtmlResult Html(Action<Html> page, int? statusCode = null) => new(page, statusCode);

        /// <summary>
        /// Answers with a page that awaits: <c>TypedResults.Html(async h => { ... })</c>.
        /// <c>await h.FlushAsync()</c> sends what has been written so far.
        /// </summary>
        public static HtmlResult Html(Func<Html, Task> page, int? statusCode = null) => new(page, statusCode);
    }
}
