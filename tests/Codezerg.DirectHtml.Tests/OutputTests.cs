using System.IO.Pipelines;
using System.Text;

namespace Codezerg.DirectHtml.Tests;

public class OutputTests
{
    [Fact]
    public void To_a_text_writer()
    {
        var output = new StringWriter();
        Html.Render(output, h => h.p("Hi"));
        Assert.Equal("<p>Hi</p>", output.ToString());
    }

    [Fact]
    public async Task To_a_text_writer_from_an_async_page()
    {
        var output = new StringWriter();
        await Html.RenderAsync(output, async h =>
        {
            using (h.div())
            {
                h.p("1");
                await h.FlushAsync();
                Assert.Equal("<div><p>1</p>", output.ToString());
                Assert.True(h.HasFlushed);
                h.p("2");
            }
        });
        Assert.Equal("<div><p>1</p><p>2</p></div>", output.ToString());
    }

    [Fact]
    public void Nothing_is_sent_when_the_page_fails()
    {
        var output = new StringWriter();
        Assert.Throws<FormatException>(() => Html.Render(output, h => { h.p("Hi"); h.p($"{int.Parse("x")}"); }));
        Assert.Throws<InvalidOperationException>(() => Html.Render(output, h => { var open = h.div(); }));
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public async Task To_a_pipe_as_utf8()
    {
        var stream = new MemoryStream();
        var pipe = PipeWriter.Create(stream, new StreamPipeWriterOptions(leaveOpen: true));
        using (var h = new Html(pipe))
        {
            for (int i = 0; i < 5000; i++)
                h.p($"Café {i} 🎉");
            Assert.Equal(Encoding.UTF8.GetByteCount(h.ToString()), h.GetByteCount());
            await h.FlushAsync();
            h.p("end");
            await h.FlushAsync();
            Assert.Throws<InvalidOperationException>(h.Flush);
        }
        var html = Encoding.UTF8.GetString(stream.ToArray());
        Assert.StartsWith("<p>Café 0 🎉</p><p>Café 1 🎉</p>", html);
        Assert.EndsWith("<p>Café 4999 🎉</p><p>end</p>", html);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task To_a_stream_as_utf8(bool wait)
    {
        var stream = new MemoryStream();
        using (var h = new Html(stream))
        {
            for (int i = 0; i < 5000; i++)
                h.p($"Café {i} 🎉");
            Assert.Equal(0, stream.Length);
            Assert.False(h.HasFlushed);
            int size = h.GetByteCount();
            if (wait) await h.FlushAsync(); else h.Flush();
            Assert.Equal(size, stream.Length);
            Assert.True(h.HasFlushed);
            h.p("end");
            if (wait) await h.FlushAsync(); else h.Flush();
        }
        Assert.True(stream.CanWrite);       // still open
        Assert.Equal(string.Concat(Enumerable.Range(0, 5000).Select(i => $"<p>Café {i} 🎉</p>")) + "<p>end</p>", Encoding.UTF8.GetString(stream.ToArray()));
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
                    h.p($"{h.b($"{i} & 🎉 {h.i($"{i * 1.5m:0.00}", _title("<\"🎉\">"))}", _id($"b{i}"))} and {h.a("docs", _href("/docs"))}.", _class("lead"));
                    h.text($"é {h.br()} {new string('x', i * 9)}");
                    h.textarea($"\n{i}{h.b("x")}", _name("t"));
                    h.pre("\ntext");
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

    [Fact]
    public void A_full_buffer_is_written_to_the_stream()
    {
        var stream = new MemoryStream();
        using var h = new Html(stream, bufferSize: 4096);
        int most = 0;
        void Rows() { for (int i = 0; i < 5000; i++) { h.p($"Row {i} {h.b("x")}", _class("row")); most = Math.Max(most, h.ToString().Length); } }

        h.p("first");
        Assert.False(h.HasFlushed);
        Rows();
        Assert.True(h.HasFlushed);
        Assert.InRange(most, 2048, 4096);

        // One text that is longer makes room for itself, and only for itself.
        h.p($"{new string('x', 50_000)}");
        h.raw(new string('y', 5000));
        Rows();
        most = 0;
        Rows();
        Assert.InRange(most, 2048, 4096);
    }

    [Fact]
    public void A_full_buffer_stops_a_cancelled_page()
    {
        var stream = new MemoryStream();
        using var h = new Html(stream, bufferSize: 16, new CancellationToken(canceled: true));
        void Endless() { while (true) h.p("more"); }
        Assert.Throws<OperationCanceledException>(Endless);
        Assert.Equal(0, stream.Length);
        Assert.Throws<ArgumentOutOfRangeException>(() => new Html(stream, bufferSize: 0));
    }

    [Fact]
    public async Task A_cancelled_page_sends_nothing_to_its_stream()
    {
        var stream = new MemoryStream();
        using var h = new Html(stream, new CancellationToken(canceled: true));
        h.p("Hi");
        await Assert.ThrowsAsync<OperationCanceledException>(async () => await h.FlushAsync());
        Assert.Throws<OperationCanceledException>(h.Flush);

        using var other = new Html(stream);
        other.p("Hi");
        await Assert.ThrowsAsync<OperationCanceledException>(async () => await other.FlushAsync(new CancellationToken(canceled: true)));
        Assert.Equal(0, stream.Length);
    }

    [Fact]
    public async Task A_page_that_flushes_can_still_be_rendered_to_a_string() =>
        Assert.Equal("<p>1</p><p>2</p>", await Html.RenderAsync(async h => { h.p("1"); await h.FlushAsync(); h.Flush(); h.p("2"); }));

    [Fact]
    public async Task Flushing_in_the_middle_of_an_elements_text_is_an_error()
    {
        async Task<string> Flush(Html h) { h.text("x"); await h.FlushAsync(); return "y"; }
        await Assert.ThrowsAsync<InvalidOperationException>(() => Html.RenderAsync(new StringWriter(), async h => h.p($"a {await Flush(h)}")));
    }

    [Fact]
    public void Writers_on_many_threads_dont_mix()
    {
        string Page(int n) => Html.Render(h => { using (h.ul()) for (int i = 0; i < 200; i++) h.li($"{n}-{i} {h.b("&")}", _class("item")); });
        var expected = Enumerable.Range(0, 200).Select(Page).ToArray();
        Parallel.For(0, 2000, i => Assert.Equal(expected[i % 200], Page(i % 200)));
    }

    // Everything but the page's own strings is free. This is the library's reason to exist, so it is a test.
    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(true, 1024)]
    public void The_structure_of_a_page_allocates_nothing(bool toStream, int bufferSize)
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
                        h.td($"{day:yyyy-MM-dd}");
                        h.td($"${i * 1.25m:0.00} {h.b("paid")}");
                        using (h.td(_colspan(2)))
                            h.button("Pay", _hx_post("/pay"), _hx_target("closest tr").inherited(), _disabled(i % 2 == 0));
                    }
                }
            }
        }

        var output = new CountingWriter();
        var stream = new MemoryStream(1024 * 1024);
        using var h = bufferSize > 0 ? new Html(stream, bufferSize) : toStream ? new Html(stream) : new Html(output);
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
        Assert.True((toStream ? stream.Length : output.Characters) > 0);
    }

    // Text that is streamed can be cut anywhere, also through an emoji, which is two chars.
    [Fact]
    public async Task An_emoji_can_be_cut_in_two_by_a_flush()
    {
        var pipe = new System.IO.Pipelines.Pipe();
        using var h = new Html(pipe.Writer);
        const string text = "ab\U0001F600cd";
        h.text(text.AsSpan(0, 3));
        Assert.Equal(2, h.GetByteCount());
        await h.FlushAsync();
        h.text(text.AsSpan(3));
        Assert.Equal(6, h.GetByteCount());
        await h.FlushAsync();
        h.p($"{h.b("x")}");
        await h.FlushAsync();
        await pipe.Writer.CompleteAsync();
        Assert.Equal(text + "<p><b>x</b></p>", await new StreamReader(pipe.Reader.AsStream()).ReadToEndAsync());

        var stream = new MemoryStream();
        using var toStream = new Html(stream);
        toStream.text(text.AsSpan(0, 3));
        await toStream.FlushAsync();
        Assert.Equal(2, stream.Length);
        toStream.text(text.AsSpan(3));
        toStream.Flush();
        Assert.Equal(text, Encoding.UTF8.GetString(stream.ToArray()));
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
                    h.p($"Read the {h.a("docs", _href("/docs"))}, {h.b("now")}.");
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
