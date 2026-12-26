using System.Net;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Codezerg.DirectHtml.Tests;

public class AspNetCoreTests
{
    private static async Task<WebApplication> StartAsync(Action<WebApplication> map, bool kestrel = false)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        if (kestrel) builder.WebHost.UseUrls("http://127.0.0.1:0");
        else builder.WebHost.UseTestServer();
        // Native AOT and one-file apps have no reflection-based JSON. Pages must not need any.
        builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.TypeInfoResolver = JsonTypeInfoResolver.Combine());
        var app = builder.Build();
        map(app);
        await app.StartAsync();
        return app;
    }

    private static HttpClient Client(WebApplication app, bool kestrel = false) =>
        kestrel ? new HttpClient { BaseAddress = new Uri(app.Services.GetRequiredService<Microsoft.AspNetCore.Hosting.Server.IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First()) } : app.GetTestClient();

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task An_endpoint_answers_with_a_page(bool kestrel)
    {
        await using var app = await StartAsync(app => app.MapGet("/", () => Results.Html(h => { using (h.html()) h.body("Café"); })), kestrel);
        var response = await Client(app, kestrel).GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        var html = "<!DOCTYPE html>\n<html><body>Café</body></html>";
        Assert.Equal(System.Text.Encoding.UTF8.GetByteCount(html), response.Content.Headers.ContentLength);
        Assert.Equal(html, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task A_status_code_and_typed_results()
    {
        await using var app = await StartAsync(app =>
        {
            app.MapGet("/missing", () => Results.Html(h => h.p("Not here"), statusCode: 404));
            app.MapGet("/typed", () => TypedResults.Html(async h => { await Task.Yield(); h.p("Hi"); }));
        });
        var client = Client(app);

        var missing = await client.GetAsync("/missing");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("<p>Not here</p>", await missing.Content.ReadAsStringAsync());
        Assert.Equal("<p>Hi</p>", await client.GetStringAsync("/typed"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_page_that_fails_midway_is_a_clean_500(bool kestrel)
    {
        await using var app = await StartAsync(app =>
        {
            app.UseExceptionHandler(e => e.Run(context => Results.Html(h => h.h1("Sorry"), 500).ExecuteAsync(context)));
            app.MapGet("/", () => Results.Html(h => { h.p("half"); h.p($"{int.Parse("x")}"); }));
            app.MapGet("/open", () => Results.Html(h => { var forgotten = h.div(); }));
        }, kestrel);

        foreach (var path in new[] { "/", "/open" })
        {
            var response = await Client(app, kestrel).GetAsync(path);
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal("<h1>Sorry</h1>", await response.Content.ReadAsStringAsync());
        }
    }

    [Theory]
    [InlineData("/fails", 500, "<h1>Error 500</h1>")]
    [InlineData("/nowhere", 404, "<h1>Error 404</h1>")]
    [InlineData("/invalid", 422, "<p>Wrong</p>")]
    public async Task An_error_page_keeps_its_status(string path, int status, string html)
    {
        await using var app = await StartAsync(app =>
        {
            app.UseExceptionHandler("/error");
            app.UseStatusCodePagesWithReExecute("/error");
            app.UseRouting();
            app.Map("/error", (HttpResponse response) => Results.Html(h => h.h1($"Error {response.StatusCode}")));
            app.MapGet("/fails", () => Results.Html(h => { h.p("half"); h.p($"{int.Parse("x")}"); }));
            app.MapGet("/invalid", (HttpResponse response) => { response.StatusCode = 422; return Results.Html(h => h.p("Wrong")); });
        }, kestrel: true);
        var answer = await Client(app, kestrel: true).GetAsync(path);
        Assert.Equal((status, html), ((int)answer.StatusCode, await answer.Content.ReadAsStringAsync()));
    }

    // What fails before the first byte must leave nothing behind for the error page, or for the next answer on the connection.
    [Theory]
    [InlineData("/cancelled", "<h1>Sorry</h1>")]
    [InlineData("/no-body", "<h1>Sorry</h1>")]
    [InlineData("/starting", "")]        // Kestrel answers this one itself, as it does for Results.Content
    public async Task A_page_that_fails_as_it_is_sent_leaves_nothing_behind(string path, string html)
    {
        await using var app = await StartAsync(app =>
        {
            app.UseExceptionHandler(e => e.Run(context => Results.Html(h => h.h1("Sorry"), 500).ExecuteAsync(context)));
            app.MapGet("/cancelled", () => Results.Html(async h => { h.p("half a page"); await h.FlushAsync(new CancellationToken(canceled: true)); }));
            app.MapGet("/no-body", () => Results.Html(h => h.p("a page"), 204));
            app.MapGet("/starting", (HttpResponse response) =>
            {
                bool first = true;
                response.OnStarting(() => { if (!first) return Task.CompletedTask; first = false; throw new FormatException(); });
                return Results.Html(h => h.p("a page"));
            });
            app.MapGet("/next", () => Results.Html(h => h.p("next")));
        }, kestrel: true);
        var client = Client(app, kestrel: true);
        var answer = await client.GetAsync(path);
        Assert.Equal((500, html), ((int)answer.StatusCode, await answer.Content.ReadAsStringAsync()));
        Assert.Equal("<p>next</p>", await client.GetStringAsync("/next"));
    }

    [Fact]
    public async Task An_empty_page_can_have_no_content()
    {
        await using var app = await StartAsync(app => app.MapGet("/", () => Results.Html(h => { }, 204)), kestrel: true);
        var answer = await Client(app, kestrel: true).GetAsync("/");
        Assert.Equal(HttpStatusCode.NoContent, answer.StatusCode);
        Assert.Null(answer.Content.Headers.ContentType);
    }

    [Fact]
    public async Task Flushing_sends_the_first_part_while_the_page_still_runs()
    {
        var firstPartRead = new TaskCompletionSource();
        await using var app = await StartAsync(app => app.MapGet("/", () => Results.Html(async h =>
        {
            using (h.body())
            {
                h.p("first");
                await h.FlushAsync();
                await firstPartRead.Task.WaitAsync(TimeSpan.FromSeconds(20));
                h.p("second");
            }
        })), kestrel: true);

        using var response = await Client(app, kestrel: true).GetAsync("/", HttpCompletionOption.ResponseHeadersRead);
        Assert.Null(response.Content.Headers.ContentLength);
        await using var body = await response.Content.ReadAsStreamAsync();
        var buffer = new byte[100];
        var first = System.Text.Encoding.UTF8.GetString(buffer, 0, await body.ReadAtLeastAsync(buffer, 18));
        Assert.Equal("<body><p>first</p>", first);
        firstPartRead.SetResult();
        Assert.Equal("<p>second</p></body>", await new StreamReader(body).ReadToEndAsync());
    }

    // Longer than the writer's buffer, so most of it has left the buffer before the page ends. Nothing may have been sent.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_long_page_is_sent_whole_or_not_at_all(bool fails)
    {
        await using var app = await StartAsync(app =>
        {
            app.UseExceptionHandler(error => error.Run(context => Results.Html(h => h.p("Sorry")).ExecuteAsync(context)));
            app.MapGet("/", () => Results.Html(h =>
            {
                for (int i = 0; i < 20_000; i++)
                    h.p($"Café {i}");
                if (fails)
                    throw new FormatException();
            }));
        }, kestrel: true);
        var answer = await Client(app, kestrel: true).GetAsync("/");
        var page = fails ? "<p>Sorry</p>" : string.Concat(Enumerable.Range(0, 20_000).Select(i => $"<p>Café {i}</p>"));
        Assert.Equal(fails ? HttpStatusCode.InternalServerError : HttpStatusCode.OK, answer.StatusCode);
        Assert.Equal(page, await answer.Content.ReadAsStringAsync());
        Assert.Equal(System.Text.Encoding.UTF8.GetByteCount(page), answer.Content.Headers.ContentLength);
    }

    // Without Results.Html, the page goes to the response as it is written. Kestrel refuses synchronous writes, and this makes none.
    [Fact]
    public async Task A_long_page_can_go_straight_to_the_response()
    {
        await using var app = await StartAsync(app => app.MapGet("/", async (HttpContext context) =>
        {
            using var h = new Html(context.Response.BodyWriter, cancellationToken: context.RequestAborted);
            for (int i = 0; i < 20_000; i++)
            {
                h.p($"Row {i}");
                if (i % 5000 == 0)
                    await h.FlushAsync();
            }
            h.CheckClosed();
            await h.FlushAsync();
        }), kestrel: true);
        Assert.Equal(string.Concat(Enumerable.Range(0, 20_000).Select(i => $"<p>Row {i}</p>")), await Client(app, kestrel: true).GetStringAsync("/"));
    }

    // What DH0004 prevents.
    [Fact]
    public async Task A_long_page_can_not_go_to_the_body_of_the_response()
    {
#pragma warning disable DH0004
        await using var app = await StartAsync(app => app.MapGet("/{rows:int}", async (HttpContext context, int rows) =>
        {
            using var h = new Html(context.Response.Body);
            for (int i = 1; i <= rows; i++)
                h.p($"Row {i}");
            await h.FlushAsync();
        }), kestrel: true);
#pragma warning restore DH0004
        Assert.Equal(HttpStatusCode.OK, (await Client(app, kestrel: true).GetAsync("/10")).StatusCode);
        Assert.Equal(HttpStatusCode.InternalServerError, (await Client(app, kestrel: true).GetAsync("/1000")).StatusCode);
    }

    // A page that never awaits stops at the next full buffer.
    [Fact]
    public async Task A_page_that_does_not_await_stops_too_when_the_browser_is_gone()
    {
        var stopped = new TaskCompletionSource<Exception>();
        var text = new string('x', 5000);
        await using var app = await StartAsync(app => app.MapGet("/", () => Results.Html(h =>
        {
            try { while (true) { h.p(text); Thread.Sleep(1); } }
            catch (Exception e) { stopped.SetResult(e); throw; }
        })), kestrel: true);

        using var gone = new CancellationTokenSource(200);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Client(app, kestrel: true).GetAsync("/", gone.Token));
        Assert.IsAssignableFrom<OperationCanceledException>(await stopped.Task.WaitAsync(TimeSpan.FromSeconds(20)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_long_page_stops_when_the_browser_is_gone(bool ownToken)
    {
        using var own = new CancellationTokenSource();
        var stopped = new TaskCompletionSource<Exception>();
        await using var app = await StartAsync(app => app.MapGet("/", () => Results.Html(async h =>
        {
            try { while (true) { h.p("more"); await h.FlushAsync(ownToken ? own.Token : default); await Task.Delay(5); } }
            catch (Exception e) { stopped.SetResult(e); throw; }
        })), kestrel: true);

        var response = await Client(app, kestrel: true).GetAsync("/", HttpCompletionOption.ResponseHeadersRead);
        response.Dispose();
        Assert.IsAssignableFrom<OperationCanceledException>(await stopped.Task.WaitAsync(TimeSpan.FromSeconds(20)));
    }

    [Fact]
    public async Task The_endpoint_says_it_answers_with_html()
    {
        await using var app = await StartAsync(app => app.MapGet("/", () => Results.Html(h => h.p("x"))));
        var endpoint = app.Services.GetRequiredService<EndpointDataSource>().Endpoints.Single();
        Assert.Equal(["text/html"], endpoint.Metadata.GetRequiredMetadata<IProducesResponseTypeMetadata>().ContentTypes);
    }

    [Fact]
    public async Task Controllers_can_return_pages_too()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddControllers().AddApplicationPart(typeof(PagesController).Assembly);
        await using var app = builder.Build();
        app.MapControllers();
        await app.StartAsync();
        Assert.Equal("<p>From a controller</p>", await app.GetTestClient().GetStringAsync("/controller"));
    }

    [Fact]
    public async Task A_head_request_gets_the_headers_and_no_page()
    {
        await using var app = await StartAsync(app => app.MapMethods("/", ["GET", "HEAD"], () => Results.Html(h => h.p("Hi"))), kestrel: true);
        var response = await Client(app, kestrel: true).SendAsync(new HttpRequestMessage(HttpMethod.Head, "/"));
        Assert.Equal(9, response.Content.Headers.ContentLength);
        Assert.Equal("", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("HX-Request", true)]
    [InlineData("HX-Request HX-Boosted", false)]
    [InlineData("HX-Request HX-History-Restore-Request", false)]
    [InlineData("HX-Request HX-Request-Type=partial", true)]
    [InlineData("HX-Request HX-Request-Type=partial HX-Boosted", true)]
    [InlineData("HX-Request HX-Request-Type=full", false)]
    public void Wants_fragment(string headers, bool expected)
    {
        var request = new DefaultHttpContext().Request;
        foreach (var header in headers.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            request.Headers[header.Split('=')[0]] = header.Contains('=') ? header.Split('=')[1] : "true";
        Assert.Equal(expected, request.WantsFragment());
        Assert.Equal(headers != "", request.IsHtmx());
    }

    [Fact]
    public void Htmx_headers()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers["HX-Target"] = "cart";
        Assert.Equal("cart", context.Request.HtmxTarget());
        Assert.Null(context.Request.HtmxSource());

        context.Response.HxTrigger("cart-changed").HxReswap(HxSwap.outerHTML).HxPushUrl("/cart");
        Assert.Equal("cart-changed", context.Response.Headers["HX-Trigger"].ToString());
        Assert.Equal("outerHTML", context.Response.Headers["HX-Reswap"].ToString());
        Assert.Equal("/cart", context.Response.Headers["HX-Push-Url"].ToString());
    }

    [Fact]
    public void Events_add_up()
    {
        var response = new DefaultHttpContext().Response;
        Assert.Equal("a, b, c", response.HxTrigger("a").HxTrigger("b, c").Headers["HX-Trigger"].ToString());
        Assert.Throws<InvalidOperationException>(() => response.HxTrigger("{\"d\":1}"));
    }

    [Fact]
    public async Task Urls_in_htmx_headers_can_have_any_letter()
    {
        await using var app = await StartAsync(app => app.MapGet("/", (HttpResponse response) =>
        {
            response.HxPushUrl("/search?q=caf\u00e9 \U0001F600&p=a%20b").HxLocation("{\"path\":\"/x\"}");
            return Results.Html(h => h.p("x"));
        }), kestrel: true);
        var answer = await Client(app, kestrel: true).GetAsync("/");
        Assert.Equal("/search?q=caf%C3%A9 %F0%9F%98%80&p=a%20b", answer.Headers.GetValues("HX-Push-Url").Single());
        Assert.Equal("{\"path\":\"/x\"}", answer.Headers.GetValues("HX-Location").Single());
    }

    [Fact]
    public void Wants_fragment_tells_caches_that_there_are_two_answers()
    {
        var context = new DefaultHttpContext();
        context.Response.Headers.Vary = "Accept-Encoding";
        context.Request.WantsFragment();
        context.Request.WantsFragment();
        Assert.Equal("Accept-Encoding,HX-Request, HX-Request-Type, HX-Boosted, HX-History-Restore-Request", context.Response.Headers.Vary.ToString());
    }
}

public class PagesController : Microsoft.AspNetCore.Mvc.ControllerBase
{
    [Microsoft.AspNetCore.Mvc.HttpGet("/controller")]
    public IResult Index() => Results.Html(h => h.p("From a controller"));
}
