using System.Buffers;
using System.IO.Pipelines;
using System.Text;

namespace Codezerg.DirectHtml.Tests;

public class OutputTests
{
    [Fact]
    public async Task To_a_text_writer()
    {
        var output = new StringWriter();
        Html.Render(output, h => h.p("Hi"));
        Assert.Equal("<p>Hi</p>", output.ToString());

        output = new StringWriter();
        await Html.RenderAsync(output, async h =>
        {
            using (h.div())
            {
                h.p("1");
                await h.FlushAsync();
                Assert.Equal("<div><p>1</p>", output.ToString());
                h.p("2");
            }
        });
        Assert.Equal("<div><p>1</p><p>2</p></div>", output.ToString());
    }

    [Fact]
    public async Task To_a_stream_as_utf8()
    {
        static void Page(Html h) { for (int i = 0; i < 5000; i++) h.p($"Café {i} 🎉"); }
        var expected = Encoding.UTF8.GetBytes(Html.Render(Page));

        var stream = new MemoryStream();
        Html.Render(stream, Page);
        Assert.True(stream.CanWrite);       // still open
        Assert.Equal(expected, stream.ToArray());

        stream = new MemoryStream();
        await Html.RenderAsync(stream, async h => { Page(h); await h.FlushAsync(); });
        Assert.Equal(expected, stream.ToArray());
    }

    [Fact]
    public async Task To_a_buffer_and_to_a_pipe()
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var h = new Html(buffer)) { h.p("Café"); h.Flush(); }
        Assert.Equal("<p>Café</p>", Encoding.UTF8.GetString(buffer.WrittenSpan));

        // A pipe sends when it is flushed, which takes an await.
        var pipe = new Pipe();
        using (var h = new Html(pipe.Writer))
        {
            h.p("Café");
            Assert.Throws<InvalidOperationException>(h.Flush);
            await h.FlushAsync();
            Assert.True(pipe.Reader.TryRead(out var read));
            Assert.Equal("<p>Café</p>", Encoding.UTF8.GetString(read.Buffer));
        }
    }

    [Fact]
    public async Task A_page_that_flushes_can_still_be_rendered_to_a_string() =>
        Assert.Equal("<p>1</p><p>2</p>", await Html.RenderAsync(async h => { h.p("1"); await h.FlushAsync(); h.Flush(); h.p("2"); }));

    // The start tag is written before the holes run, so there is no wrong moment to flush.
    [Fact]
    public async Task A_flush_can_happen_anywhere()
    {
        var output = new StringWriter();
        async Task<string> Flush(Html h) { await h.FlushAsync(); return output.ToString().Replace("<", "(").Replace(">", ")"); }
        await Html.RenderAsync(output, async h => h.p(_class("x"), $"a {h.b($"b {await Flush(h)}")}"));
        Assert.Equal("<p class=\"x\">a <b>b (p class=\"x\")a (b)b </b></p>", output.ToString());
    }

    // Every size, so that a full buffer falls at every place: in a tag, in a $"..." inside another, in an emoji.
    [Fact]
    public void A_buffer_of_any_size_gives_the_same_page()
    {
        static void Page(Html h)
        {
            using (h.html(_lang("en")))
            using (h.body(_class("a"), _class("b")))
            {
                for (int i = 0; i < 12; i++)
                {
                    h.p(_class("lead"), $"{h.b(_id($"b{i}"), $"{i} & 🎉 {h.i(_title("<\"🎉\">"), $"{i * 1.5m:0.00}")}")} and {h.a(_href("/docs"), "docs")}.");
                    h.text($"é {h.br()} {new string('x', i * 9)}");
                    h.textarea(_name("t"), $"\n{i}{h.b("x")}");
                    h.pre("\ntext");
                    using (h.pre()) h.text("\r\ntext");
                    h.markup($"<p title='{"it's 🎉"}' {_hidden(i % 2 == 0)} {_class($"m{i}")}>{i * 0.5}{h.b("🎉")}</p>");
                    h.text("🎉🎉🎉");
                    h.script("'</script>'");
                    h.comment("a -- b");
                    h.raw(new string('y', i * 40));
                }
            }
        }

        var expected = Html.Render(Page);
        for (int size = 1; size <= 16 * 1024; size *= 2)
            for (int shift = 0; shift < 64; shift++)
            {
                var stream = new MemoryStream();
                using var h = new Html(stream, bufferSize: size);
                h.raw(new string(' ', shift));
                Page(h);
                h.CheckClosed();
                h.Flush();
                Assert.Equal(expected, Encoding.UTF8.GetString(stream.ToArray(), shift, (int)stream.Length - shift));
            }
    }

    // Whatever is written, also a text of 100,000 characters in a $"...".
    [Fact]
    public void The_buffer_keeps_its_size()
    {
        static string Fail() => throw new FormatException();
        var stream = new MemoryStream();
        using var h = new Html(stream, bufferSize: 4096);
        int most = 0;
        string Look() { most = Math.Max(most, h.ToString().Length); return ""; }

        h.p("first");
        Assert.Equal(0, stream.Length);
        for (int i = 0; i < 5000; i++) { h.p(_class("row"), $"Row {i} {h.b("x")}"); Look(); }
        h.p($"{new string('x', 100_000)}{Look()}{h.b($"{new string('y', 100_000)}{Look()}")}");
        try { h.p($"Total: {h.b($"x{Fail()}")}"); } catch (FormatException) { }
        for (int i = 0; i < 5000; i++) { h.markup($"<p>Row {i}</p>"); Look(); }
        Assert.InRange(most, 2048, 4096);
    }

    [Fact]
    public async Task A_cancelled_page_stops()
    {
        var stream = new MemoryStream();
        var cancelled = new CancellationToken(canceled: true);
        void Endless() { using var h = new Html(stream, cancellationToken: cancelled); while (true) h.p("more"); }
        Assert.Throws<OperationCanceledException>(Endless);

        using var h = new Html(stream);
        h.p("Hi");
        await Assert.ThrowsAsync<OperationCanceledException>(async () => await h.FlushAsync(cancelled));
        Assert.Equal(0, stream.Length);
        Assert.Throws<ArgumentOutOfRangeException>(() => new Html(stream, bufferSize: 0));
    }

    [Fact]
    public void Writers_on_many_threads_dont_mix()
    {
        string Page(int n) => Html.Render(h => { using (h.ul()) for (int i = 0; i < 200; i++) h.li(_class("item"), $"{n}-{i} {h.b("&")}"); });
        var expected = Enumerable.Range(0, 200).Select(Page).ToArray();
        Parallel.For(0, 2000, i => Assert.Equal(expected[i % 200], Page(i % 200)));
    }

    // Everything but the page's own strings is free. This is the library's reason to exist, so it is a test.
    [Theory]
    [InlineData("text writer")]
    [InlineData("stream")]
    [InlineData("small buffer")]
    public void The_structure_of_a_page_allocates_nothing(string kind)
    {
        static void Page(Html h, DateTime day)
        {
            using (h.table(_id("orders"), _class("wide"), _class("striped", true)))
            {
                for (int i = 0; i < 50; i++)
                {
                    using (h.tr(_class("row"), _data("kind", "order")))
                    {
                        h.td($"{i}");
                        h.td("Bo & Co");
                        h.td(_class("day"), $"{day:yyyy-MM-dd}");
                        h.td([_class("total"), _title("Total")], $"${i * 1.25m:0.00} {h.b("paid")}");
                        using (h.td(_colspan(2)))
                            h.button([_hx_post("/pay"), _hx_target("closest tr").inherited(), _disabled(i % 2 == 0)], "Pay");
                    }
                    h.markup($"""<tr id="order-{i}" {_class("paid", i % 2 == 0)}><td>{day:yyyy-MM-dd}</td><td style="width: {i * 0.5}%">{"Bo & Co"} {h.b("new")}</td></tr>""");
                }
            }
        }

        var output = new CountingWriter();
        var stream = new MemoryStream(1024 * 1024);
        using var h = kind switch { "stream" => new Html(stream), "small buffer" => new Html(stream, bufferSize: 256), _ => new Html(output) };
        long allocated = long.MaxValue;
        // The JIT's first, unoptimized version boxes numbers. The optimized one takes over once the JIT has a quiet moment,
        // which is within a second alone, and later while other tests run.
        for (var clock = System.Diagnostics.Stopwatch.StartNew(); allocated > 0 && clock.Elapsed.TotalSeconds < 30;)
        {
            for (int i = 0; i < 50; i++) { Page(h, DateTime.UnixEpoch); h.Flush(); stream.Position = 0; }
            long before = GC.GetAllocatedBytesForCurrentThread();
            Page(h, DateTime.UnixEpoch);
            h.Flush();
            allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Thread.Sleep(150);
        }
        Assert.Equal(0, allocated);
        Assert.True(stream.Length + output.Characters > 0);
    }

    // Text that is streamed can be cut anywhere, also through an emoji, which is two chars.
    [Fact]
    public async Task An_emoji_can_be_cut_in_two_by_a_flush()
    {
        const string text = "ab\U0001F600cd";
        var stream = new MemoryStream();
        using var h = new Html(stream);
        h.text(text.AsSpan(0, 3));
        await h.FlushAsync();
        Assert.Equal(2, stream.Length);
        h.text(text.AsSpan(3));
        h.Flush();
        h.p($"{h.b("x")}");
        h.Flush();
        Assert.Equal(text + "<p><b>x</b></p>", Encoding.UTF8.GetString(stream.ToArray()));
    }

    private sealed class CountingWriter : TextWriter
    {
        public long Characters;
        public override Encoding Encoding => Encoding.UTF8;
        public override void Write(char value) => Characters++;
        public override void Write(char[] buffer, int index, int count) => Characters += count;
    }
}

public class IndentedTests
{
    // A script takes no room, so a line break next to one still shows as a space between "a" and "b".
    [Fact]
    public void Elements_that_dont_show_dont_make_a_space_in_the_text() =>
        Assert.Equal("a<script>1</script><script>2</script><!-- x --><!-- y -->b", Html.RenderIndented(h =>
        {
            h.text("a"); h.script("1"); h.script("2"); h.comment("x"); h.comment("y"); h.text("b");
        }));

    [Fact]
    public void A_template_in_the_text_doesnt_make_a_space_either() =>
        Assert.Equal("a<template>\n  <p>1</p>\n</template><template>\n  <p>2</p>\n</template>b", Html.RenderIndented(h =>
        {
            h.text("a"); using (h.template()) h.p("1"); using (h.template()) h.p("2"); h.text("b");
        }));

    [Fact]
    public void Lines_break_only_between_blocks()
    {
        var html = Html.RenderIndented(h =>
        {
            using (h.html())
            {
                using (h.head()) { h.meta(_charset("utf-8")); h.title("T"); }
                using (h.body())
                {
                    h.comment("note");
                    h.p($"Read the {h.a(_href("/docs"), "docs")}, {h.b("now")}.");
                    using (h.ul()) { h.li("1"); using (h.li()) { h.b("2"); h.text("!"); } }
                    using (h.div()) { h.text("a"); h.p("b"); h.text("c"); }
                    using (h.pre()) { h.div("x"); h.div("y"); }
                    h.div("");
                    using (h.p()) { h.a("x"); h.input(_name("n")); }
                }
            }
        });

        Assert.Equal("""
            <!DOCTYPE html>
            <html>
              <head>
                <meta charset="utf-8">
                <title>T</title>
              </head>
              <body>
                <!-- note -->
                <p>Read the <a href="/docs">docs</a>, <b>now</b>.</p>
                <ul>
                  <li>1</li>
                  <li><b>2</b>!</li>
                </ul>
                <div>a<p>b</p>c</div>
                <pre><div>x</div><div>y</div></pre>
                <div></div>
                <p><a>x</a><input name="n"></p>
              </body>
            </html>
            """.ReplaceLineEndings("\n"), html);
    }
}
