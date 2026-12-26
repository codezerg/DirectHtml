// The same page with DirectHtml, written the way you'd write it: values in $"..." holes.
using System.Globalization;
using static Codezerg.DirectHtml.Attrs;

namespace Codezerg.DirectHtml.Perf;

public static class Pages
{
    public static void Card(Html h, Order order)
    {
        using (h.article(_class("card"), _class("paid", order.Status == "paid")))
        {
            h.h2(order.Customer);
            h.p(_class("price"), $"${order.Total:0.00}");
            h.a(_href($"/orders/{order.Id}"), "Details");
        }
    }

    public static void OrdersPage(Html h, IReadOnlyList<Order> orders, string status)
    {
        using (h.html(_lang("en")))
        {
            using (h.head())
            {
                h.meta(_charset("utf-8"));
                h.meta(_name("viewport"), _content("width=device-width, initial-scale=1"));
                h.title("Orders");
                h.link(_rel("stylesheet"), _href("/app.css"));
                h.script(_src("https://unpkg.com/htmx.org@2.0.4"));
            }
            using (h.body())
            {
                using (h.header())
                using (h.nav(_class("filter")))
                {
                    FilterLink(h, "/orders", "All", status == null);
                    FilterLink(h, "/orders?status=open", "Open", status == "open");
                    FilterLink(h, "/orders?status=paid", "Paid", status == "paid");
                }
                using (h.main())
                {
                    h.h1("Orders");
                    using (h.table(_id("orders")))
                    {
                        using (h.thead())
                        using (h.tr())
                        {
                            h.th("#");
                            h.th("Customer");
                            h.th("Placed");
                            h.th("Total");
                            h.th("");
                        }
                        using (h.tbody())
                        {
                            foreach (var o in orders)
                                Row(h, o);
                        }
                    }
                }
                using (h.footer())
                    h.p("© 2026");
            }
        }
    }

    private static void FilterLink(Html h, string href, string text, bool current) =>
        h.a([_href(href), _class("current", current), _aria("current", current ? "page" : null)], text);

    private static void Row(Html h, Order o)
    {
        var placed = o.Placed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        using (h.tr(_id($"order-{o.Id}"), _class(o.Status)))
        {
            h.td($"{o.Id}");
            h.td(o.Customer);
            using (h.td())
                h.time(_datetime(placed), placed);
            h.td($"{o.Total:0.00}");
            using (h.td())
                h.button([_hx_post($"/orders/{o.Id}/pay"), _hx_target("closest tr"), _hx_swap("outerHTML"), _disabled(o.Status == "paid")], "Mark paid");
        }
    }
}
