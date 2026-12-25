#:sdk Microsoft.NET.Sdk.Web
#:project ../src/Codezerg.DirectHtml.AspNetCore/Codezerg.DirectHtml.AspNetCore.csproj
using Codezerg.DirectHtml;
using static Codezerg.DirectHtml.Attrs;

// Active search: the table filters as you type. The same pattern as https://htmx.org/examples/active-search/
(string Name, string Email)[] people =
[
    ("Ada Lovelace", "ada@example.com"), ("Alan Turing", "alan@example.com"), ("Grace Hopper", "grace@example.com"),
    ("Linus Torvalds", "linus@example.com"), ("Margaret Hamilton", "margaret@example.com"), ("Dennis Ritchie", "dennis@example.com"),
    ("Barbara Liskov", "barbara@example.com"), ("Ken Thompson", "ken@example.com"), ("Frances Allen", "frances@example.com"),
    ("Donald Knuth", "donald@example.com"), ("Radia Perlman", "radia@example.com"), ("John Carmack", "john@example.com"),
];

var app = WebApplication.Create(args);

app.MapGet("/", () => Results.Html(h => Home(h, people)));

app.MapGet("/search", (string? q) => Results.Html(h => Rows(h,
    [.. people.Where(person => string.IsNullOrWhiteSpace(q)
        || person.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
        || person.Email.Contains(q, StringComparison.OrdinalIgnoreCase))])));

app.Run();

static void Home(Html h, (string Name, string Email)[] people)
{
    using (h.html())
    {
        using (h.head())
        {
            h.title("Active search");
            h.script(_src("https://unpkg.com/htmx.org@2.0.11"));
            h.style(Css);
        }
        using (h.body())
        {
            h.h1("Search people");
            h.input(_type("search"), _name("q"), _placeholder("Type a name or an email…"), _autofocus(),
                _hx_get("/search"), _hx_trigger("input changed delay:300ms, search"), _hx_target("#results"));
            using (h.table())
            {
                using (h.thead())
                using (h.tr())
                {
                    h.th("Name");
                    h.th("Email");
                }
                using (h.tbody(_id("results")))
                    Rows(h, people);
            }
        }
    }
}

static void Rows(Html h, (string Name, string Email)[] found)
{
    foreach (var (name, email) in found)
    {
        using (h.tr())
        {
            h.td(name);
            h.td($"{h.a(email, _href($"mailto:{email}"))}");
        }
    }

    if (found.Length == 0)
        h.tr($"{h.td("No one found.", _colspan(2), _class("empty"))}");
}

partial class Program
{
    const string Css = """
        body { font: 16px/1.5 system-ui, sans-serif; max-width: 36rem; margin: 3rem auto; padding: 0 1rem; }
        input { font: inherit; width: 100%; padding: .5rem; box-sizing: border-box; }
        table { width: 100%; border-collapse: collapse; margin-top: 1rem; }
        th, td { text-align: left; padding: .4rem; border-bottom: 1px solid #eee; }
        .empty { color: #999; }
        """;
}
