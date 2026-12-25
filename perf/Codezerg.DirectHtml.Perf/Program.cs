// How fast DirectHtml is, next to the same page written by hand and with FluentHtml.
//   dotnet run -c Release             quick: times and memory, in about 20 seconds
//   dotnet run -c Release -- quick response    only the versions with "response" in their name
//   dotnet run -c Release -- load     Kestrel with 50 clients, about 45 seconds
//   dotnet run -c Release -- bench    BenchmarkDotNet, a few minutes
using BenchmarkDotNet.Running;
using Codezerg.DirectHtml.Perf;

var benchmarks = new Benchmarks();
if (!benchmarks.Same())
{
    Console.WriteLine("The versions don't give the same HTML, so there is nothing to compare.");
    return 1;
}

switch (args.FirstOrDefault())
{
    case null or "quick": benchmarks.Quick(args.ElementAtOrDefault(1) ?? ""); break;
    case "load": await LoadTest.RunAsync(); break;
    case "bench": BenchmarkRunner.Run<Benchmarks>(args: args[1..]); break;
    default: Console.WriteLine("Use: quick | load | bench"); return 1;
}
return 0;
