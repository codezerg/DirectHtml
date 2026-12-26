using System.Text;
using Microsoft.AspNetCore.Http;
using static Codezerg.DirectHtml.Attrs;

namespace Codezerg.DirectHtml.Tests;

/// <summary>A response gets a page in parts, once it is complete. What arrives must be the page that Render gives.</summary>
public class LongPageTests
{
    private static async Task<(string Page, long? Announced)> AsAResponse(Func<Html, Task> page)
    {
        var context = new DefaultHttpContext();
        var body = new MemoryStream();
        context.Response.Body = body;
        await Results.Html(page).ExecuteAsync(context);
        return (Encoding.UTF8.GetString(body.ToArray()), context.Response.ContentLength);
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
                    case 0: h.p([_class("a"), _class("b"), _title(Text(20))], Text(60)); break;
                    case 1: h.p(_title(Text(200)), $"{Text(40)}{h.strong(Text(10))} and {h.a(_href(Text(9)), $"{i}{h.em(_id($"e{i}"), Text(20))}")}{Text(30)}"); break;
                    case 2: h.pre(_class(Text(5)), $"{(random.Next(2) == 0 ? "\n" : "")}{Text(50)}{i}"); break;
                    case 3: using (h.div(_data("n", i))) h.text(Text(80)); break;
                    case 4: h.text($"{Text(30)}{h.b(Text(5))}{i:0000}"); break;
                    case 9: h.tr(_id($"r{i}"), $"{h.td(_class("c"), $"{h.b($"{i}")}{Text(20)}")}{h.td(Text(40))}{Text(5)}"); break;
                    case 5: h.markup($"<i id=\"{Text(9)}\" {_title(Text(30))}>{i}{Text(20)}{h.b(Text(9))}</i>"); break;
                    case 6: h.script(_type("module"), $"let s = '{i}</script>'".ToString()); break;
                    case 7: h.comment(Text(20)); break;
                    case 8: h.textarea(_name("t"), Text(random.Next(50) == 0 ? 9000 : 20)); break;
                }
    }

    [Fact]
    public async Task A_long_page_arrives_whole()
    {
        for (int seed = 0; seed < 200; seed++)
        {
            var expected = Html.Render(h => Page(h, seed));
            var (page, announced) = await AsAResponse(h => { Page(h, seed); return Task.CompletedTask; });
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
            h.p([_class("long"), _title(part)], $"{part}{h.b($"{part}{h.i(part)}")}{part}");
            h.p("after");
        }
        Assert.Equal(Html.Render(Long), (await AsAResponse(h => { Long(h); return Task.CompletedTask; })).Page);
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
            Assert.Equal(new string('x', before) + "😀" + new string('y', 20_000), (await AsAResponse(h => { Split(h); return Task.CompletedTask; })).Page);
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
        Assert.Equal(await Html.RenderAsync(Rows), (await AsAResponse(Rows)).Page);
    }

    [Fact]
    public async Task Nothing_is_sent_before_the_page_is_complete()
    {
        var context = new DefaultHttpContext();
        var body = new MemoryStream();
        context.Response.Body = body;
        await Results.Html(h =>
        {
            for (int i = 0; i < 20_000; i++)
                h.p("Hi");
            Assert.False(context.Response.HasStarted);
            Assert.Equal(0, context.Response.BodyWriter.UnflushedBytes);
            Assert.Equal(0, body.Length);
        }).ExecuteAsync(context);
        Assert.Equal(20_000 * "<p>Hi</p>".Length, body.Length);
    }

    // Brotli, as ASP.NET Core sets it, compresses each write by itself, so many small ones make a page larger.
    [Fact]
    public async Task A_long_page_is_handed_over_in_large_pieces()
    {
        var context = new DefaultHttpContext();
        var body = new WriteSizes();
        context.Response.Body = body;
        await Results.Html(h => { for (int i = 0; i < 20_000; i++) h.p("Hi"); }).ExecuteAsync(context);
        Assert.Equal(20_000 * "<p>Hi</p>".Length, body.Sizes.Sum());
        Assert.Equal(3, body.Sizes.Count);
        Assert.All(body.Sizes[..^1], size => Assert.InRange(size, 60_000, 65_536));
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
}
