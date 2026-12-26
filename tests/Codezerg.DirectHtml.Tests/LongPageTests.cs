using System.Buffers;
using System.IO.Pipelines;
using System.Text;
using static Codezerg.DirectHtml.Attrs;

namespace Codezerg.DirectHtml.Tests;

/// <summary>A page longer than the writer's buffer leaves it in parts. What arrives must be the page that Render gives.</summary>
public class LongPageTests
{
    private static async Task<(string Page, int Announced)> ThroughAPipe(Func<Html, Task> page)
    {
        var stream = new MemoryStream();
        var pipe = PipeWriter.Create(stream, new StreamPipeWriterOptions(leaveOpen: true));
        int announced;
        using (var h = new Html(pipe))
        {
            await page(h);
            h.CheckClosed();
            announced = h.HasFlushed ? -1 : h.GetByteCount();
            await h.FlushAsync();
        }
        await pipe.CompleteAsync();
        return (Encoding.UTF8.GetString(stream.ToArray()), announced);
    }

    // A page of every kind of call, in an order that depends on the seed, so the buffer fills up in a different place each time.
    private static void Page(Html h, int seed)
    {
        var random = new Random(seed);
        string Text(int most) => string.Concat(Enumerable.Range(0, random.Next(most)).Select(_ => random.Next(12) switch
        {
            0 => "é", 1 => "😀", 2 => "&", 3 => "<", 4 => "\"", 5 => "漢", 6 => "\n", _ => "plain ",
        }));
        using (h.html(_lang("en")))
        using (h.body())
            for (int i = 0; i < 600; i++)
                switch (random.Next(10))
                {
                    case 0: h.p(Text(60), _class("a"), _class("b"), _title(Text(20))); break;
                    case 1: h.p($"{Text(40)}{h.strong(Text(10))} and {h.a($"{i}{h.em(Text(20), _id($"e{i}"))}", _href(Text(9)))}{Text(30)}", _title(Text(200))); break;
                    case 2: h.pre($"{(random.Next(2) == 0 ? "\n" : "")}{Text(50)}{i}", _class(Text(5))); break;
                    case 3: using (h.div(_data("n", i))) h.text(Text(80)); break;
                    case 4: h.text($"{Text(30)}{h.b(Text(5))}{i:0000}"); break;
                    case 9: h.tr($"{h.td($"{h.b($"{i}")}{Text(20)}", _class("c"))}{h.td(Text(40))}{Text(5)}", _id($"r{i}")); break;
                    case 5: h.raw($"<i>{i}</i>"); break;
                    case 6: h.script($"let s = '{i}</script>'".ToString(), _type("module")); break;
                    case 7: h.comment(Text(20)); break;
                    case 8: h.textarea(Text(random.Next(50) == 0 ? 9000 : 20), _name("t")); break;
                }
    }

    [Fact]
    public async Task A_long_page_arrives_whole()
    {
        for (int seed = 0; seed < 200; seed++)
        {
            var expected = Html.Render(h => Page(h, seed));
            var (page, announced) = await ThroughAPipe(h => { Page(h, seed); return Task.CompletedTask; });
            Assert.True(expected.Length > 20_000);
            Assert.True(expected == page, $"seed {seed}");
            Assert.Equal(Encoding.UTF8.GetByteCount(expected), announced);
        }
    }

    [Fact]
    public async Task One_text_longer_than_the_buffer_stays_in_place()
    {
        var part = new string('x', 30_000) + "😀";
        void Long(Html h)
        {
            h.p("before");
            h.p($"{part}{h.b($"{part}{h.i(part)}")}{part}", _class("long"), _title(part));
            h.p("after");
        }
        Assert.Equal(Html.Render(Long), (await ThroughAPipe(h => { Long(h); return Task.CompletedTask; })).Page);
    }

    [Fact]
    public async Task Half_an_emoji_waits_for_the_other_half()
    {
        for (int before = 16_380; before < 16_390; before++)
        {
            void Split(Html h)
            {
                h.text(new string('x', before));
                h.text("😀".AsSpan(0, 1));
                h.text("😀".AsSpan(1, 1));
                h.text(new string('y', 20_000));
            }
            Assert.Equal(new string('x', before) + "😀" + new string('y', 20_000), (await ThroughAPipe(h => { Split(h); return Task.CompletedTask; })).Page);
        }
    }

    [Fact]
    public async Task A_long_page_can_flush_on_the_way()
    {
        async Task Rows(Html h)
        {
            for (int i = 0; i < 5_000; i++)
            {
                h.p($"Row {i}, {h.b("é")}");
                if (i % 700 == 0)
                    await h.FlushAsync();
            }
        }
        Assert.Equal(await Html.RenderAsync(Rows), (await ThroughAPipe(Rows)).Page);
    }

    [Fact]
    public void Nothing_is_sent_before_a_flush()
    {
        var pipe = new Pipe();
        using var h = new Html(pipe.Writer);
        for (int i = 0; i < 20_000; i++)
            h.p("Hi");
        Assert.False(h.HasFlushed);
        Assert.Equal(0, pipe.Writer.UnflushedBytes);
        Assert.Equal(20_000 * "<p>Hi</p>".Length, h.ToString().Length);
    }

    // Brotli, as ASP.NET Core sets it, compresses each write by itself, so many small ones make a page larger.
    [Fact]
    public async Task A_long_page_is_handed_over_in_large_pieces()
    {
        var stream = new WriteSizes();
        var pipe = PipeWriter.Create(stream);
        using var h = new Html(pipe);
        for (int i = 0; i < 20_000; i++)
            h.p("Hi");
        await h.FlushAsync();
        Assert.Equal([65_536, 65_536, 20_000 * "<p>Hi</p>".Length - 2 * 65_536], stream.Sizes);
    }

    private sealed class WriteSizes : MemoryStream
    {
        public List<int> Sizes { get; } = [];

        public override ValueTask WriteAsync(ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default)
        {
            Sizes.Add(bytes.Length);
            return base.WriteAsync(bytes, cancellationToken);
        }
    }

    [Fact]
    public void A_buffer_keeps_its_size_after_a_hole_that_throws()
    {
        static string Fail() => throw new FormatException();
        var stream = new MemoryStream();
        using var h = new Html(stream, bufferSize: 4096);
        using (h.div())
        {
            try { h.p($"Total: {h.b($"x{Fail()}")}"); }
            catch (FormatException) { h.p("no total"); }
        }
        int most = 0;
        for (int i = 0; i < 20_000; i++) { h.p($"Row {h.b($"{i}")}"); most = Math.Max(most, h.ToString().Length); }
        Assert.InRange(most, 2048, 4096);
        h.Flush();
        Assert.EndsWith("<p>Row <b>19999</b></p>", Encoding.UTF8.GetString(stream.ToArray()));
    }
}
