using System.IO.Compression;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;

namespace Codezerg.DirectHtml.Tests;

// The README's examples, so they keep compiling and keep saying what they write.
public class ReadmeTests
{
    private record Product(int Id, string Name, string Description);

    private record User(int Id, string Name, bool IsAdmin);

    [Fact]
    public void The_one_rule() =>
        Assert.Equal("<p>Hi</p><ul><li>One</li><li>Two</li></ul><div id=\"results\"></div>", Html.Render(h =>
        {
            h.p("Hi");

            using (h.ul())
            {
                h.li("One");
                h.li("Two");
            }

            h.div(_id("results"), "");
        }));

    [Fact]
    public void Text()
    {
        var (total, name, isNew) = (12.5m, "Ann", true);
        Assert.Equal("<p>Fish &amp; chips</p><td>12.50</td><p>Read the <a href=\"/docs\">docs</a>, Ann.</p><li>Tea <strong>new</strong></li>", Html.Render(h =>
        {
            h.p("Fish & chips");
            h.td($"{total:0.00}");
            h.p($"Read the {h.a(_href("/docs"), "docs")}, {name}.");
            h.li($"Tea {(isNew ? h.strong("new") : default)}");
        }));
    }

    [Fact]
    public void Attributes_lists_and_conditions()
    {
        var user = new User(7, "Ann", IsAdmin: true);
        User[] users = [user, new(8, "Bo", false)];
        bool isCurrent = false;
        Assert.Equal("<a href=\"/docs\">Docs</a><a href=\"/\" class=\"nav\">Home</a><input type=\"email\" name=\"email\" required maxlength=\"80\"><button aria-label=\"Close\" data-user-id=\"7\" hx-post=\"/close\">Close</button>" +
            "<li>Ann</li><li>Bo</li><a href=\"/admin\">Admin</a>", Html.Render(h =>
        {
            h.a(_href("/docs"), "Docs");
            h.a([_href("/"), _class("nav"), _class("active", isCurrent)], "Home");
            h.input(_type("email"), _name("email"), _required(), _maxlength(80));
            h.button([_aria("label", "Close"), _data("user-id", user.Id), _hx_post("/close")], "Close");

            foreach (var user in users)
                h.li(user.Name);

            if (user.IsAdmin)
                h.a(_href("/admin"), "Admin");
        }));
    }

    private record Order(int Id, string Customer, decimal Total, bool IsPaid, bool IsNew);

    [Fact]
    public void Or_write_html()
    {
        Order[] orders = [new(1, "Bo & Co", 12.5m, IsPaid: true, IsNew: true), new(2, "Ann", 3, false, false)];
        Assert.Equal("""
            <tr id="order-1" class="paid">
              <td>Bo &amp; Co</td>
              <td>12.50 <strong>new</strong></td>
            </tr><tr id="order-2">
              <td>Ann</td>
              <td>3.00 </td>
            </tr>
            """.ReplaceLineEndings("\n"), Html.Render(h =>
        {
            foreach (var order in orders)
                h.markup($"""
                    <tr id="order-{order.Id}" {_class("paid", order.IsPaid)}>
                      <td>{order.Customer}</td>
                      <td>{order.Total:0.00} {(order.IsNew ? h.strong("new") : default)}</td>
                    </tr>
                    """);
        }).ReplaceLineEndings("\n"));

        User[] users = [new(7, "Ann", true), new(8, "Bo", false)];
        static void Layout(Html h, string title, Action content) => h.markup($"""
            <!DOCTYPE html>
            <html lang="en">
              <head><title>{title}</title></head>
              <body>{content}</body>
            </html>
            """);
        Assert.Equal("""
            <!DOCTYPE html>
            <html lang="en">
              <head><title>Team</title></head>
              <body><ul><li>Ann</li><li>Bo</li></ul></body>
            </html>
            """.ReplaceLineEndings("\n"), Html.Render(h =>
                Layout(h, "Team", () => h.markup($"<ul>{h.each(users, user => h.li(user.Name))}</ul>"))).ReplaceLineEndings("\n"));
    }

    // The table of what the compiler says.
    [Theory]
    [InlineData("<div><p>{name}</p>", "<div> isn't closed.")]
    [InlineData("<buton>Save</buton>", "<buton> isn't an HTML element.")]
    [InlineData("<a href={name}>x</a>", "Put quotes around the value: href=\"{...}\".")]
    [InlineData("<script>go('{name}')</script>", "A value in <script> isn't safe")]
    [InlineData("<button onclick=\"go('{name}')\">x</button>", "Text in JavaScript isn't safe")]
    public async Task What_the_compiler_says(string html, string error) =>
        Assert.StartsWith(error, Assert.Single(await MistakeTests.Errors($"var name = \"\"; h.markup($\"\"\"{html}\"\"\");")).GetMessage());

    private static void ProductCard(Html h, Product product)
    {
        using (h.article(_class("card")))
        {
            h.h2(product.Name);
            h.p(product.Description);
            h.a(_href($"/products/{product.Id}"), "Details");
        }
    }

    private static void Layout(Html h, string title, Action content)
    {
        using (h.html(_lang("en")))
        {
            using (h.head())
            {
                h.meta(_charset("utf-8"));
                h.title(title);
                h.link(_rel("stylesheet"), _href("/app.css"));
            }
            using (h.body())
            {
                using (h.main())
                    content();
                h.footer("© 2026");
            }
        }
    }

    private static void Home(Html h, IEnumerable<Product> products) =>
        Layout(h, "Shop", () =>
        {
            h.h1("Our products");
            foreach (var product in products)
                ProductCard(h, product);
        });

    private static Html.Tag Panel(Html h, string heading)
    {
        var panel = h.section(_class("panel"));
        h.h2(heading);
        return panel;
    }

    private static Html.Written Price(Html h, decimal price) => h.span(_class("price"), $"${price:0.00}");

    private static void Card(Html h, string text, params ReadOnlySpan<Attr> attrs) => h.div([_class("card"), .. attrs], text);

    private static readonly Attr[] Primary = [_class("btn btn-primary"), _type("button")];

    [Fact]
    public void Components()
    {
        Assert.Equal("<!DOCTYPE html>\n<html lang=\"en\"><head><meta charset=\"utf-8\"><title>Shop</title><link rel=\"stylesheet\" href=\"/app.css\"></head>" +
            "<body><main><h1>Our products</h1><article class=\"card\"><h2>Tea</h2><p>Green</p><a href=\"/products/1\">Details</a></article></main><footer>© 2026</footer></body></html>",
            Html.Render(h => Home(h, [new Product(1, "Tea", "Green")])));

        string? url = "/";
        Assert.Equal("<section class=\"panel\"><h2>Orders</h2><p>None yet.</p></section><p>Only <span class=\"price\">$12.50</span> today.</p><div class=\"card wide\" id=\"hi\">Hi</div>" +
            "<button class=\"btn btn-primary\" type=\"button\">Save</button><a href=\"/\"><img src=\"logo.svg\" alt=\"Home\"></a>", Html.Render(h =>
        {
            using (Panel(h, "Orders"))
                h.p("None yet.");
            h.p($"Only {Price(h, 12.5m)} today.");
            Card(h, "Hi", _class("wide"), _id("hi"));
            h.button(Primary, "Save");
            using (url != null ? h.a(_href(url)) : default)
                h.img(_src("logo.svg"), _alt("Home"));
        }));
    }

    private class Shop { public IAsyncEnumerable<Product> Products() => Rows().Take(2); }

    private static async Task LayoutAsync(Html h, string title, Func<Task> content)
    {
        using (h.html(_lang("en")))
        {
            using (h.head())
                h.title(title);
            using (h.body())
                await content();
        }
    }

    private static Task Report(Html h, Shop db) =>
        LayoutAsync(h, "Report", async () =>
        {
            await foreach (var product in db.Products())
                h.p(product.Name);
        });

    [Fact]
    public async Task An_await_in_a_hole() =>
        Assert.Equal("<p id=\"total\">Total: 5</p>", await Html.RenderAsync(async h => h.p(_id("total"), $"Total: {await Task.FromResult(5)}")));

    [Fact]
    public async Task Pages_that_await() =>
        Assert.Equal("<!DOCTYPE html>\n<html lang=\"en\"><head><title>Report</title></head><body><p>Row 1</p><p>Row 2</p></body></html>", await Html.RenderAsync(h => Report(h, new Shop())));

    private static async IAsyncEnumerable<Product> Rows()
    {
        for (int id = 1; id <= 1000; id++) { if (id % 250 == 0) await Task.Yield(); yield return new Product(id, $"Row {id}", ""); }
    }

    private static void NotFound(Html h) => h.p("Not here");

    [Fact]
    public async Task To_a_file()
    {
        var folder = Directory.CreateTempSubdirectory().FullName;
        string plain = Path.Combine(folder, "index.html"), zipped = plain + ".gz", large = plain + ".large";
        try
        {
            Product[] products = [new(1, "Café", "Good")];
            {
                using var file = File.Create(plain);
                Html.Render(file, h => Home(h, products));

                using var zip = new GZipStream(File.Create(zipped), CompressionLevel.Optimal);
                Html.Render(zip, h => Home(h, products));

                using var stream = File.Create(large);
                using var h = new Html(stream, bufferSize: 64 * 1024);
                Home(h, products);
                h.CheckClosed();
                await h.FlushAsync();
            }

            var expected = Html.Render(h => Home(h, products));
            Assert.Equal(expected, File.ReadAllText(plain));
            Assert.Equal(expected, File.ReadAllText(large));
            using var reader = new StreamReader(new GZipStream(File.OpenRead(zipped), CompressionMode.Decompress));
            Assert.Equal(expected, await reader.ReadToEndAsync());
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public async Task Asp_net_core()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        await using var app = builder.Build();
        string[] items = ["Milk"];

        app.MapGet("/missing", () => Results.Html(h => NotFound(h), statusCode: 404));
        app.MapGet("/report", () => Results.Html(async h =>
        {
            using (h.table())
            {
                await foreach (var row in Rows())
                {
                    h.markup($"<tr><td>{row.Id}</td><td>{row.Name}</td></tr>");
                    if (row.Id % 500 == 0)
                        await h.FlushAsync();
                }
            }
        }));
        app.MapGet("/items", (HttpRequest request) => Results.Html(h =>
        {
            if (request.WantsFragment())
                Items(h, items);
            else
                Layout(h, "Items", () => Items(h, items));
        }));
        await app.StartAsync();
        var client = app.GetTestClient();

        Assert.Equal(404, (int)(await client.GetAsync("/missing")).StatusCode);
        var report = await client.GetStringAsync("/report");
        Assert.StartsWith("<table><tr><td>1</td><td>Row 1</td></tr>", report);
        Assert.EndsWith("<tr><td>1000</td><td>Row 1000</td></tr></table>", report);
        Assert.StartsWith("<!DOCTYPE html>", await client.GetStringAsync("/items"));
        client.DefaultRequestHeaders.Add("HX-Request", "true");
        Assert.Equal("<ul><li>Milk</li></ul>", await client.GetStringAsync("/items"));

        static void Items(Html h, string[] items) { using (h.ul()) foreach (var item in items) h.li(item); }
    }

    [Fact]
    public void Htmx() =>
        Assert.Equal("<input type=\"search\" name=\"q\" hx-get=\"/search\" hx-trigger=\"input changed delay:300ms\" hx-target=\"#results\">" +
            "<button hx-delete=\"/items/7\" hx-confirm=\"Sure?\" hx-swap=\"outerHTML swap:200ms\">Delete</button><form hx-post=\"/items\" hx-on::after-request=\"this.reset()\"></form>", Html.Render(h =>
        {
            var id = 7;
            h.input(_type("search"), _name("q"), _hx_get("/search"), _hx_trigger("input changed delay:300ms"), _hx_target("#results"));
            h.button([_hx_delete($"/items/{id}"), _hx_confirm("Sure?"), _hx_swap("outerHTML swap:200ms")], "Delete");
            h.form([_hx_post("/items"), _hx_on("::after-request", "this.reset()")], "");
        }));

    [Fact]
    public void Json_data_in_a_script_is_safe()
    {
        var data = new { name = "</script><!--<script>" };
        Assert.Equal("<script type=\"application/json\">{\"name\":\"\\u003C/script\\u003E\\u003C!--\\u003Cscript\\u003E\"}</script>",
            Html.Render(h => h.script(_type("application/json"), System.Text.Json.JsonSerializer.Serialize(data))));
    }
}
