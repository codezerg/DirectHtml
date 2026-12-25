// Spike 2: write to a TextWriter, to one char buffer, or to UTF-8 bytes? See RESULTS.md.
//   dotnet run -c Release -- check   every version gives the same HTML
//   dotnet run -c Release -- quick   the times, in about 20 seconds: every version in turn, median of many rounds
//   dotnet run -c Release            BenchmarkDotNet: a few minutes; used for the allocations
using System.Buffers;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Spike.Library;

if (args.FirstOrDefault() == "check")
{
    var b = new Bench();
    b.Setup();
    var expected = b.ByHandString();
    foreach (var (name, html) in new[] { ("TextWriter", b.TextWriterString()), ("char buffer", b.CharsString()), ("UTF-8 buffer", b.Utf8String()) })
        Console.WriteLine($"{name}: string {(html == expected ? "ok" : "DIFFERENT")}");
    foreach (var (name, write) in new (string, Action)[] { ("TextWriter", b.TextWriterBytes), ("char buffer", b.CharsBytes), ("UTF-8 buffer", b.Utf8Bytes) })
    {
        write();
        Console.WriteLine($"{name}: bytes {(Encoding.UTF8.GetString(b.Output.WrittenSpan) == expected ? "ok" : "DIFFERENT")}");
    }
    return;
}

if (args.FirstOrDefault() == "quick")
{
    var b = new Bench();
    b.Setup();
    var versions = new (string Name, Action Run)[]
    {
        ("string: by hand", () => b.ByHandString()), ("string: TextWriter", () => b.TextWriterString()),
        ("string: char buffer", () => b.CharsString()), ("string: UTF-8 buffer", () => b.Utf8String()),
        ("bytes: by hand", b.ByHandBytes), ("bytes: TextWriter", b.TextWriterBytes),
        ("bytes: char buffer", b.CharsBytes), ("bytes: UTF-8 buffer", b.Utf8Bytes),
    };
    foreach (var v in versions) for (int i = 0; i < 3000; i++) v.Run();      // let the JIT finish
    Thread.Sleep(500);
    var times = versions.Select(_ => new List<double>()).ToArray();
    var stop = System.Diagnostics.Stopwatch.StartNew();
    while (stop.Elapsed < TimeSpan.FromSeconds(15))
        for (int v = 0; v < versions.Length; v++)                            // in turn, so a slow moment hits them all
        {
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            for (int i = 0; i < 100; i++) versions[v].Run();
            times[v].Add(System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMicroseconds / 100);
        }
    for (int v = 0; v < versions.Length; v++)
    {
        times[v].Sort();
        var t = times[v];
        Console.WriteLine($"{versions[v].Name,-22} median {t[t.Count / 2],6:0.0} µs   (10% {t[t.Count / 10]:0.0}, 90% {t[t.Count * 9 / 10]:0.0}, {t.Count} rounds)");
    }
    return;
}

BenchmarkRunner.Run<Bench>(args: args);

[MemoryDiagnoser]
[ShortRunJob]
public class Bench
{
    // Stands in for the response body: a buffer that already exists.
    public readonly ArrayBufferWriter<byte> Output = new(64 * 1024);
    private List<Order> _orders;

    [GlobalSetup]
    public void Setup() => _orders = Pages.Orders(100);

    [Benchmark(Description = "string: by hand (StringBuilder)")]
    public string ByHandString() => Pages.OrdersPageByHand(_orders, "open");

    [Benchmark(Description = "string: TextWriter (spike 1)")]
    public string TextWriterString()
    {
        using var output = new StringWriter();
        Spike.Functions.Pages.OrdersPage(new Codezerg.DirectHtml.Html(output), _orders, "open");
        return output.ToString();
    }

    [Benchmark(Description = "string: char buffer")]
    public string CharsString()
    {
        using var h = new Spike.Chars.Html();
        Spike.Chars.Pages.OrdersPage(h, _orders, "open");
        return h.ToString();
    }

    [Benchmark(Description = "string: UTF-8 buffer")]
    public string Utf8String()
    {
        using var h = new Spike.Utf8.Html();
        Spike.Utf8.Pages.OrdersPage(h, _orders, "open");
        return h.ToString();
    }

    [Benchmark(Description = "bytes: by hand (StringBuilder)")]
    public void ByHandBytes()
    {
        Output.ResetWrittenCount();
        Encoding.UTF8.GetBytes(Pages.OrdersPageByHand(_orders, "open"), Output);
    }

    [Benchmark(Description = "bytes: TextWriter (spike 1)")]
    public void TextWriterBytes()
    {
        Output.ResetWrittenCount();
        Encoding.UTF8.GetBytes(TextWriterString(), Output);
    }

    [Benchmark(Description = "bytes: char buffer")]
    public void CharsBytes()
    {
        Output.ResetWrittenCount();
        using var h = new Spike.Chars.Html();
        Spike.Chars.Pages.OrdersPage(h, _orders, "open");
        h.WriteTo(Output);
    }

    [Benchmark(Description = "bytes: UTF-8 buffer")]
    public void Utf8Bytes()
    {
        Output.ResetWrittenCount();
        using var h = new Spike.Utf8.Html();
        Spike.Utf8.Pages.OrdersPage(h, _orders, "open");
        h.WriteTo(Output);
    }
}
