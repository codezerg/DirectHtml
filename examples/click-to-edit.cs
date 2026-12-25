#:sdk Microsoft.NET.Sdk.Web
#:project ../src/Codezerg.DirectHtml.AspNetCore/Codezerg.DirectHtml.AspNetCore.csproj
using Codezerg.DirectHtml;
using static Codezerg.DirectHtml.Attrs;

// Click to edit: a contact turns into a form, and back. The same pattern as https://htmx.org/examples/click-to-edit/
var contact = new Contact("Ada", "Lovelace", "ada@example.com");

var app = WebApplication.Create(args);

app.MapGet("/", () => Results.Html(h => Home(h, contact)));
app.MapGet("/contact", () => Results.Html(h => Show(h, contact)));
app.MapGet("/contact/edit", () => Results.Html(h => Edit(h, contact)));
app.MapPut("/contact", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    contact = new Contact(form["first"].ToString(), form["last"].ToString(), form["email"].ToString());
    return Results.Html(h => Show(h, contact));
});

app.Run();

static void Home(Html h, Contact c)
{
    using (h.html())
    {
        using (h.head())
        {
            h.title("Click to edit");
            h.script(_src("https://unpkg.com/htmx.org@2.0.11"));
            h.style(Css);
        }
        using (h.body())
        {
            h.h1("Contact");
            Show(h, c);
        }
    }
}

// Both views replace themselves: hx-target="this" with hx-swap="outerHTML", which the buttons inside inherit.
static void Show(Html h, Contact c)
{
    using (h.div(_class("card"), _hx_target("this"), _hx_swap("outerHTML")))
    {
        h.p($"{h.strong("Name:")} {c.First} {c.Last}");
        h.p($"{h.strong("Email:")} {c.Email}");
        h.button("Edit", _hx_get("/contact/edit"));
    }
}

static void Edit(Html h, Contact c)
{
    using (h.form(_class("card"), _hx_put("/contact"), _hx_target("this"), _hx_swap("outerHTML")))
    {
        Field(h, "First name", "first", c.First);
        Field(h, "Last name", "last", c.Last);
        Field(h, "Email", "email", c.Email, type: "email");
        h.button("Save");
        h.button("Cancel", _type("button"), _hx_get("/contact"));
    }
}

static void Field(Html h, string caption, string name, string value, string type = "text") =>
    h.label($"{caption} {h.input(_type(type), _name(name), _value(value), _required())}");

record Contact(string First, string Last, string Email);

partial class Program
{
    const string Css = """
        body { font: 16px/1.5 system-ui, sans-serif; max-width: 30rem; margin: 3rem auto; padding: 0 1rem; }
        .card { border: 1px solid #ddd; border-radius: .5rem; padding: 1rem; }
        label { display: block; margin-bottom: .75rem; }
        input { display: block; font: inherit; width: 100%; padding: .4rem; box-sizing: border-box; }
        button { font: inherit; padding: .4rem .8rem; margin-right: .5rem; }
        """;
}
