using System.Diagnostics;
using Codezerg.FluentHtml;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Codezerg.DirectHtml.Perf;

// Starts Kestrel on localhost and sends it many requests at once. The clients run on the same machine, so the absolute numbers
// are lower than on a real server; the comparison is what matters. About 45 seconds.
public static class LoadTest
{
    private const int Clients = 50;

    public static async Task RunAsync()
    {
        var orders = OtherPages.Orders(100);
        var finished = Html.Render(h => Pages.OrdersPage(h, orders, "open"));

        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        await using var app = builder.Build();
        app.MapGet("/finished", () => Results.Content(finished, "text/html"));                       // no rendering: the most there is to get
        app.MapGet("/direct", () => Results.Html(h => Pages.OrdersPage(h, orders, "open")));
        app.MapGet("/markup", () => Results.Html(h => MarkupPages.OrdersPage(h, orders, "open")));
        app.MapGet("/fluent", () => OtherPages.OrdersPage(orders, "open").ToResult());
        app.MapGet("/direct-card", () => Results.Html(h => Pages.Card(h, orders[6])));
        app.MapGet("/fluent-card", () => OtherPages.Card(orders[6]).ToResult());
        await app.StartAsync();
        using var client = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };

        Console.WriteLine($"{Clients} clients at once, {Environment.ProcessorCount} cores shared with them, server GC");
        Console.WriteLine($"{"",-14} {"pages/s",9} {"p50 ms",7} {"p99 ms",7} {"KB each",8} {"errors",7}");
        foreach (var path in new[] { "/finished", "/direct", "/markup", "/fluent", "/direct-card", "/fluent-card" })
        {
            await Send(client, path, TimeSpan.FromSeconds(2));
            var (milliseconds, bytes, errors, seconds) = await Send(client, path, TimeSpan.FromSeconds(6));
            milliseconds.Sort();
            Console.WriteLine($"{path,-14} {milliseconds.Count / seconds,9:N0} {milliseconds[milliseconds.Count / 2],7:0.00} {milliseconds[milliseconds.Count * 99 / 100],7:0.00} {bytes / 1024.0 / milliseconds.Count,8:0.0} {errors,7}");
        }
    }

    private static async Task<(List<double> Milliseconds, long Bytes, long Errors, double Seconds)> Send(HttpClient client, string path, TimeSpan duration)
    {
        long bytes = 0, errors = 0;
        var clock = Stopwatch.StartNew();
        var all = await Task.WhenAll(Enumerable.Range(0, Clients).Select(_ => Task.Run(async () =>
        {
            var times = new List<double>(100_000);
            while (clock.Elapsed < duration)
            {
                long start = Stopwatch.GetTimestamp();
                using var response = await client.GetAsync(path);
                Interlocked.Add(ref bytes, (await response.Content.ReadAsByteArrayAsync()).Length);
                if (!response.IsSuccessStatusCode) Interlocked.Increment(ref errors);
                times.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            }
            return times;
        })));
        return (all.SelectMany(t => t).ToList(), bytes, errors, clock.Elapsed.TotalSeconds);
    }
}
