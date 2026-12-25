#:sdk Microsoft.NET.Sdk.Web
#:project ../src/Codezerg.DirectHtml.AspNetCore/Codezerg.DirectHtml.AspNetCore.csproj
using Codezerg.DirectHtml;
using static Codezerg.DirectHtml.Attrs;

var count = 0;
var app = WebApplication.Create(args);

app.MapGet("/", () => Results.Html(h => Home(h, count)));

app.MapPost("/click", () =>
{
    count++;
    return Results.Html(h => Counter(h, count));
});

app.Run();

static void Home(Html h, int count)
{
    using (h.html())
    {
        using (h.head())
        {
            h.title("Counter");
            h.script(_src("https://unpkg.com/htmx.org@2.0.11"));
        }
        using (h.body())
        {
            h.h1("Counter");
            Counter(h, count);
        }
    }
}

static void Counter(Html h, int count) =>
    h.button($"Clicks: {count}", _hx_post("/click"), _hx_swap("outerHTML"));
