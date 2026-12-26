using System.Collections.Immutable;
using Codezerg.DirectHtml.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Codezerg.DirectHtml.Tests;

// What goes wrong when a page is written wrong. Most mistakes don't compile.
public class MistakeTests
{
    [Theory]
    [InlineData("h.div(_class(\"card\"));")]
    [InlineData("h.div();")]
    [InlineData("_ = h.div();")]
    [InlineData("System.Action x = () => h.div();")]
    [InlineData("static void Card(Html h) => h.div();")]
    [InlineData("static Html.Tag Card(Html h) => h.div(); Card(h);")]
    [InlineData("static void Card(Html? h) { h?.div(); }")]
    public async Task A_forgotten_using(string code) => Assert.Equal("DH0001", await FirstError(code));

    [Theory]
    [InlineData("static async Task Rows(Html h) { await Task.Yield(); h.p(\"x\"); } Rows(h);")]
    [InlineData("static async Task Rows(Html h) { await Task.Yield(); h.p(\"x\"); } _ = Rows(h);")]
    [InlineData("static async ValueTask Rows(Html h) { await Task.Yield(); h.p(\"x\"); } Html.Render(h => Rows(h));")]
    [InlineData("h.FlushAsync();")]
    [InlineData("static void Layout(Html h, System.Action content) => content(); Layout(h, async () => { await Task.Yield(); h.p(\"x\"); });")]
    [InlineData("System.Action<Html> page = async h => { await Task.Yield(); h.p(\"x\"); };")]
    [InlineData("static async void Rows(Html h) { await Task.Yield(); h.p(\"x\"); }")]
    [InlineData("class Page { async void Rows(Html h) { await Task.Yield(); h.p(\"x\"); } }")]
    public async Task A_forgotten_await(string code) => Assert.Equal("DH0002", await FirstError(code));

    [Theory]
    [InlineData("p(\"text\");", "CS0103")]                                                          // a forgotten h.
    [InlineData("string s = $\"see {h.a(\"docs\")}\";", "CS9244")]                                  // an element in an ordinary string
    [InlineData("h.p($\"see {h.a()}\");", "CS0619")]                                                // an open element in a hole
    [InlineData("h.p($\"see {_class(\"x\")}\");", "CS0619")]                                        // an attribute in the text
    [InlineData("h.p(_title($\"see {h.b(\"x\")}\"), \"x\");", "CS9244")]                            // an element in an attribute
    [InlineData("h.p(_title($\"see {_id(\"x\")}\"), \"x\");", "CS0619")]                             // an attribute in an attribute
    [InlineData("h.td(5);", "CS1503")]                                                              // a number that isn't text: use $"{n}"
    [InlineData("h.a(\"/docs\", \"docs\");", "CS0619")]                                             // an attribute without its name
    [InlineData("h.a(\"docs\", _href(\"/docs\"));", "CS0619")]                                      // the text in front of the attributes
    [InlineData("var x = 1; h.a($\"docs {x}\", _href(\"/docs\"));", "CS0619")]
    [InlineData("h.a(_href(\"/docs\"), _class(\"nav\"), \"docs\");", "CS0619")]                      // several attributes without [ ]
    [InlineData("var x = \"\"; h.raw($\"<b>{x}</b>\");", "CS0619")]                                  // values in raw HTML aren't encoded
    [InlineData("var x = \"\"; h.markup(\"<b>\" + x);", "CS0619")]                                 // HTML that was put together before
    [InlineData("h.p($\"{async () => await Task.Yield()}\");", "CS0619")]                          // nothing waits for it
    [InlineData("h.markup($\"<p>{h.b()}</p>\");", "CS0619")]                                      // an open element in a hole
    [InlineData("Html.Render(async h => { await Task.Yield(); });", "CS0619")]                        // an async page that nobody waits for
    [InlineData("Html.RenderIndented(async h => { await Task.Yield(); });", "CS0619")]
    [InlineData("var user = \"x\"; h.script($\"go('{user}')\");", "CS0619")]                              // values in code aren't encoded
    [InlineData("var color = \"x\"; h.style($\"p {{ color: {color} }}\");", "CS0619")]
    [InlineData("h.img(\"a.png\");", "CS0619")]                                                     // text in an element that can't have any
    public async Task Does_not_compile(string code, string error) => Assert.Equal(error, await FirstError(code));

    [Theory]
    [InlineData("using (h.div(_class(\"card\"))) { h.p(\"x\"); }")]
    [InlineData("using var card = h.div();")]
    [InlineData("static Html.Tag Card(Html h) => h.div(); using (Card(h)) { }")]
    [InlineData("static Html.Tag Card(Html h) { var card = h.div(); h.h2(\"x\"); return card; }")]
    [InlineData("var tag = h.div(); tag.Dispose();")]
    [InlineData("static void Close(Html.Tag tag) { _ = tag; tag.Dispose(); }")]
    [InlineData("var id = \"x\"; h.script((string)$\"go('{id}')\"); h.script($\"go()\");")]
    [InlineData("static async Task Layout(Html h, System.Func<Task> content) { using (h.main()) await content(); } await Layout(h, async () => { await h.FlushAsync(); h.p(\"x\"); });")]
    [InlineData("static async Task Rows(Html h) { await Task.Yield(); } await Task.WhenAll(Rows(h)); System.Action other = async () => await Task.Yield();")]
    [InlineData("h.div(\"\"); h.br(); h.script(_src(\"x\")); h.textarea(); h.iframe(_src(\"x\"));")]
    [InlineData("static async Task Page(Html h) { using (h.div()) { await h.FlushAsync(); h.p(\"x\"); } }")]
    [InlineData("h.raw(\"<br>\"); h.raw($\"<br>\"); var x = \"\"; h.raw((string)$\"<b>{x}</b>\"); h.raw(\"x\" + x);")]
    [InlineData("h.a(_href(null), \"x\"); h.a([], \"x\"); h.a(default(Attr), \"x\"); string? none = null; h.p(none); h.p(_id(\"x\"), none);")]
    [InlineData("Attr[] set = [_id(\"x\")]; h.p(set, \"x\"); h.p([.. set, _class(\"y\")], $\"{1}\"); using (h.p(set)) { }")]
    [InlineData("static async Task<string> F() { await Task.Yield(); return \"\"; } h.p(_id(\"x\"), $\"{await F()}\"); h.p(_id(await F()), \"x\"); h.p([_id(await F()), _class(\"y\")], \"x\");")]
    public async Task Compiles(string code) => Assert.Null(await FirstError(code));

    [Fact]
    public async Task The_error_says_what_to_write() =>
        Assert.Contains("Write using (h.div(_class(\"card\"))) { ... }", (await Errors("h.div(_class(\"card\"));"))[0].GetMessage());

    [Theory]
    [InlineData("h.a(\"docs\", _href(\"/docs\"));")]
    [InlineData("h.a(_href(\"/docs\"), _class(\"nav\"), \"docs\");")]
    public async Task The_error_says_where_the_text_goes(string code) =>
        Assert.Contains("The text comes last, after the attributes: h.p(_class(\"x\"), \"text\"), or h.p([_class(\"x\"), _id(\"y\")], \"text\")", (await Errors(code))[0].GetMessage());

    [Theory]
    [InlineData("h.p([_id(\"x\"), _class(\"y\")], $\"Hi {await Name()}\");")]
    [InlineData("h.tag(\"x-y\", [_id(\"x\")], $\"Hi {h.b($\"{await Name()}\")}\");")]
    public async Task An_await_in_the_text_goes_with_one_attribute(string code)
    {
        var errors = await Errors("static async Task<string> Name() { await Task.Yield(); return \"\"; } " + code);
        Assert.Contains(errors, e => e.Id == "DH0005" && e.GetMessage().Contains("Await first, and use the value: var value = await Name();"));
    }

    [Theory]
    [InlineData("new Html(response.Body)", false)]
    [InlineData("new Html(context.Response.Body, bufferSize: 100)", false)]
    [InlineData("Html.RenderAsync(response.Body, async h => await h.FlushAsync())", false)]
    [InlineData("new Html(response.BodyWriter)", true)]
    [InlineData("new Html(new System.IO.MemoryStream())", true)]
    public async Task The_body_of_a_response_takes_no_page(string code, bool compiles) =>
        Assert.Equal(compiles ? null : "DH0004", await FirstError($"static object Page(Microsoft.AspNetCore.Http.HttpContext context, Microsoft.AspNetCore.Http.HttpResponse response) => {code};"));

    // At run time, for the cases the analyzer can't see, such as a Tag kept in a variable and never closed.

    [Fact]
    public void An_element_left_open_is_named()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Html.Render(h => { using (h.main()) { var forgotten = h.section(); h.p("x"); } }));
        Assert.StartsWith("<section> is still open at the end of <main>.", error.Message);

        error = Assert.Throws<InvalidOperationException>(() => Html.Render(h => { var forgotten = h.section(); }));
        Assert.StartsWith("<section> is still open at the end of the page.", error.Message);
    }

    [Fact]
    public void Blocks_further_out_dont_hide_the_element_that_was_left_open()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Html.Render(h =>
        {
            using (h.html())
            using (h.body())
            using (h.main()) { var a = h.section(); var b = h.div(); }
        }));
        Assert.StartsWith("<section> is still open at the end of <main>.", error.Message);
    }

    // The start tag is out before the holes run, so somebody has to write the end tag.
    [Fact]
    public void An_exception_in_a_hole_leaves_no_element_open()
    {
        static string Fail() => throw new FormatException();
        Assert.Equal("<div><p>Total: <b>x<i>Failed.</i></b></p></div><p>y</p>", Html.Render(h =>
        {
            using (h.div())
            {
                try { h.p($"Total: {h.b($"x{Fail()}")}"); }
                catch (FormatException) { h.i("Failed."); }
            }
            h.p("y");
        }));
        Assert.Equal("<p>a <b>b </b></p>", Html.Render(h => { try { h.p($"a {h.b($"b {Fail()}")}"); } catch (FormatException) { } }));
        Assert.Equal("<p>a <b>b c</b></p>", Html.Render(h => h.p($"a {Try(h)}c")));
        static string Try(Html h) { try { h.b($"b {Fail()}"); } catch (FormatException) { } return ""; }
    }

    // Panel fails after opening its section, so nothing closes it. That must not hide why it failed.
    [Fact]
    public void An_exception_is_not_hidden_by_the_element_it_left_open()
    {
        static Html.Tag Panel(Html h) { var panel = h.section(); h.h2($"{int.Parse("x")}"); return panel; }
        Assert.Throws<FormatException>(() => Html.Render(h => { using (h.main()) using (Panel(h)) h.p("x"); }));
    }

    [Fact]
    public void An_element_left_open_is_found_where_it_happened()
    {
        static void Broken(Html h) { using (h.main()) { var forgotten = h.tag("sl-card"); } }
        var error = Assert.Throws<InvalidOperationException>(() => Html.Render(h => { Broken(h); h.p("after"); }));
        Assert.Contains("using (h.tag(\"sl-card\", ...)) { ... }", error.Message);
        Assert.Contains("Broken", error.StackTrace);
    }

    [Fact]
    public async Task Nothing_is_sent_after_a_mistake()
    {
        var output = new StringWriter();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Html.RenderAsync(output, async h => { using (h.main()) { var forgotten = h.div(); } await h.FlushAsync(); }));
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void Closing_twice_is_an_error() =>
        Assert.Throws<InvalidOperationException>(() => Html.Render(h => { var tag = h.div(); tag.Dispose(); tag.Dispose(); }));

    [Theory]
    [InlineData("br")]
    [InlineData("INPUT")]
    [InlineData("script")]
    [InlineData("textarea")]
    [InlineData("1x")]
    public void Tag_refuses_elements_it_would_get_wrong(string name) =>
        Assert.Throws<ArgumentException>(() => Html.Render(h => h.tag(name, "x")));

    [Fact]
    public void A_disposed_writer_says_so()
    {
        var h = new Html();
        h.p("x");
        h.Dispose();
        h.Dispose();
        Assert.Throws<ObjectDisposedException>(() => h.p("x"));
    }

    internal static async Task<string?> FirstError(string code) => (await Errors(code)).FirstOrDefault()?.Id;

    private static readonly MetadataReference[] References = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator).Append(typeof(Html).Assembly.Location).Distinct()
        .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path)).ToArray();

    internal static async Task<ImmutableArray<Diagnostic>> Errors(string code)
    {
        var source = "using System.Threading.Tasks; using Codezerg.DirectHtml; using static Codezerg.DirectHtml.Attrs; var h = new Html();\n" + code;
        var compilation = CSharpCompilation.Create("page", [CSharpSyntaxTree.ParseText(source)], References)
            .WithAnalyzers([new ForgottenUsingAnalyzer(), new ForgottenAwaitAnalyzer(), new MarkupAnalyzer(), new ResponseBodyAnalyzer(), new AwaitInTextAnalyzer()]);
        var all = await compilation.GetAllDiagnosticsAsync();
        return [.. all.Where(d => d.Severity == DiagnosticSeverity.Error || d.Id == "AD0001").OrderBy(d => d.Location.SourceSpan.Start)];
    }
}
