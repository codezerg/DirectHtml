// Spike 1: DirectHtml against FluentHtml and a hand-written StringBuilder. See RESULTS.md.
//   dotnet run -c Release -- check   checks that every version gives the same HTML
//   dotnet run -c Release            runs the benchmarks
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Codezerg.DirectHtml;
using Lib = Spike.Library.Pages;
using Fn = Spike.Functions.Pages;

if (args.FirstOrDefault() == "check")
{
    var orders = Lib.Orders(100);
    var byHand = Lib.OrdersPageByHand(orders, "open");
    var library = Lib.OrdersPage(orders, "open").Render();
    var functions = Bench.RenderFunctions(orders);
    var card = orders[6];
    var cardLib = Lib.Card(card).Render();
    var cardFn = Bench.RenderCard(card);
    Console.WriteLine($"page: FluentHtml == by hand: {library == byHand}, DirectHtml == by hand: {functions == byHand}, {functions.Length:N0} chars");
    Console.WriteLine($"card: DirectHtml == FluentHtml: {cardFn == cardLib}");
    var mixed = Bench.RenderMixed(orders);
    Console.WriteLine($"page: mixed (writer + FluentHtml nodes and attributes) == by hand: {mixed == byHand}");
    var lost = new StringWriter(); Spike.LibAttrs.Pages.Forgot(new Spike.LibAttrs.Writer(lost));
    Console.WriteLine($"forgot h.: {lost}");
    Console.WriteLine(cardFn);
    return;
}

BenchmarkRunner.Run<Bench>(args: args);

[MemoryDiagnoser]
[ShortRunJob]
public class Bench
{
    private List<Spike.Library.Order> _orders = null!;
    private Spike.Library.Order _order = null!;

    [GlobalSetup]
    public void Setup()
    {
        _orders = Lib.Orders(100);
        _order = _orders[6];
    }

    public static string RenderFunctions(IReadOnlyList<Spike.Library.Order> orders)
    {
        using var output = new StringWriter();
        Fn.OrdersPage(new Html(output), orders, "open");
        return output.ToString();
    }

    public static string RenderCard(Spike.Library.Order order)
    {
        using var output = new StringWriter();
        Fn.Card(new Html(output), order);
        return output.ToString();
    }

    [Benchmark(Description = "Page: by hand (StringBuilder)", Baseline = true)]
    public string ByHand() => Lib.OrdersPageByHand(_orders, "open");

    [Benchmark(Description = "Page: FluentHtml (objects)")]
    public string Library() => Lib.OrdersPage(_orders, "open").Render();

    [Benchmark(Description = "Page: DirectHtml")]
    public string Functions() => RenderFunctions(_orders);

    public static string RenderMixed(IReadOnlyList<Spike.Library.Order> orders)
    {
        using var output = new StringWriter();
        Spike.LibAttrs.Pages.OrdersPage(new Spike.LibAttrs.Writer(output), orders, "open");
        return output.ToString();
    }

    [Benchmark(Description = "Page: writer with FluentHtml's attributes, mixed")]
    public string Mixed() => RenderMixed(_orders);

    [Benchmark(Description = "Card: FluentHtml")]
    public string CardLibrary() => Lib.Card(_order).Render();

    [Benchmark(Description = "Card: DirectHtml")]
    public string CardFunctions() => RenderCard(_order);
}
