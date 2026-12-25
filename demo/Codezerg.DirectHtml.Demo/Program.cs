// A shopping list with htmx. Run it with `dotnet run` and open the URL it prints.
using Codezerg.DirectHtml;
using Codezerg.DirectHtml.Demo;

var app = WebApplication.Create(args);
var list = new ShoppingList();

// The whole page, or only the list when htmx asks for it (the filter box does).
app.MapGet("/", (HttpRequest request, string? q) => Results.Html(h =>
{
    if (request.WantsFragment())
        Views.Items(h, list.Find(q));
    else
        Views.Home(h, list.Find(q), q);
}));

app.MapPost("/items", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    list.Add(form["name"].ToString());
    return Items();
});

app.MapPost("/items/{id:int}/toggle", (int id) =>
{
    list.Toggle(id);
    return Items();
});

app.MapDelete("/items/{id:int}", (int id) =>
{
    list.Remove(id);
    return Items();
});

app.Run();

IResult Items() => Results.Html(h => Views.Items(h, list.Find(null)));
