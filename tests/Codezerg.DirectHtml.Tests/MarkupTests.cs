using System.Globalization;

namespace Codezerg.DirectHtml.Tests;

// h.markup($"..."): HTML as it is, with values in the holes.
public class MarkupTests
{
    private record Order(int Id, string Customer, decimal Total, bool IsPaid);

    private static readonly Order[] Orders = [new(1, "Bo & <Co>", 1.25m, true), new(2, "Ann", 2.5m, false)];

    private static Html.Written Row(Html h, Order o) => h.markup($"""
        <tr id="order-{o.Id}" {_class("paid", o.IsPaid)}>
          <td>{o.Customer}</td>
          <td>{o.Total:0.00} {(o.IsPaid ? h.b("paid") : default)}</td>
        </tr>

        """);

    [Fact]
    public void Html_is_kept_and_values_are_encoded() =>
        Assert.Equal("""
            <tr id="order-1" class="paid">
              <td>Bo &amp; &lt;Co&gt;</td>
              <td>1.25 <b>paid</b></td>
            </tr>
            <tr id="order-2">
              <td>Ann</td>
              <td>2.50 </td>
            </tr>

            """.ReplaceLineEndings("\n"), Html.Render(h => { foreach (var o in Orders) Row(h, o); }).ReplaceLineEndings("\n"));

    [Fact]
    public void A_value_cannot_leave_its_quotes()
    {
        var text = "\"'<>& onclick=alert(1)";
        Assert.Equal("<p title=\"&quot;&#39;&lt;&gt;&amp; onclick=alert(1)\" lang='&quot;&#39;&lt;&gt;&amp; onclick=alert(1)'>&quot;&#39;&lt;&gt;&amp; onclick=alert(1)</p>",
            Html.Render(h => h.markup($"<p title=\"{text}\" lang='{text}'>{text}</p>")));
        Assert.Equal("<p>&#39;   |x|&lt;1&gt;|&quot;</p>", Html.Render(h => h.markup($"<p>{"'",-4}|{"zx".AsSpan(1)}|{1:<0>}|{'"'}</p>")));
    }

    [Fact]
    public void Functions_and_html_mix_both_ways()
    {
        Assert.Equal("<ul id=\"l\"><li>a</li><li><a href=\"/b\">b</a></li></ul>", Html.Render(h =>
        {
            using (h.ul(_id("l")))
            {
                h.markup($"<li>{"a"}</li>");
                h.li($"{h.markup($"<a href=\"/b\">{h.text("b")}</a>")}");
            }
        }));
    }

    [Fact]
    public void Each_and_a_layout_make_a_whole_page()
    {
        static void Layout(Html h, string title, Action content) => h.markup($"""
            <!DOCTYPE html>
            <html><head><title>{title}</title></head><body>{content}</body></html>
            """);

        var page = Html.Render(h => Layout(h, "Q&A", () => h.markup($"<ul>{h.each(Orders, o => h.li(o.Customer))}</ul>{() => h.p("end")}")));
        Assert.Equal("<!DOCTYPE html>\n<html><head><title>Q&amp;A</title></head><body><ul><li>Bo &amp; &lt;Co&gt;</li><li>Ann</li></ul><p>end</p></body></html>", page.ReplaceLineEndings("\n"));
        Assert.Equal("123123123", Html.Render(h => { h.each(new List<int> { 1, 2, 3 }, n => h.text($"{n}")); h.each([1, 2, 3], n => h.text($"{n}")); h.each(Enumerable.Range(1, 3), n => h.text($"{n}")); }));
    }

    [Fact]
    public void Attributes_go_in_a_tag()
    {
        Attr[] set = [_id("x"), _class("a"), _class("b")];
        static void Card(Html h, params ReadOnlySpan<Attr> attrs) => h.markup($"<div {attrs}></div>");
        Assert.Equal("<p id=\"x\" class=\"a b\">1</p><p lang=\"en\">2</p><p>3</p><p hidden title=\"&quot;\">4</p><div class=\"c\" id=\"d\"></div><div></div>", Html.Render(h =>
        {
            h.markup($"<p {set}>1</p><p {_hidden(false)} lang=\"en\" {_title(null)}>2</p><p {default(Attr)}>3</p><p {_hidden()} {_title("\"")}>4</p>");
            Card(h, _class("c"), _id("d"));
            Card(h);
        }));
    }

    // Text is for people and follows their language. Attributes are for browsers and don't.
    [Theory]
    [InlineData("de-DE", "1,5")]
    [InlineData("en-US", "1.5")]
    public void Numbers_know_where_they_are(string culture, string inText)
    {
        var before = Thread.CurrentThread.CurrentCulture;
        try
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(culture);
            const double n = 1.5;
            void Page(Html h)
            {
                h.markup($"{n}<p>{n}</p>{n}<p style=\"width: {n}%; top: {n}px\" {_title("a > b")} data-x='{n}'>{n} <b>x</b> {n}</p>");
                h.markup($"<p onclick=\"if (a > 1) go({n})\" title='1 > {n}'>{n}</p>1 < {n} \"{n}\" {h.br()} {n} <!-- a --> {n}");
                h.markup($"<svg><path d=\"M {n} {n} L {n} {n}\"/></svg>{n,5}");
            }
            var expected = $"{inText}<p>{inText}</p>{inText}<p style=\"width: 1.5%; top: 1.5px\" title=\"a &gt; b\" data-x='1.5'>{inText} <b>x</b> {inText}</p>" +
                $"<p onclick=\"if (a > 1) go(1.5)\" title='1 > 1.5'>{inText}</p>1 < {inText} \"{inText}\" <br> {inText} <!-- a --> {inText}" +
                $"<svg><path d=\"M 1.5 1.5 L 1.5 1.5\"/></svg>  {inText}";
            Assert.Equal(expected, Html.Render(Page));

            // Also when the tag has already left the buffer.
            var stream = new MemoryStream();
            using var h = new Html(stream, bufferSize: 16);
            Page(h);
            h.Flush();
            Assert.Equal(expected, System.Text.Encoding.UTF8.GetString(stream.ToArray()));
        }
        finally { Thread.CurrentThread.CurrentCulture = before; }
    }

    [Fact]
    public async Task A_hole_can_await()
    {
        static async Task<string> Later(string value) { await Task.Delay(1); return value; }
        Assert.Equal("<p id=\"a\">b</p>", await Html.RenderAsync(async h => h.markup($"<p id=\"{await Later("a")}\">{await Later("b")}</p>")));
    }
}

// The analyzer reads the HTML as a browser would.
public class MarkupMistakeTests
{
    private static async Task<(string At, string Message)[]> Mistakes(string markup)
    {
        var code = "var (name, n, on, x) = (\"\", 1, true, (object)1); Attr[] set = []; System.Action part = () => { }; h.markup($" + markup + ");";
        var errors = await MistakeTests.Errors(code);
        Assert.All(errors, e => Assert.True(e.Id == "DH0003", e.ToString()));
        return [.. errors.Select(e => (e.Location.SourceTree!.GetText().ToString(e.Location.SourceSpan), e.GetMessage()))];
    }

    [Theory]
    [InlineData("\"<p>{name}</p>\"")]
    [InlineData("\"plain & simple, 1 < 2 > 1 {name}\"")]
    [InlineData("\"<!DOCTYPE html><html><head><title>{name}</title></head><body><!-- <b> {name} --></body></html>\"")]
    [InlineData("\"<br><img src='{name}' alt=''/><input {_disabled(on)} value=\\\"{n}\\\" required>\"")]
    [InlineData("\"<P>a</p><sl-button variant=primary @click='go()' :class='x'>b</sl-button>\"")]
    [InlineData("\"<svg viewBox='0 0 {n} 2'><linearGradient><stop offset='1'/></linearGradient><path d='M {n}'/></svg>\"")]
    [InlineData("\"<button {set} {_class(name)} onclick='go({n})' hx-on:click='go({on})'>x</button>\"")]
    [InlineData("\"<div {(on ? _id(name) : default)}>{part}{() => h.p(name)}{(on ? h.b(name) : default)}</div>\"")]
    [InlineData("\"<script>if (a < b) c = '<p>';</script><style>a > b {{ color: red }}</style><textarea><b>{name}</textarea>\"")]
    [InlineData("\"<center><font color='red'>old</font></center>\"")]
    [InlineData("\"\"\"<p title=\"{name}\">{h.b($\"{name}\")}</p>\"\"\"")]
    [InlineData("\"\"\"\n    <ul>\n      {h.each(new[] { 1, 2 }, i => h.markup($\"<li>{i}</li>\"))}\n    </ul>\n    \"\"\"")]
    [InlineData("\"<p class='a\" + $\"{name}'>b</p>\"")]
    public async Task Compiles(string markup) => Assert.Empty(await Mistakes(markup));

    [Theory]
    // Elements
    [InlineData("\"<div><p>{name}</p>\"", "<div", "<div> isn't closed. What a markup opens, it closes: write </div>.")]
    [InlineData("\"<tr><td>{name}</tr>\"", "<td", "<td> isn't closed before </tr>.")]
    [InlineData("\"{name}</p>\"", "</p>", "</p> closes nothing")]
    [InlineData("\"<buton>{name}</buton>\"", "<buton", "<buton> isn't an HTML element.")]
    [InlineData("\"<div/>{name}\"", "<div", "In HTML, <div/> doesn't close the element")]
    [InlineData("\"a<br></br>{name}\"", "</br>", "<br> never has content")]
    [InlineData("\"<script>{name}\"", "<script", "<script> isn't closed")]
    [InlineData("\"<p>{name}<!-- x</p>\"", "<", "This comment isn't closed.")]
    // Tags
    [InlineData("\"<p title='{name}>x</p>\"", "t", "The value of title has no quote at its end.")]
    [InlineData("\"<p title=\\\"a\\\"b\\\">{name}</p>\"", "b", "This doesn't belong in the tag of <p>.")]
    [InlineData("\"<p id='a' <b>{name}</b></p>\"", "<", "<p> has no > at the end of its tag.")]
    [InlineData("\"<p>{name}</p\"", "<", "</p> has no > at its end.")]
    [InlineData("\"<p id='a' ID='b'>{name}</p>\"", "ID", "This tag already has ID, and browsers use only the first.")]
    [InlineData("\"<p class='a' {_class(name)}>x</p>\"", "{_class(name)}", "Put both in one: class=\"card {(isOpen ? \"open\" : null)}\".")]
    // Values in the wrong place
    [InlineData("\"<{name}>x</{name}>\"", "<", "The name of an element can't be a value.")]
    [InlineData("\"<h{n}>x</h1>\"", "<", "The name of an element can't be a value.")]
    [InlineData("\"<p {name}>x</p>\"", "{name}", "A value by itself in a tag could add attributes of its own.")]
    [InlineData("\"<p data-{name}='1'>x</p>\"", "{name}", "The name of an attribute can't be a value here.")]
    [InlineData("\"<a href={name}>x</a>\"", "{name}", "Put quotes around the value: href=\"{...}\".")]
    [InlineData("\"<a href=/x/{n}>x</a>\"", "{n}", "Put quotes around the value")]
    [InlineData("\"<a href='{h.b(name)}'>x</a>\"", "{h.b(name)}", "The value of href can only be text. An element can't go in it.")]
    [InlineData("\"<a href='{_id(name)}'>x</a>\"", "{_id(name)}", "An attribute can't go in it.")]
    [InlineData("\"<a href='{part}'>x</a>\"", "{part}", "The value of href can only be text.")]
    [InlineData("\"<p>{_id(name)}</p>\"", "{_id(name)}", "An attribute goes in a tag, not in the text")]
    [InlineData("\"<title>{h.b(name)}</title>\"", "{h.b(name)}", "Only text can go in <title>.")]
    // Values that encoding doesn't make safe
    [InlineData("\"<script>go('{name}')</script>\"", "{name}", "A value in <script> isn't safe")]
    [InlineData("\"<style>p {{ color: {name} }}</style>\"", "{name}", "A value in <style> isn't safe")]
    [InlineData("\"<p onclick=\\\"go('{name}')\\\">x</p>\"", "{name}", "Text in JavaScript isn't safe")]
    [InlineData("\"<p hx-on:click='{x}'>x</p>\"", "{x}", "Text in JavaScript isn't safe")]
    [InlineData("\"<p @click=\\\"go('{name}')\\\">x</p>\"", "{name}", "Text in JavaScript isn't safe")]
    // Every kind of string shows the right place
    [InlineData("\"\"\"<p>\"quoted\" <i>{name}</p>\"\"\"", "<i", "<i> isn't closed before </p>.")]
    [InlineData("\"\"\"\n    <p>\n      <i>{name}\n    </p>\n    \"\"\"", "<i", "<i> isn't closed before </p>.")]
    [InlineData("@\"<p title=\"\"x\"\">\n<i>{name}</p>\"", "<i", "<i> isn't closed before </p>.")]
    [InlineData("\"<p title=\\\"x\\\">{{ <i>{name}</p>\"", "<i", "<i> isn't closed before </p>.")]
    public async Task Is_a_mistake(string markup, string at, string message)
    {
        var mistake = Assert.Single(await Mistakes(markup));
        Assert.Equal(at, mistake.At);
        Assert.Contains(message, mistake.Message);
    }

    // What the analyzer reads and what is written must be the same thing, so nothing else can pass for a markup.
    [Fact]
    public async Task A_string_that_was_made_before_is_no_markup() =>
        Assert.Equal("CS0619", await MistakeTests.FirstError("var x = \"\"; var html = $\"<b>{x}</b>\"; h.markup(html);"));
}
