using static Codezerg.DirectHtml.Attrs;

namespace Codezerg.DirectHtml.Demo;

// Every page and every piece of a page is a function that takes h. Rename it, move it, pass it data, test it.
public static class Views
{
    public static void Layout(Html h, string title, Action content)
    {
        using (h.html(_lang("en")))
        {
            using (h.head())
            {
                h.meta(_charset("utf-8"));
                h.meta(_name("viewport"), _content("width=device-width, initial-scale=1"));
                h.title(title);
                h.script(_src("https://unpkg.com/htmx.org@2.0.11"));
                h.style(Css);
            }
            using (h.body())
            using (h.main())
                content();
        }
    }

    public static void Home(Html h, IReadOnlyList<Item> items, string? filter) =>
        Layout(h, "Shopping list", () =>
        {
            h.h1("Shopping list");
            AddForm(h);
            FilterBox(h, filter);
            Items(h, items);
        });

    private static void AddForm(Html h)
    {
        using (h.form(_hx_post("/items"), _hx_target("#items"), _hx_swap(HxSwap.outerHTML), _hx_on("::after-request", "this.reset()")))
        {
            h.input(_name("name"), _placeholder("Milk, bread…"), _required(), _autofocus());
            h.button("Add");
        }
    }

    private static void FilterBox(Html h, string? filter) =>
        h.input(_type("search"), _name("q"), _value(filter), _placeholder("Filter"),
            _hx_get("/"), _hx_trigger("input changed delay:200ms, search"), _hx_target("#items"), _hx_swap(HxSwap.outerHTML), _hx_push_url());

    // The buttons inside inherit hx-target and hx-swap, so each of them replaces this list.
    public static void Items(Html h, IReadOnlyList<Item> items)
    {
        using (h.ul(_id("items"), _hx_target("this"), _hx_swap(HxSwap.outerHTML)))
        {
            foreach (var item in items)
                Row(h, item);
            if (items.Count == 0)
                h.li(_class("empty"), "Nothing here.");
        }
    }

    private static void Row(Html h, Item item)
    {
        using (h.li(_class("done", item.Done)))
        {
            h.label($"{h.input(_type("checkbox"), _checked(item.Done), _hx_post($"/items/{item.Id}/toggle"))} {h.span(item.Name)}");
            h.button([_hx_delete($"/items/{item.Id}"), _aria("label", $"Remove {item.Name}")], "×");
        }
    }

    private const string Css = """
        body { font: 16px/1.5 system-ui, sans-serif; max-width: 32rem; margin: 3rem auto; padding: 0 1rem; }
        form, input[type=search] { display: flex; gap: .5rem; margin-bottom: 1rem; width: 100%; box-sizing: border-box; }
        form input { flex: 1; }
        input, button { font: inherit; padding: .4rem .6rem; }
        ul { list-style: none; padding: 0; }
        li { display: flex; justify-content: space-between; align-items: center; padding: .4rem 0; border-bottom: 1px solid #eee; }
        label { display: flex; align-items: center; gap: .5rem; }
        li.done span { text-decoration: line-through; color: #999; }
        li.empty { color: #999; }
        li button { border: none; background: none; cursor: pointer; color: #c00; }
        """;
}
