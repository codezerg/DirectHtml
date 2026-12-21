// Variant from before DirectHtml was split off: a writer that reuses FluentHtml's attributes (HtmlAttribute objects),
// as if the function style were added to FluentHtml itself. Both styles are imported in the same file to check for clashes:
// `using static Codezerg.FluentHtml.Html` brings today's div/p/_class; elements in the function style
// are instance methods on the writer, reached through `h.`.
using System.Globalization;
using Codezerg.FluentHtml;
using Spike.Library;
using static Codezerg.FluentHtml.Html;

namespace Spike.LibAttrs;

public sealed class Writer
{
    private readonly TextWriter _out;
    private char[] _buffer;

    public Writer(TextWriter output) => _out = output;

    public readonly struct Tag : IDisposable
    {
        private readonly Writer _h;
        private readonly string _name;
        internal Tag(Writer h, string name) { _h = h; _name = name; }
        public void Dispose() => _h.End(_name);
    }

    public Tag Open(string name, ReadOnlySpan<HtmlAttribute> attrs) { StartTag(name, attrs); return new Tag(this, name); }
    public void Element(string name, string text, ReadOnlySpan<HtmlAttribute> attrs) { StartTag(name, attrs); Text(text); End(name); }
    public void Void(string name, ReadOnlySpan<HtmlAttribute> attrs) => StartTag(name, attrs);
    public void End(string name) { _out.Write("</"); _out.Write(name); _out.Write('>'); }
    public void Text(string text) { if (!string.IsNullOrEmpty(text)) Escape(text, inAttribute: false); }

    /// <summary>Mixing: a node built the usual way, written in place.</summary>
    public void add(Node node) => node?.Render(_out);

    public Tag html(params ReadOnlySpan<HtmlAttribute> attrs) { _out.Write("<!DOCTYPE html>\n"); return Open("html", attrs); }
    public Tag head(params ReadOnlySpan<HtmlAttribute> attrs) => Open("head", attrs);
    public void meta(params ReadOnlySpan<HtmlAttribute> attrs) => Void("meta", attrs);
    public void title(string text) => Element("title", text, default);
    public void link(params ReadOnlySpan<HtmlAttribute> attrs) => Void("link", attrs);
    public void script(params ReadOnlySpan<HtmlAttribute> attrs) => Element("script", null, attrs);
    public Tag body(params ReadOnlySpan<HtmlAttribute> attrs) => Open("body", attrs);
    public Tag header(params ReadOnlySpan<HtmlAttribute> attrs) => Open("header", attrs);
    public Tag nav(params ReadOnlySpan<HtmlAttribute> attrs) => Open("nav", attrs);
    public Tag main(params ReadOnlySpan<HtmlAttribute> attrs) => Open("main", attrs);
    public Tag footer(params ReadOnlySpan<HtmlAttribute> attrs) => Open("footer", attrs);
    public Tag table(params ReadOnlySpan<HtmlAttribute> attrs) => Open("table", attrs);
    public Tag thead(params ReadOnlySpan<HtmlAttribute> attrs) => Open("thead", attrs);
    public Tag tbody(params ReadOnlySpan<HtmlAttribute> attrs) => Open("tbody", attrs);
    public Tag tr(params ReadOnlySpan<HtmlAttribute> attrs) => Open("tr", attrs);
    public Tag td(params ReadOnlySpan<HtmlAttribute> attrs) => Open("td", attrs);
    public void td(string text, params ReadOnlySpan<HtmlAttribute> attrs) => Element("td", text, attrs);
    public void th(string text, params ReadOnlySpan<HtmlAttribute> attrs) => Element("th", text, attrs);
    public void h1(string text, params ReadOnlySpan<HtmlAttribute> attrs) => Element("h1", text, attrs);
    public void p(string text, params ReadOnlySpan<HtmlAttribute> attrs) => Element("p", text, attrs);
    public void a(string text, params ReadOnlySpan<HtmlAttribute> attrs) => Element("a", text, attrs);
    public void time(string text, params ReadOnlySpan<HtmlAttribute> attrs) => Element("time", text, attrs);
    public void button(string text, params ReadOnlySpan<HtmlAttribute> attrs) => Element("button", text, attrs);

    private void StartTag(string name, ReadOnlySpan<HtmlAttribute> attrs)
    {
        _out.Write('<');
        _out.Write(name);
        bool classWritten = false;
        for (int i = 0; i < attrs.Length; i++)
        {
            var a = attrs[i];
            if (a == null || string.IsNullOrEmpty(a.Name))
                continue;
            if (a.Name == "class")
            {
                if (classWritten)
                    continue;
                classWritten = true;
                _out.Write(" class=\"");
                bool first = true;
                for (int j = i; j < attrs.Length; j++)
                {
                    if (attrs[j] == null || attrs[j].Name != "class")
                        continue;
                    if (!first)
                        _out.Write(' ');
                    Escape(attrs[j].Value, inAttribute: true);
                    first = false;
                }
                _out.Write('"');
                continue;
            }
            _out.Write(' ');
            _out.Write(a.Name);
            if (a.Value != null)
            {
                _out.Write("=\"");
                Escape(a.Value, inAttribute: true);
                _out.Write('"');
            }
        }
        _out.Write('>');
    }

    private void Escape(string value, bool inAttribute)
    {
        int start = 0;
        for (int i = 0; i < value.Length; i++)
        {
            string entity;
            switch (value[i])
            {
                case '&': entity = "&amp;"; break;
                case '<': entity = "&lt;"; break;
                case '>': entity = "&gt;"; break;
                case '"' when inAttribute: entity = "&quot;"; break;
                default: continue;
            }
            Segment(value, start, i - start);
            _out.Write(entity);
            start = i + 1;
        }
        if (start == 0)
            _out.Write(value);
        else
            Segment(value, start, value.Length - start);
    }

    private void Segment(string value, int start, int length)
    {
        if (length <= 0)
            return;
        if (_buffer == null || _buffer.Length < length)
            _buffer = new char[Math.Max(length, 256)];
        value.CopyTo(start, _buffer, 0, length);
        _out.Write(_buffer, 0, length);
    }
}

public static class Pages
{
    public static void OrdersPage(Writer h, IReadOnlyList<Order> orders, string status)
    {
        using (h.html(_lang("en")))
        {
            using (h.head())
            {
                h.meta(_charset("utf-8"));
                h.meta(_name("viewport"), _content("width=device-width, initial-scale=1"));
                h.title("Orders");
                h.link(_rel("stylesheet"), _href("/app.css"));
                h.add(htmx("2.0.4"));                       // mixing: today's helper, written in place
            }
            using (h.body())
            {
                using (h.header())
                using (h.nav(_class("filter")))
                {
                    h.add(FilterLink("/orders", "All", status == null));          // mixing: today's component
                    h.add(FilterLink("/orders?status=open", "Open", status == "open"));
                    h.add(FilterLink("/orders?status=paid", "Paid", status == "paid"));
                }
                using (h.main())
                {
                    h.h1("Orders");
                    using (h.table(_id("orders")))
                    {
                        h.add(thead(tr(th("#"), th("Customer"), th("Placed"), th("Total"), th(""))));
                        using (h.tbody())
                        {
                            foreach (var o in orders)
                                Row(h, o);                                       // the hot loop in the function style
                        }
                    }
                }
                using (h.footer())
                    h.p("© 2026");
            }
        }
    }

    // A component written the usual way, still an Element.
    private static Element FilterLink(string href, string text, bool current) =>
        a(_href(href), _class("current", current), _aria("current", current ? "page" : null), text);

    private static void Row(Writer h, Order o)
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

    // The trap: forgetting `h.` on a leaf calls today's static p(), which builds a node and throws it away.
    public static void Forgot(Writer h)
    {
        using (h.main())
        {
            p("this paragraph is lost");
        }
    }
}
