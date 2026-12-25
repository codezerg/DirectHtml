#:sdk Microsoft.NET.Sdk.Web
#:project ../src/Codezerg.DirectHtml.AspNetCore/Codezerg.DirectHtml.AspNetCore.csproj
using Codezerg.DirectHtml;
using static Codezerg.DirectHtml.Attrs;

// Streaming: a long report from a slow source. The heading shows at once and the rows follow as they arrive.
// The server never holds more than a hundred of them, however long the report is.
var app = WebApplication.Create(args);

app.MapGet("/", (HttpContext context) => Results.Html(async h =>
{
    using (h.html())
    {
        using (h.head())
        {
            h.title("Orders");
            h.style("body { font: 16px/1.5 system-ui, sans-serif; margin: 3rem auto; max-width: 30rem } td { padding: 0 1rem 0 0 }");
        }
        using (h.body())
        {
            h.h1("Orders");
            await h.FlushAsync();                   // the browser shows the heading while the first rows are on their way

            decimal total = 0;
            using (h.table())
            {
                await foreach (var order in Orders(context.RequestAborted))
                {
                    using (h.tr())
                    {
                        h.td($"{order.Id}");
                        h.td(order.Customer);
                        h.td($"${order.Total:0.00}");
                    }
                    total += order.Total;
                    if (order.Id % 100 == 0)
                        await h.FlushAsync();       // stops the page if the browser is gone
                }
            }
            h.p($"Total: {h.strong($"${total:0.00}")}");
        }
    }
}));

app.Run();

// Stands in for a database: 2,000 orders in about two seconds.
static async IAsyncEnumerable<Order> Orders([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
{
    for (int id = 1; id <= 2000; id++)
    {
        if (id % 100 == 0)
            await Task.Delay(100, cancellationToken);
        yield return new Order(id, $"Customer {id}", id * 1.25m);
    }
}

record Order(int Id, string Customer, decimal Total);
