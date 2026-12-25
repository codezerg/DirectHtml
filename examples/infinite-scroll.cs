#:sdk Microsoft.NET.Sdk.Web
#:project ../src/Codezerg.DirectHtml.AspNetCore/Codezerg.DirectHtml.AspNetCore.csproj
using Codezerg.DirectHtml;
using static Codezerg.DirectHtml.Attrs;

// Infinite scroll: the next page loads when the last row scrolls into view.
// The same pattern as https://htmx.org/examples/infinite-scroll/
var app = WebApplication.Create(args);

app.MapGet("/", () => Results.Html(Home));
app.MapGet("/rows", (int page) => Results.Html(h => Rows(h, page)));

app.Run();

static void Home(Html h)
{
    using (h.html())
    {
        using (h.head())
        {
            h.title("Infinite scroll");
            h.script(_src("https://unpkg.com/htmx.org@2.0.11"));
            h.style(Css);
        }
        using (h.body())
        {
            h.h1("Agents");
            using (h.table())
            {
                using (h.thead())
                    h.tr($"{h.th("#")}{h.th("Name")}{h.th("Code")}");
                using (h.tbody())
                    Rows(h, page: 1);
            }
        }
    }
}

// One page of rows. The last row asks for the next page when it appears, and puts it after itself.
static void Rows(Html h, int page)
{
    const int size = 25;
    Attr[] loadsMore = [_hx_get($"/rows?page={page + 1}"), _hx_trigger("revealed"), _hx_swap("afterend")];

    for (int n = (page - 1) * size + 1; n <= page * size; n++)
    {
        using (h.tr(n == page * size ? loadsMore : []))
        {
            h.td($"{n}");
            h.td($"Agent {n}");
            h.td($"{n * 7919 % 65536:X4}");
        }
    }
}

partial class Program
{
    const string Css = """
        body { font: 16px/1.5 system-ui, sans-serif; max-width: 30rem; margin: 3rem auto; padding: 0 1rem; }
        table { width: 100%; border-collapse: collapse; }
        th, td { text-align: left; padding: .4rem; border-bottom: 1px solid #eee; }
        td:last-child { font-family: ui-monospace, monospace; }
        """;
}
