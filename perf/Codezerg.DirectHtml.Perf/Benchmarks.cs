using System.Buffers;
using System.Diagnostics;
using System.IO.Pipelines;
using System.Text;
using BenchmarkDotNet.Attributes;

namespace Codezerg.DirectHtml.Perf;

// "Response" ends with the page as UTF-8 in a pipe, which is what an endpoint does.
[MemoryDiagnoser]
[ShortRunJob]
public class Benchmarks
{
    private readonly List<Order> _orders = OtherPages.Orders(100);
    private readonly ReusedPipe _pipe = new();

    [Benchmark(Description = "Page to string: by hand (StringBuilder)")]
    public string ByHand() => OtherPages.OrdersPageByHand(_orders, "open");

    [Benchmark(Description = "Page to string: FluentHtml")]
    public string FluentHtml() => OtherPages.OrdersPage(_orders, "open").Render();

    [Benchmark(Description = "Page to string: DirectHtml")]
    public string DirectHtml() => Html.Render(h => Pages.OrdersPage(h, _orders, "open"));

    [Benchmark(Description = "Page to string: DirectHtml, h.markup")]
    public string Markup() => Html.Render(h => MarkupPages.OrdersPage(h, _orders, "open"));

    [Benchmark(Description = "Page to response: by hand (StringBuilder)")]
    public void ByHandResponse() { _pipe.Reset(); Encoding.UTF8.GetBytes(ByHand(), _pipe); }

    [Benchmark(Description = "Page to response: FluentHtml")]
    public void FluentHtmlResponse() { _pipe.Reset(); Encoding.UTF8.GetBytes(FluentHtml(), _pipe); }

    [Benchmark(Description = "Page to response: DirectHtml")]
    public void DirectHtmlResponse() => ToResponse(h => Pages.OrdersPage(h, _orders, "open"));

    [Benchmark(Description = "Page to response: DirectHtml, h.markup")]
    public void MarkupResponse() => ToResponse(h => MarkupPages.OrdersPage(h, _orders, "open"));

    private void ToResponse(Action<Html> page)
    {
        _pipe.Reset();
        using var h = new Html(_pipe);
        page(h);
        h.FlushAsync().GetAwaiter().GetResult();
    }

    [Benchmark(Description = "Card to string: FluentHtml")]
    public string FluentHtmlCard() => OtherPages.Card(_orders[6]).Render();

    [Benchmark(Description = "Card to string: DirectHtml")]
    public string DirectHtmlCard() => Html.Render(h => Pages.Card(h, _orders[6]));

    [Benchmark(Description = "Card to string: DirectHtml, h.markup")]
    public string MarkupCard() => Html.Render(h => MarkupPages.Card(h, _orders[6]));

    /// <summary>True when every version gives the same HTML; without that, comparing them means nothing.</summary>
    public bool Same()
    {
        var expected = ByHand();
        string Response(Action render) { render(); return Encoding.UTF8.GetString(_pipe.Written); }
        return FluentHtml() == expected && DirectHtml() == expected && Markup() == expected
            && Response(DirectHtmlResponse) == expected && Response(MarkupResponse) == expected
            && FluentHtmlCard() == DirectHtmlCard() && MarkupCard() == DirectHtmlCard();
    }

    /// <summary>Times, two seconds for each version: they run in turn, so a slow moment hits them all, and the median of many rounds counts.</summary>
    public void Quick(string filter)
    {
        var versions = new (string Name, int Times, Action Run)[]
        {
            ("page to string    by hand", 50, () => ByHand()), ("page to string    FluentHtml", 50, () => FluentHtml()), ("page to string    DirectHtml", 50, () => DirectHtml()), ("page to string    h.markup", 50, () => Markup()),
            ("page to response  by hand", 50, ByHandResponse), ("page to response  FluentHtml", 50, FluentHtmlResponse), ("page to response  DirectHtml", 50, DirectHtmlResponse), ("page to response  h.markup", 50, MarkupResponse),
            ("card to string    FluentHtml", 5000, () => FluentHtmlCard()), ("card to string    DirectHtml", 5000, () => DirectHtmlCard()), ("card to string    h.markup", 5000, () => MarkupCard()),
        }.Where(v => v.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToArray();
        foreach (var version in versions)
            for (int i = 0; i < 3000; i++) version.Run();
        Thread.Sleep(500);

        var times = versions.Select(_ => new List<double>()).ToArray();
        var allocated = new long[versions.Length];
        for (var clock = Stopwatch.StartNew(); clock.Elapsed < TimeSpan.FromSeconds(2 * versions.Length);)
            for (int v = 0; v < versions.Length; v++)
            {
                long before = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
                for (int i = 0; i < versions[v].Times; i++) versions[v].Run();
                times[v].Add(Stopwatch.GetElapsedTime(start).TotalMicroseconds / versions[v].Times);
                allocated[v] = (GC.GetAllocatedBytesForCurrentThread() - before) / versions[v].Times;
            }

        for (int v = 0; v < versions.Length; v++)
        {
            var t = times[v];
            t.Sort();
            Console.WriteLine($"{versions[v].Name,-30} {t[t.Count / 2],7:0.00} µs  (fastest 10%: {t[t.Count / 10],6:0.00})  {allocated[v] / 1024.0,6:0.0} KB");
        }
    }

    // A response that is always ready for the next page.
    private sealed class ReusedPipe : PipeWriter
    {
        private readonly ArrayBufferWriter<byte> _bytes = new(64 * 1024);
        public ReadOnlySpan<byte> Written => _bytes.WrittenSpan;
        public void Reset() => _bytes.ResetWrittenCount();
        public override void Advance(int bytes) => _bytes.Advance(bytes);
        public override Memory<byte> GetMemory(int sizeHint = 0) => _bytes.GetMemory(sizeHint);
        public override Span<byte> GetSpan(int sizeHint = 0) => _bytes.GetSpan(sizeHint);
        public override ValueTask<FlushResult> FlushAsync(CancellationToken cancellationToken = default) => default;
        public override void Complete(Exception? exception = null) { }
        public override void CancelPendingFlush() { }
    }
}
