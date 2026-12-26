namespace Codezerg.DirectHtml.Tests;

public class TextTests
{
    [Fact]
    public void An_element_with_text_is_complete() =>
        Assert.Equal("<p>Hi</p>", Html.Render(h => h.p("Hi")));

    [Fact]
    public void Text_is_encoded() =>
        Assert.Equal("<p>&lt;script&gt;alert('x &amp; y')&lt;/script&gt;</p>", Html.Render(h => h.p("<script>alert('x & y')</script>")));

    [Fact]
    public void Special_characters_at_the_edges_and_in_a_row_are_encoded() =>
        Assert.Equal("<p>&amp;&amp;a&lt;b&gt;</p>", Html.Render(h => h.p("&&a<b>")));

    [Fact]
    public void Non_ascii_text_stays_readable() =>
        Assert.Equal("<p>Café — 5 € 🎉</p>", Html.Render(h => h.p("Café — 5 € 🎉")));

    [Fact]
    public void Null_and_empty_text_give_an_empty_element()
    {
        string? nothing = null;
        Assert.Equal("<p></p><p></p>", Html.Render(h => { h.p(nothing); h.p(""); }));
    }

    [Fact]
    public void Text_between_elements() =>
        Assert.Equal("<p>a &amp; <b>b</b>c</p>", Html.Render(h => { using (h.p()) { h.text("a & "); h.b("b"); h.text("abc".AsSpan(2)); } }));

    [Fact]
    public void Raw_html_is_not_encoded() =>
        Assert.Equal("<div><svg></svg><b></div>", Html.Render(h => { using (h.div()) { h.raw("<svg></svg>"); h.raw("x<b>".AsSpan(1)); h.raw((string?)null); } }));

    [Theory]
    [InlineData("cached 5 min", "<!-- cached 5 min -->")]
    [InlineData("a --> b", "<!-- a - -> b -->")]
    [InlineData("a ---> b", "<!-- a - - -> b -->")]
    [InlineData("a --!> b", "<!-- a - -!> b -->")]
    [InlineData("-->", "<!-- - -> -->")]
    [InlineData("a-", "<!-- a- -->")]
    [InlineData("</noscript><img src=x onerror=alert(1)>", "<!-- &lt;/noscript>&lt;img src=x onerror=alert(1)> -->")]   // in a <noscript>, browsers see no comment
    [InlineData("<-- <", "<!-- &lt;- - &lt; -->")]
    [InlineData(null, "<!--  -->")]
    public void A_comment_cannot_be_ended_early(string? text, string expected) =>
        Assert.Equal(expected, Html.Render(h => h.comment(text)));

    [Fact]
    public void A_textarea_and_a_pre_keep_a_line_break_at_the_start()
    {
        // Browsers drop the first one.
        Assert.Equal("<textarea>\n\na\nb</textarea>", Html.Render(h => h.textarea("\na\nb")));
        Assert.Equal("<textarea name=\"x\">\n\r\na</textarea>", Html.Render(h => h.textarea(_name("x"), $"{"\r\na"}")));
        Assert.Equal("<textarea>a\n</textarea>", Html.Render(h => h.textarea($"a{'\n'}")));
        Assert.Equal("<pre>\n\na</pre><pre>\n\nb</pre><pre>c</pre>", Html.Render(h => { h.pre("\na"); h.pre($"\n{h.text("b")}"); h.pre("c"); }));
    }
}

public class HoleTests
{
    private const string Name = "Bo & Co";

    [Fact]
    public void An_element_in_a_hole_is_written_where_it_stands() =>
        Assert.Equal("<p class=\"lead\">Read the <a href=\"/docs\">docs</a>.</p>",
            Html.Render(h => h.p(_class("lead"), $"Read the {h.a(_href("/docs"), "docs")}.")));

    [Fact]
    public void Text_and_values_in_holes_are_encoded()
    {
        var name = Name;
        Assert.Equal("<p>1 &lt; 2: Bo &amp; Co, a&amp;b</p>", Html.Render(h => h.p($"1 < 2: {name}, {"xa&b".AsSpan(1)}")));
    }

    [Fact]
    public void Holes_nest() =>
        Assert.Equal("<p id=\"p\">a <strong class=\"s\">b <a href=\"/x\">c Bo &amp; Co</a> d</strong> e</p>",
            Html.Render(h => { var name = Name; h.p(_id("p"), $"a {h.strong(_class("s"), $"b {h.a(_href("/x"), $"c {name}")} d")} e"); }));

    [Fact]
    public void Default_writes_nothing_so_a_condition_fits_in_a_hole()
    {
        foreach (var isNew in new[] { true, false })
            Assert.Equal(isNew ? "<li>Tea <b>new</b></li>" : "<li>Tea </li>", Html.Render(h => h.li($"Tea {(isNew ? h.b("new") : default)}")));
    }

    [Fact]
    public void A_component_can_sit_in_a_hole()
    {
        static Html.Written UserLink(Html h, string name) => h.a(_href("/users/1"), name);
        Assert.Equal("<p>By <a href=\"/users/1\">Ann</a></p>", Html.Render(h => h.p($"By {UserLink(h, "Ann")}")));
    }

    [Fact]
    public void Void_elements_raw_and_text_work_in_holes() =>
        Assert.Equal("<label>Name <input name=\"n\"> <i>!</i>&amp;</label>", Html.Render(h => h.label($"Name {h.input(_name("n"))} {h.raw("<i>!</i>")}{h.text("&")}")));

    [Fact]
    public void Text_takes_holes_too() =>
        Assert.Equal("<p>a <b>1</b></p>", Html.Render(h => { using (h.p()) h.text($"a {h.b($"{1}")}"); }));

    [Fact]
    public void Values_are_written_as_in_any_other_interpolated_string()
    {
        var day = new DateTime(2026, 12, 31);
        decimal total = 1234.5m;
        int? none = null, some = 5;
        object boxed = 7;
        Guid id = Guid.Empty;
        var expected = $"{day:yyyy-MM-dd}|{total:0.00}|{none}|{some}|{boxed}|{true}|{DayOfWeek.Monday}|{'x'}|{id:N}|{5,4}|{"ab",-4}|{total,9:0.0}|{total}|{day}";

        Assert.Equal($"<p>{expected}</p>", Html.Render(h => h.p(
            $"{day:yyyy-MM-dd}|{total:0.00}|{none}|{some}|{boxed}|{true}|{DayOfWeek.Monday}|{'x'}|{id:N}|{5,4}|{"ab",-4}|{total,9:0.0}|{total}|{day}")));
    }

    [Fact]
    public void Formatted_values_are_encoded_too()
    {
        var day = new DateTime(2026, 12, 31);
        Assert.Equal("<p>31 &lt;&amp;&gt; 12&lt;</p>", Html.Render(h => h.p($"{day:dd '<&>' MM}{'<'}")));
    }

    [Fact]
    public void Numbers_follow_the_current_culture_like_any_other_interpolated_string()
    {
        var before = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("de-DE");
            Assert.Equal("<p>1234,50</p>", Html.Render(h => h.p($"{1234.5m:0.00}")));
            Assert.Equal("<input value=\"0.5\" step=\"0.25\">", Html.Render(h => h.input(_value(0.5m), _step(0.25))));   // attributes don't
        }
        finally { Thread.CurrentThread.CurrentCulture = before; }
    }

    [Fact]
    public void Content_and_start_tags_longer_than_the_buffer()
    {
        string longText = new('x', 50_000), longClass = new('c', 50_000);
        Assert.Equal($"<p class=\"{longClass}\">{longText}<b>{longText}</b></p>", Html.Render(h => h.p(_class(longClass), $"{longText}{h.b($"{longText}")}")));
    }

    [Fact]
    public async Task Await_works_in_a_hole_in_an_attribute_and_in_a_block()
    {
        var html = await Html.RenderAsync(async h =>
        {
            using (h.div(_id(await Later("d"))))
            {
                await Task.Yield();
                h.p(_class(await Later("x y")), $"a {await Later("b")} {h.b($"{await Later("c")}")}");
                h.p([_id("i"), _class(await Later("z"))], "d");
            }
        });
        Assert.Equal("<div id=\"d\"><p class=\"x y\">a b <b>c</b></p><p id=\"i\" class=\"z\">d</p></div>", html);
    }

    private static async Task<string> Later(string value) { await Task.Delay(1); return value; }

    // Components that go in a hole return Written, also when their own text is $"...".
    private static Html.Written Price(Html h, decimal price) => h.span(_class("price"), $"${price:0.00}");

    private static Html.Written Boxed(Html h, string text, params ReadOnlySpan<Attr> attrs) => h.div([_class("box"), .. attrs], $"[{text}]");

    private static Html.Written Offer(Html h, decimal price) => h.p($"Only {Price(h, price)} {h.em($"now{h.b("!")}")}");

    private static Html.Written Custom(Html h, int n)
    {
        var written = h.tag("x-y", _id($"n{n}"), $"{n}");
        return written;
    }

    private static Html.Written Maybe(Html h, string? text) => text == null ? default : h.text($"({text})");

    private static Html.Written Notes(Html h, int n) => h.textarea(_name("notes"), $"{n}");

    [Fact]
    public void Components_with_values_in_their_text_can_return_Written() =>
        Assert.Equal("<p>Only <span class=\"price\">$3.00</span> <em>now<b>!</b></em></p><div class=\"box\" id=\"i\">[a]</div><x-y id=\"n4\">4</x-y><p>(s)</p><textarea name=\"notes\">5</textarea>", Html.Render(h =>
        {
            Offer(h, 3m);
            Boxed(h, "a", _id("i"));
            Custom(h, 4);
            h.p($"{Maybe(h, null)}{Maybe(h, "s")}");
            Notes(h, 5);
        }));
}

public class BlockTests
{
    [Fact]
    public void A_block_writes_its_end_tag_at_the_end() =>
        Assert.Equal("<ul class=\"list\"><li><a href=\"/\">Home</a></li><li>2</li></ul>", Html.Render(h =>
        {
            using (h.ul(_class("list")))
            {
                using (h.li())
                    h.a(_href("/"), "Home");
                h.li("2");
            }
        }));

    [Fact]
    public void A_using_declaration_closes_at_the_end_of_the_method()
    {
        static void Card(Html h)
        {
            using var card = h.article(_class("card"));
            h.h2("Title");
        }
        Assert.Equal("<article class=\"card\"><h2>Title</h2></article><p>x</p>", Html.Render(h => { Card(h); h.p("x"); }));
    }

    [Fact]
    public void A_component_can_return_its_open_element()
    {
        static Html.Tag Card(Html h, string heading)
        {
            var card = h.section(_class("card"));
            h.h2(heading);
            return card;
        }
        Assert.Equal("<section class=\"card\"><h2>Orders</h2><p>None.</p></section>", Html.Render(h => { using (Card(h, "Orders")) h.p("None."); }));
    }

    [Fact]
    public void Default_is_an_optional_wrapper()
    {
        foreach (var url in new[] { "/x", null })
            Assert.Equal(url == null ? "<b>x</b>" : "<a href=\"/x\"><b>x</b></a>", Html.Render(h => { using (url != null ? h.a(_href(url)) : default) h.b("x"); }));
    }

    [Fact]
    public void Html_writes_the_doctype() =>
        Assert.Equal("<!DOCTYPE html>\n<html lang=\"en\"><head><title>T</title></head><body>x</body></html>", Html.Render(h =>
        {
            using (h.html(_lang("en")))
            {
                using (h.head()) h.title("T");
                h.body("x");
            }
        }));

    [Fact]
    public void Deep_nesting_is_fine()
    {
        static void Nest(Html h, int depth) { for (int i = 0; i < depth; i++) h.raw(""); if (depth == 0) return; using (h.div()) Nest(h, depth - 1); }
        Assert.Equal(1000 * "<div></div>".Length, Html.Render(h => Nest(h, 1000)).Length);
    }

    [Fact]
    public void Elements_close_when_an_exception_passes_through() =>
        Assert.Equal("<div><section></section><p>Failed.</p></div>", Html.Render(h =>
        {
            using (h.div())
            {
                try { using (h.section()) throw new FormatException(); }
                catch (FormatException) { h.p("Failed."); }
            }
        }));
}

public class AttributeTests
{
    [Fact]
    public void Attributes_keep_the_order_given() =>
        Assert.Equal("<a id=\"x\" href=\"/\">Home</a>", Html.Render(h => h.a([_id("x"), _href("/")], "Home")));

    [Fact]
    public void Values_are_encoded() =>
        Assert.Equal("<p title=\"&quot;a&quot; &amp; &lt;b&gt; 'c'\">x</p>", Html.Render(h => h.p(_title("\"a\" & <b> 'c'"), "x")));

    [Fact]
    public void Classes_add_up()
    {
        Assert.Equal("<p class=\"a b d\" id=\"i\">x</p>", Html.Render(h => h.p([_class("a"), _id("i"), _class("b", true), _class("c", false), _class(null), _class(""), _class("d")], "x")));
        Assert.Equal("<p class=\"b\">x</p>", Html.Render(h => h.p([_class(""), _class("b")], "x")));
        Assert.Equal("<p>x</p>", Html.Render(h => h.p(_class("c", false), "x")));
    }

    [Fact]
    public void A_data_attribute_named_class_is_not_a_class() =>
        Assert.Equal("<p data-class=\"a\" class=\"b\">x</p>", Html.Render(h => h.p([_data("class", "a"), _class("b")], "x")));

    [Fact]
    public void Null_and_false_leave_an_attribute_out_and_empty_stays()
    {
        string? nothing = null;
        Assert.Equal("<input value=\"\">", Html.Render(h => h.input(_name(nothing), _value(""), _disabled(false), _data("x", nothing), _aria("label", nothing), _hx_on("click", nothing), default)));
    }

    [Fact]
    public void Flags_are_bare() =>
        Assert.Equal("<input required disabled>", Html.Render(h => h.input(_required(), _disabled(true))));

    [Fact]
    public void Some_attributes_are_a_flag_or_a_value() =>
        Assert.Equal("<div hidden popover contenteditable=\"true\"></div><div hidden=\"until-found\" popover=\"manual\" contenteditable=\"plaintext-only\"></div><a download=\"a.pdf\">x</a>",
            Html.Render(h => { h.div([_hidden(), _popover(), _contenteditable()], ""); h.div([_hidden("until-found"), _popover("manual"), _contenteditable("plaintext-only")], ""); h.a(_download("a.pdf"), "x"); }));

    [Fact]
    public void Numbers_need_no_ToString() =>
        Assert.Equal("<td colspan=\"2\" data-id=\"9000000000\" aria-valuenow=\"-4\">x</td><input min=\"0.5\" max=\"1.50\" value=\"3\">",
            Html.Render(h => { h.td([_colspan(2), _data("id", 9_000_000_000), _aria("valuenow", -4)], "x"); h.input(_min(0.5), _max(1.50m), _value(3)); }));

    [Fact]
    public void Aria_takes_true_and_false() =>
        Assert.Equal("<button aria-expanded=\"false\" aria-label=\"Menu\">x</button>", Html.Render(h => h.button([_aria("expanded", false), _aria("label", "Menu")], "x")));

    [Fact]
    public void Dashes_are_underscores() =>
        Assert.Equal("<meta http-equiv=\"refresh\" content=\"5\"><form accept-charset=\"utf-8\"></form>", Html.Render(h => { h.meta(_http_equiv("refresh"), _content("5")); h.form(_accept_charset("utf-8"), ""); }));

    [Fact]
    public void Any_element_and_any_attribute() =>
        Assert.Equal("<sl-button variant=\"primary\" size=\"3\" pill>Save</sl-button><h3>T <b>1</b></h3><x-y><b>z</b></x-y>", Html.Render(h =>
        {
            h.tag("sl-button", [_attr("variant", "primary"), _attr("size", 3), _attr("pill"), _attr("off", false)], "Save");
            h.tag($"h{3}", $"T {h.b("1")}");
            using (h.tag("x-y")) h.b("z");
        }));

    [Fact]
    public void A_set_of_attributes_is_an_array()
    {
        Attr[] primary = [_class("btn"), _type("button")];
        Assert.Equal("<button class=\"btn\" type=\"button\">Save</button>", Html.Render(h => h.button(primary, "Save")));
        Assert.Equal("<button class=\"btn wide\" type=\"button\">Save</button>", Html.Render(h => h.button([.. primary, _class("wide")], "Save")));
    }

    [Fact]
    public void A_component_can_pass_on_its_callers_attributes()
    {
        static void Card(Html h, params ReadOnlySpan<Attr> attrs) => h.article([_class("card"), .. attrs], "x");
        Assert.Equal("<article class=\"card\">x</article><article class=\"card wide\" id=\"c\">x</article>", Html.Render(h => { Card(h); Card(h, _class("wide"), _id("c")); }));
    }

    [Theory]
    [InlineData("a b")]
    [InlineData("a\"")]
    [InlineData("a>")]
    [InlineData("a=b")]
    [InlineData("")]
    public void A_name_that_would_break_out_of_the_tag_is_refused(string name)
    {
        Assert.Throws<ArgumentException>(() => _attr(name, "x"));
        Assert.Throws<ArgumentException>(() => _data(name, "x"));
        Assert.Throws<ArgumentException>(() => _aria(name, "x"));
        Assert.Throws<ArgumentException>(() => _hx_on(name, "x"));
        Assert.Throws<ArgumentException>(() => Html.Render(h => h.tag(name, "x")));
    }

    [Fact]
    public void An_attribute_shows_itself_in_the_debugger()
    {
        Assert.Equal("data-id=\"5\"", _data("id", 5).ToString());
        Assert.Equal("required", _required().ToString());
        Assert.Equal("", _href(null).ToString());
    }

    [Fact]
    public void Numbers_and_characters_are_written_as_they_look()
    {
        var before = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("de-DE");
            Assert.Equal("<p value=\"B\" data-grade=\"A\" x=\"C\"></p>", Html.Render(h => h.p([_value('B'), _data("grade", 'A'), _attr("x", 'C')], "")));
            Assert.Equal("<p value=\"19.99\" data-price=\"9.95\" aria-valuenow=\"0.5\" x=\"2.5\"></p>", Html.Render(h => h.p([_value(19.99f), _data("price", 9.95m), _aria("valuenow", 0.5), _attr("x", 2.5f)], "")));
        }
        finally { Thread.CurrentThread.CurrentCulture = before; }
    }

    [Fact]
    public void Null_leaves_out_numbers_too()
    {
        int? none = null, some = 5;
        decimal? noPrice = null;
        bool? unknown = null;
        Assert.Equal("<p></p>", Html.Render(h => h.p([_value(none), _value(noPrice), _maxlength(none), _data("x", none), _attr("x", noPrice), _aria("x", unknown), _aria("y", none)], "")));
        Assert.Equal("<p></p>", Html.Render(h => h.p([_value(null), _maxlength(null), _data("x", null), _attr("x", null), _aria("x", null), _tabindex(null)], "")));
        Assert.Equal("<p value=\"5\" maxlength=\"5\" data-x=\"5\"></p>", Html.Render(h => h.p([_value(some), _maxlength(some), _data("x", some)], "")));
    }

    // Text is for people and follows their language. Attributes are for browsers and don't.
    [Theory]
    [InlineData("de-DE", "12,5")]      // a comma
    [InlineData("th-TH", "12.5")]      // the year 2569
    [InlineData("sv-SE", "12,5")]      // a minus sign that isn't "-"
    [InlineData("fi-FI", "12,5")]      // 14.30 for a time
    public void Values_in_attributes_are_the_same_in_every_language(string culture, string inText)
    {
        var before = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(culture);
            var time = new DateTime(2026, 12, 31, 14, 30, 0);
            Assert.Equal($"<p style=\"width: 12.5%; top: -5px\" class=\"w-0.5\" data-at=\"2026-12-31\" x=\"14:30\" aria-valuetext=\"1.5\" onclick=\"go(2.5)\" hx-get=\"/a?b=0.1\">{inText}</p>",
                Html.Render(h => h.p([_style($"width: {12.5}%; top: {-5}px"), _class($"w-{0.5m}", true), _data("at", $"{time:yyyy-MM-dd}"), _attr("x", $"{time:HH:mm}"),
                    _aria("valuetext", $"{1.5f}"), _onclick($"go({2.5})"), _hx_get($"/a?b={0.1}")], $"{12.5}")));
            Assert.Equal("<p value=\"0.5\"></p><p value=\"0.5\"></p>", Html.Render(h => { h.p(_value(0.5m), ""); h.p(_value($"{0.5m}"), ""); }));

            // As the README says: a condition goes around the attribute, not inside it.
            bool wide = true;
            Assert.Equal("style=\"width: 12.5%\"", (wide ? _style($"width: {12.5}%") : default).ToString());

            // The way out, for text that people read.
            Assert.Equal($"title=\"{inText}\"", _title($"{12.5.ToString()}").ToString());
        }
        finally { Thread.CurrentThread.CurrentCulture = before; }
    }

    [Fact]
    public async Task Values_in_attributes_can_be_anything_that_text_can()
    {
        const string constant = "c";
        string? none = null;
        static async Task<int> NextId() { await Task.Yield(); return 7; }
        Assert.Equal("href=\"/orders/7/7\"", _href($"/orders/{await NextId()}/{await NextId()}").ToString());
        Assert.Equal("id=\"a-c\"", _id($"a-{constant}").ToString());
        Assert.Equal("id=\"a--b\"", _id($"a-{none}-{"xbx".AsSpan(1, 1)}").ToString());
        Assert.Equal("id=\"[   5][5  ][a  ]\"", _id($"[{5,4}][{5,-3}][{"a",-3}]").ToString());
        Assert.Equal("id=\"none 0xFF True\"", _id($"{HxSwap.none} 0x{255:X} {true}").ToString());
        Assert.Equal("id=\"" + new string('x', 5000) + "1\"", _id($"{new string('x', 5000)}{1}").ToString());
        Assert.Equal("", _class($"a-{1}", false).ToString());
        Assert.Equal("<p id=\"&quot;&lt;\"></p>", Html.Render(h => h.p(_id($"{"\"<"}"), "")));
    }

    // They share a buffer for each thread, so one value must never see another's text.
    [Fact]
    public async Task Values_in_attributes_dont_mix()
    {
        static string Inner(int n) => _id($"<{n}>").ToString();
        Assert.Equal("id=\"a id=\"<1>\" b id=\"<2>\" c\"", _id($"a {Inner(1)} b {Inner(2)} c").ToString());

        Assert.Throws<FormatException>(() => _id($"lost {int.Parse("x")}"));
        Assert.Equal("id=\"a1\"", _id($"a{1}").ToString());

        static async Task<int> Later(int n) { await Task.Delay(n % 3); return n; }
        async Task<string> Value(int n) => _id($"{n}-{await Later(n)}-{Inner(n)}-{await Later(n)}").ToString();
        var all = await Task.WhenAll(Enumerable.Range(0, 2000).Select(n => Task.Run(() => Value(n))));
        Assert.All(all.Index(), v => Assert.Equal($"id=\"{v.Index}-{v.Index}-id=\"<{v.Index}>\"-{v.Index}\"", v.Item));
    }
}

public class CodeTests
{
    [Fact]
    public void Scripts_and_styles_are_not_encoded() =>
        Assert.Equal("<script>if (a < b && c) {}</script><style>a > b { color: red }</style>", Html.Render(h => { h.script("if (a < b && c) {}"); h.style("a > b { color: red }"); }));

    [Fact]
    public void Code_cannot_end_its_element() =>
        Assert.Equal("<script>s = \"<\\/script><\\/SCRIPT></b>\";</script><style>a::after { content: \"<\\/style>\" }</style>",
            Html.Render(h => { h.script("s = \"</script></SCRIPT></b>\";"); h.style("a::after { content: \"</style>\" }"); }));

    [Fact]
    public void A_comment_start_in_a_script_cannot_swallow_the_page()
    {
        // "<!--" and "<script" in a script make browsers ignore the next </script>.
        var html = Html.Render(h => h.script(_type("application/json"), "{\"a\":\"<!--<script>\"}"));
        Assert.Equal("<script type=\"application/json\">{\"a\":\"<\\u0021--<script>\"}</script>", html);
        Assert.Equal("<!--<script>", System.Text.Json.JsonDocument.Parse("{\"a\":\"<\\u0021--<script>\"}").RootElement.GetProperty("a").GetString());
    }

    [Fact]
    public void A_script_from_a_file() =>
        Assert.Equal("<script src=\"/app.js\" defer></script>", Html.Render(h => h.script(_src("/app.js"), _defer())));
}

public class HtmxTests
{
    [Fact]
    public void Attributes_as_in_the_htmx_docs() =>
        Assert.Equal("<button hx-post=\"/cart\" hx-target=\"closest li\" hx-swap=\"outerHTML swap:200ms\" hx-push-url=\"true\" hx-boost=\"false\">Add</button>",
            Html.Render(h => h.button([_hx_post("/cart"), _hx_target("closest li"), _hx_swap("outerHTML swap:200ms"), _hx_push_url(), _hx_boost(false)], "Add")));

    [Fact]
    public void Swap_keeps_the_case_htmx_needs() =>
        Assert.Equal("<p hx-swap=\"outerHTML\">x</p>", Html.Render(h => h.p(_hx_swap(HxSwap.outerHTML), "x")));

    [Theory]
    [InlineData("click", "hx-on:click")]
    [InlineData("::after-request", "hx-on::after-request")]
    [InlineData("::after:request", "hx-on::after:request")]
    [InlineData("htmx:after:swap", "hx-on:htmx:after:swap")]
    public void Hx_on_takes_event_names_as_the_htmx_docs_write_them(string name, string attribute) =>
        Assert.Equal($"<p {attribute}=\"go()\">x</p>", Html.Render(h => h.p(_hx_on(name, "go()"), "x")));

    [Fact]
    public void Htmx_4_inheritance_and_status() =>
        Assert.Equal("<ul hx-target:inherited=\"this\" hx-include:inherited:append=\"#q\" hx-status:5xx=\"swap:none\"></ul>",
            Html.Render(h => h.ul([_hx_target("this").inherited(), _hx_include("#q").inherited().append(), _hx_status("5xx", "swap:none"), _hx_target(null).inherited()], "")));

    [Fact]
    public void Hx_disable_is_a_flag_in_htmx_2_and_a_selector_in_htmx_4() =>
        Assert.Equal("<p hx-disable>x</p><form hx-disable=\"find button\"></form>", Html.Render(h => { h.p(_hx_disable(), "x"); h.form(_hx_disable("find button"), ""); }));
}
