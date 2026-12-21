// The same page written with DirectHtml (src/Codezerg.DirectHtml). Data formatting is kept identical to the
// library page (same ToString calls, same interpolated strings), so only the structure differs.
using System.Globalization;
using Spike.Library;
using Codezerg.DirectHtml;
using static Codezerg.DirectHtml.Attrs;

namespace Spike.Functions;

public static class Pages
{
    public static void Card(Html h, Order order)
    {
        using (h.article(_class("card"), _class("paid", order.Status == "paid")))
        {
            h.h2(order.Customer);
            h.p("$" + order.Total.ToString("0.00", CultureInfo.InvariantCulture), _class("price"));
            h.a("Details", _href($"/orders/{order.Id}"));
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
                h.script(_src("https://unpkg.com/htmx.org" + "@" + "2.0.4"));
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
        h.a(text, _href(href), _class("current", current), _aria("current", current ? "page" : null));

    private static void Row(Html h, Order o)
    {
        using (h.tr(_id($"order-{o.Id}"), _class(o.Status)))
        {
            h.td(o.Id.ToString(CultureInfo.InvariantCulture));
            h.td(o.Customer);
            using (h.td())
                h.time(o.Placed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), _datetime(o.Placed.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            h.td(o.Total.ToString("0.00", CultureInfo.InvariantCulture));
            using (h.td())
                h.button("Mark paid", _hx_post($"/orders/{o.Id}/pay"), _hx_target("closest tr"), _hx_swap("outerHTML"), _disabled(o.Status == "paid"));
        }
    }
}
