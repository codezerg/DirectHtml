// The same page with h.markup: HTML as it is, with values in the holes. On lines of their own only by adding up $"...", because
// every version has to give the same HTML, without a space more.
using static Codezerg.DirectHtml.Attrs;

namespace Codezerg.DirectHtml.Perf;

public static class MarkupPages
{
    public static void Card(Html h, Order order) => h.markup(
        $"""<article class="card{(order.Status == "paid" ? " paid" : null)}">""" +
        $"""<h2>{order.Customer}</h2><p class="price">${order.Total:0.00}</p><a href="/orders/{order.Id}">Details</a></article>""");

    public static void OrdersPage(Html h, IReadOnlyList<Order> orders, string status) => h.markup(
        $"""<!DOCTYPE html>{'\n'}<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">""" +
        $"""<title>Orders</title><link rel="stylesheet" href="/app.css"><script src="https://unpkg.com/htmx.org@2.0.4"></script></head>""" +
        $"""<body><header><nav class="filter">{FilterLink(h, "/orders", "All", status == null)}{FilterLink(h, "/orders?status=open", "Open", status == "open")}""" +
        $"""{FilterLink(h, "/orders?status=paid", "Paid", status == "paid")}</nav></header>""" +
        $"""<main><h1>Orders</h1><table id="orders"><thead><tr><th>#</th><th>Customer</th><th>Placed</th><th>Total</th><th></th></tr></thead>""" +
        $"""<tbody>{h.each(orders, o => Row(h, o))}</tbody></table></main><footer><p>© 2026</p></footer></body></html>""");

    private static Html.Written FilterLink(Html h, string href, string text, bool current) =>
        h.markup($"""<a href="{href}" {_class("current", current)} {_aria("current", current ? "page" : null)}>{text}</a>""");

    private static Html.Written Row(Html h, Order o) => h.markup(
        $"""<tr id="order-{o.Id}" class="{o.Status}"><td>{o.Id}</td><td>{o.Customer}</td><td><time datetime="{o.Placed:yyyy-MM-dd}">{o.Placed:yyyy-MM-dd}</time></td><td>{o.Total:0.00}</td>""" +
        $"""<td><button hx-post="/orders/{o.Id}/pay" hx-target="closest tr" hx-swap="outerHTML" {_disabled(o.Status == "paid")}>Mark paid</button></td></tr>""");
}
