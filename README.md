<img src="https://raw.githubusercontent.com/codezerg/DirectHtml/main/docs/icon.png" width="72" align="right" alt="">

# DirectHtml

[![NuGet](https://img.shields.io/nuget/v/Codezerg.DirectHtml.AspNetCore.svg?label=nuget)](https://www.nuget.org/packages/Codezerg.DirectHtml.AspNetCore)
[![CI](https://github.com/codezerg/DirectHtml/actions/workflows/ci.yml/badge.svg)](https://github.com/codezerg/DirectHtml/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/codezerg/DirectHtml/blob/main/LICENSE)

**HTML in plain C#, written straight to the response.** Write it as functions or as HTML, or mix the two. Each call writes its tag as it runs, and nothing is built first. A page costs about what a hand-written `StringBuilder` costs, and its structure allocates nothing.

A whole web app, in one file:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:package Codezerg.DirectHtml.AspNetCore@2.0.0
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
    h.button([_hx_post("/click"), _hx_swap("outerHTML")], $"Clicks: {count}");
```

Save it as `app.cs` and run `dotnet run app.cs`. It needs the .NET 10 SDK, and nothing else.

## The one rule to remember

**An element with text is complete. An element without text is open, and goes in a `using`.**

```csharp
h.p("Hi");                          // <p>Hi</p>

using (h.ul())                      // <ul>
{
    h.li("One");                    //   <li>One</li>
    h.li("Two");                    //   <li>Two</li>
}                                   // </ul>

h.div(_id("results"), "");          // <div id="results"></div>   an empty element has an empty text
```

Forget the `using` and it doesn't compile: *'h.ul()' opens an element that nothing closes.*

## The rest

**Text is encoded, and `$"..."` takes values and elements.** An element in a hole is written right where it stands:

```csharp
h.p("Fish & chips");                                      // <p>Fish &amp; chips</p>
h.td($"{order.Total:0.00}");                              // <td>12.50</td>, without making a string
h.p($"Read the {h.a(_href("/docs"), "docs")}, {name}.");  // <p>Read the <a href="/docs">docs</a>, Ann.</p>
h.li($"Tea {(isNew ? h.strong("new") : default)}");       // default writes nothing
```

**Attributes come before the text, as in HTML, and start with `_`.** The name is the HTML name, with `_` for a dash. More than one in front of a text go in `[ ]`:

```csharp
h.a(_href("/docs"), "Docs");
h.a([_href("/"), _class("nav"), _class("active", isCurrent)], "Home");
h.input(_type("email"), _name("email"), _required(), _maxlength(80));
h.button([_aria("label", "Close"), _data("user-id", user.Id), _hx_post("/close")], "Close");
```

- Classes add up. `_class("active", isCurrent)` is there only when `isCurrent` is true.
- A null value leaves the attribute out, text or number: `_title(maybeNull)`. So does `false` on a flag: `_disabled(isLocked)`.
- Anything else: `_attr("x-data", "{ open: false }")`, or `_attr("pill")` for a bare one.

**Lists and conditions are C#.** There is nothing to learn:

```csharp
foreach (var user in users)
    h.li(user.Name);

if (user.IsAdmin)
    h.a(_href("/admin"), "Admin");
```

## Or write HTML

`h.markup` takes HTML as it is, with values in the holes. The values are encoded:

```csharp
foreach (var order in orders)
    h.markup($"""
        <tr id="order-{order.Id}" {_class("paid", order.IsPaid)}>
          <td>{order.Customer}</td>
          <td>{order.Total:0.00} {(order.IsNew ? h.strong("new") : default)}</td>
        </tr>
        """);
```

**The compiler reads the HTML.** A typo or a value in a dangerous place is an error with a red line under it, while you type:

| You write | The compiler says |
|---|---|
| `<div><p>{name}</p>` | `<div>` isn't closed. |
| `<buton>Save</buton>` | `<buton>` isn't an HTML element. |
| `<a href={url}>` | Put quotes around the value: `href="{...}"`. |
| `<script>go('{name}')</script>` | A value in `<script>` isn't safe. |
| `<button onclick="go('{name}')">` | Text in JavaScript isn't safe. |

**Functions and HTML mix both ways.** In a hole go values, attributes, elements, components, lists and the content of a layout:

```csharp
static void Layout(Html h, string title, Action content) => h.markup($"""
    <!DOCTYPE html>
    <html lang="en">
      <head><title>{title}</title></head>
      <body>{content}</body>
    </html>
    """);

Layout(h, "Team", () => h.markup($"<ul>{h.each(users, user => h.li(user.Name))}</ul>"));
```

Use what reads best. HTML is pleasant for a card or a table row, and for what you copy from a design. Functions are pleasant where there is more C# than HTML.

What a markup opens, it also closes. To open an element here and close it later, use a function in a `using`.

That's the whole library. Every element, attribute and event in the [HTML Standard](https://html.spec.whatwg.org/multipage/indices.html) is there, checked by a test, and your editor explains each one as you type.

## Install

For a web app:

```
dotnet add package Codezerg.DirectHtml.AspNetCore
```

It brings the core package with it. To write HTML anywhere else, such as emails, reports or static sites, use the core package on its own:

```
dotnet add package Codezerg.DirectHtml
```

Both need .NET 10 or later. For older versions and .NET Framework there is [FluentHtml](https://github.com/codezerg/FluentHtml).

## Components are functions

A component takes `h` and writes:

```csharp
static void ProductCard(Html h, Product product)
{
    using (h.article(_class("card")))
    {
        h.h2(product.Name);
        h.p(product.Description);
        h.a(_href($"/products/{product.Id}"), "Details");
    }
}
```

A layout takes its content as a function:

```csharp
static void Layout(Html h, string title, Action content)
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

static void Home(Html h, IEnumerable<Product> products) =>
    Layout(h, "Shop", () =>
    {
        h.h1("Our products");
        foreach (var product in products)
            ProductCard(h, product);
    });
```

### Pages that await

Best is to load the data first and then write the page, as above. When a page has to await, its functions are async and return a `Task`, and a layout takes its content as a `Func<Task>`:

```csharp
static async Task LayoutAsync(Html h, string title, Func<Task> content)
{
    using (h.html(_lang("en")))
    {
        using (h.head())
            h.title(title);
        using (h.body())
            await content();
    }
}

static Task Report(Html h, Shop db) =>
    LayoutAsync(h, "Report", async () =>
    {
        await foreach (var product in db.Products())
            h.p(product.Name);
    });
```

Forget an `await`, or pass an `async () =>` to a layout that takes an `Action`, and it doesn't compile: *Nothing waits for this async function.* C# itself says nothing there, and the page would go out unfinished.

An `await` can also stand in a hole: `h.p(_id("total"), $"Total: {await db.Total()}")`. Only attributes in `[ ]` can't wait for it. Await first there: `var total = await db.Total();`.

### More shapes

When you need them:

```csharp
// Goes in a using, like an element: return the open element.
static Html.Tag Panel(Html h, string heading)
{
    var panel = h.section(_class("panel"));
    h.h2(heading);
    return panel;
}
using (Panel(h, "Orders"))
    h.p("None yet.");

// Goes in a hole: return what the element returns.
static Html.Written Price(Html h, decimal price) => h.span(_class("price"), $"${price:0.00}");
h.p($"Only {Price(h, 12.5m)} today.");                   // <p>Only <span class="price">$12.50</span> today.</p>

// Takes more attributes from its caller.
static void Card(Html h, string text, params ReadOnlySpan<Attr> attrs) => h.div([_class("card"), .. attrs], text);
Card(h, "Hi", _class("wide"), _id("hi"));                // <div class="card wide" id="hi">Hi</div>

// A set of attributes is an array.
static readonly Attr[] Primary = [_class("btn btn-primary"), _type("button")];
h.button(Primary, "Save");

// A wrapper that isn't always there.
using (url != null ? h.a(_href(url)) : default)
    h.img(_src("logo.svg"), _alt("Home"));
```

## ASP.NET Core

`Results.Html` answers with a page. It works in minimal APIs, controllers, one-file apps and Native AOT, with nothing to set up:

```csharp
app.MapGet("/", () => Results.Html(h => Home(h, db.Products)));
app.MapGet("/missing", () => Results.Html(h => NotFound(h), statusCode: 404));
app.MapGet("/error", () => Results.Html(h => Sorry(h)));     // for UseExceptionHandler("/error"): the status stays 500
```

**An error stays an error page.** The page is sent once it's complete, so an exception halfway gives a proper 500, never half a page with status 200.

**Long pages can stream.** `await h.FlushAsync()` sends what's written so far. The browser can start on the `<head>` while the database is still working, and a report of a million rows never sits in memory:

```csharp
app.MapGet("/report", () => Results.Html(async h =>
{
    using (h.table())
    {
        await foreach (var row in db.Rows())
        {
            h.markup($"<tr><td>{row.Id}</td><td>{row.Name}</td></tr>");
            if (row.Id % 500 == 0)
                await h.FlushAsync();        // also stops the page when the browser is gone
        }
    }
}));
```

After the first flush the status code is out, so an error can no longer become an error page.

`Results.Html` is what holds the page back. To send a page as it is written, give the writer the response itself: `new Html(response.BodyWriter)`. Not `response.Body`, which refuses to be written to without `await`; that doesn't compile.

## htmx

Every attribute of htmx 2 and htmx 4 is there, with values written as in the htmx docs:

```csharp
h.input(_type("search"), _name("q"), _hx_get("/search"), _hx_trigger("input changed delay:300ms"), _hx_target("#results"));
h.button([_hx_delete($"/items/{id}"), _hx_confirm("Sure?"), _hx_swap("outerHTML swap:200ms")], "Delete");
h.form([_hx_post("/items"), _hx_on("::after-request", "this.reset()")], "");
```

In htmx 4, an attribute meant for the elements inside says so: `_hx_target("#list").inherited()` writes `hx-target:inherited="#list"`.

Send the whole page to a browser, and only the part that changed to htmx:

```csharp
app.MapGet("/items", (HttpRequest request) => Results.Html(h =>
{
    if (request.WantsFragment())
        Items(h, items);
    else
        Layout(h, "Items", () => Items(h, items));
}));
```

The same URL now has two answers, so `WantsFragment()` also adds the headers it looks at to the response's `Vary` header. Without that, the Back button can show the cached part as if it were the page.

- **Request:** `WantsFragment()`, `IsHtmx()`, `IsBoosted()`, `IsHistoryRestore()`, `HtmxTarget()`, `HtmxCurrentUrl()`, `HtmxPrompt()`, `HtmxTrigger()` and `HtmxTriggerName()` (htmx 2), `HtmxSource()` (htmx 4).
- **Response,** chainable: `HxTrigger`, `HxRedirect`, `HxLocation`, `HxRefresh`, `HxPushUrl`, `HxReplaceUrl`, `HxRetarget`, `HxReswap`, `HxReselect`, and `HxTriggerAfterSwap` and `HxTriggerAfterSettle` (htmx 2).

## Without a web server

For emails, reports, static sites and tests, use the core package on its own:

```csharp
string html = Html.Render(h => Invoice(h, order));                // to a string
string page = await Html.RenderAsync(h => Report(h, db));         // a page that awaits
string pretty = Html.RenderIndented(h => Invoice(h, order));      // with line breaks, to read in a console or a test

using var file = File.Create("index.html");                       // to a file, or any other Stream or TextWriter
Html.Render(file, h => Home(h, posts));

using var zip = new GZipStream(File.Create("index.html.gz"), CompressionLevel.Optimal);
Html.Render(zip, h => Home(h, posts));                            // compressed on the way
```

A file gets the page as it is written, 4,096 characters at a time, so a page of any length takes the same little memory. If a page fails midway, the file has its first part. Where that matters, render to a string first.

To choose the size yourself, or to write several pages to one stream, create the writer:

```csharp
using var h = new Html(stream, bufferSize: 64 * 1024);
Home(h, posts);
h.CheckClosed();                                                  // throws if an element is still open
await h.FlushAsync();                                             // or h.Flush(), in code that doesn't await
```

## Speed

A page with a layout and a table of 100 orders, 24 KB. All versions give the same HTML. .NET 10, i5-12400F:

| | Time | Allocated | Pages a second |
|---|---|---|---|
| **DirectHtml, `h.markup`** | **25 µs** | **0.5 KB** | **74,000** |
| **DirectHtml, functions** | **38 µs** | **14 KB** | **63,000** |
| By hand, with a `StringBuilder` | 36 µs | 184 KB | |
| [FluentHtml](https://github.com/codezerg/FluentHtml) | 141 µs | 372 KB | 20,000 |

The time is the median of a page written as UTF-8 to a response. Between runs, by hand varies from 33 to 39 µs, functions from 38 to 41, and `h.markup` from 24 to 26. Pages a second is Kestrel with 50 clients on the same machine. The 14 KB is the values of attributes, such as `_href($"/orders/{o.Id}")`, which are strings; in `h.markup` they go straight into the page. The elements and attributes themselves allocate nothing, which a test checks. Run it yourself: `dotnet run -c Release --project perf/Codezerg.DirectHtml.Perf`.

## DirectHtml or FluentHtml?

[FluentHtml](https://github.com/codezerg/FluentHtml) is the sister library, with the same names. It builds the page as objects and then renders it.

| | FluentHtml | DirectHtml |
|---|---|---|
| A page is | one expression: `ul(each(users, u => li(u.Name)))` | statements: `using (h.ul()) foreach (...) h.li(u.Name);` |
| A component returns | an element, which you can change or pass around | nothing; it writes |
| Runs on | .NET and .NET Framework | .NET 10 and later |
| Choose it for | the shortest code | big or busy pages, streaming, plain `foreach` and `if` |

In one page, use one or the other. To put a FluentHtml element in a DirectHtml page, write `h.raw(element.Render())`.

## When you need more

| You want | Write |
|---|---|
| Text between elements in a block | `h.text("...")` |
| HTML with values in it | `h.markup($"<b>{name}</b>")` |
| HTML you trust, such as an SVG icon or Markdown output | `h.raw("<svg>…</svg>")` |
| A list inside a hole | `{h.each(users, user => h.li(user.Name))}` |
| An element that isn't in HTML, such as a web component | `h.tag("sl-button", _attr("variant", "primary"), "Save")` |
| An element whose name you work out | `h.tag($"h{level}", "Title")` |
| JavaScript and CSS | `h.script("go();")`, `h.script(_src("/app.js"))`, `h.style("p { margin: 0 }")` |
| A comment | `h.comment("cached 5 min")` |

## Good to know

- **Text in `<script>` and `<style>` is not encoded,** because encoding breaks code. Never put user input there. `h.script($"go('{name}')")` doesn't compile, so that nobody takes it for encoded; if you trust the values, write `h.script((string)$"...")`. For data, `h.script(_type("application/json"), JsonSerializer.Serialize(data))` is safe.
- **`h.raw` is not encoded either.** Everything else is, attributes included. `h.raw($"<b>{name}</b>")` doesn't compile; `h.markup` does, and encodes the name.
- **A `javascript:` link is still a link.** Encoding can't make a URL from a user safe, in a function or in `h.markup`; check that it starts with `https://` or `/`.
- **Text follows the visitor's language, attributes don't.** For a German visitor, `h.p($"{12.5}")` writes `12,5`, but `_style($"width: {12.5}%")` always writes `12.5%`, because browsers read attributes. `h.markup` does the same: a number between tags follows the visitor, a number in a tag doesn't. For an attribute that people read, format the value yourself: `_title($"Total: {total.ToString("0.00")}")`.
- **That works when the `$"..."` is passed directly.** A string made earlier, or in a condition such as `_style(wide ? $"width: {w}%" : null)`, has already been formatted by C#. Put the condition around the attribute: `wide ? _style($"width: {w}%") : default`.
- **Numbers aren't text:** write `h.td($"{count}")`, not `h.td(count)`.
- **If the same attribute is given twice, both are written,** and browsers use the first. Only `_class` adds up.
- **`h` belongs to one request.** Don't share it between threads.
- **An exception inside `$"..."` leaves the text before it on the page,** if you catch it and go on. An element that was open there is closed at the end of the block around it. Work out what can fail first: `var stock = GetStock(); h.p($"Stock: {stock}");`.

## Examples

Each example is one file. Copy it anywhere and run `dotnet run <name>.cs`.

| Example | What it shows |
|---|---|
| [counter.cs](https://github.com/codezerg/DirectHtml/blob/main/examples/counter.cs) | A button that counts clicks |
| [active-search.cs](https://github.com/codezerg/DirectHtml/blob/main/examples/active-search.cs) | A table that filters as you type |
| [click-to-edit.cs](https://github.com/codezerg/DirectHtml/blob/main/examples/click-to-edit.cs) | A contact that turns into a form, and back |
| [infinite-scroll.cs](https://github.com/codezerg/DirectHtml/blob/main/examples/infinite-scroll.cs) | Rows that load as you scroll |
| [streaming.cs](https://github.com/codezerg/DirectHtml/blob/main/examples/streaming.cs) | A long report that shows while it's still being written |

[`demo/`](https://github.com/codezerg/DirectHtml/tree/main/demo/Codezerg.DirectHtml.Demo) is a fuller app, a shopping list with a layout, components, a filter box, and add, toggle and delete. Run it with `dotnet run --project demo/Codezerg.DirectHtml.Demo`.

<img src="https://raw.githubusercontent.com/codezerg/DirectHtml/main/docs/demo.png" width="480" alt="The demo shopping list running in a browser">

**Working with an AI assistant?** [`Codezerg.DirectHtml.llms.txt`](https://github.com/codezerg/DirectHtml/blob/main/Codezerg.DirectHtml.llms.txt) describes the whole library in one file.

## Coming from 1.x

Version 2 breaks things, and nearly always the compiler tells you where:

- Attributes come before the text: `h.a("Home", _href("/"))` is now `h.a(_href("/"), "Home")`, and several go in `[ ]`.
- `h.raw($"<b>{name}</b>")` is now `h.markup($"<b>{name}</b>")`, which encodes the name.
- `HasFlushed` and `GetByteCount` are gone.
- One thing changes silently: a `TextWriter` or a `Stream` gets the page while it's written, not at the end. If a page fails midway, its first part is already there. `Results.Html` still sends nothing until the page is complete.

## Credits

The naming rule, attributes with `_` in front, comes from [Giraffe.ViewEngine](https://github.com/giraffe-fsharp/Giraffe.ViewEngine) by way of FluentHtml.

## License

MIT
