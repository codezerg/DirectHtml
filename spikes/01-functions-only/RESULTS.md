# Spike 1: functions only

Run 2026-12-21 on .NET 10.0.16, BenchmarkDotNet 0.14.0 (now 0.15.8; ShortRun: 3 iterations), i5-12400F, Windows 11. Absolute times moved by up to 25% between runs (the hand-written page took 39 to 48 µs); the ratios held.

## Question

Can HTML be written with functions only, so that nothing is allocated for the page's structure? How fast is that next to FluentHtml and a hand-written `StringBuilder`? Can it be used alongside FluentHtml?

## How to rerun

```
dotnet run -c Release -- check    # every version gives the same HTML; also shows the forgotten-h. trap
dotnet run -c Release             # the benchmarks
```

- `ByHandAndFluentHtml.cs`: the orders page from FluentHtml's perf project (`perf/Codezerg.FluentHtml.Perf/Pages.cs`), unchanged, and the same page written by hand with a `StringBuilder`.
- `DirectHtmlPages.cs`: the same page with DirectHtml as it was then (`Writer/`). Data formatting is kept identical (same `ToString` calls, same interpolated strings), so only the structure differs.
- `MixedPages.cs`: from before DirectHtml was split off. A writer that takes FluentHtml's attributes and writes FluentHtml nodes in place (`h.add(node)`), as if the function style were added to FluentHtml itself.

The page: layout, three filter links, and a table of 100 orders, each row with an htmx button. 24,761 characters. All versions give identical HTML (`check`).

## Findings

**FluentHtml's syntax can't avoid objects.** C# runs a call's arguments before the call: in `div(h2("Title"))`, `h2` runs before `div` has written `<div>`, so something has to hold `h2`'s result. Writing directly means each call writes as it runs, and nesting becomes a `using` block:

```csharp
using (h.article(_class("card")))   // writes <article class="card">; the end of the block writes </article>
{
    h.h2(o.Customer);
    h.p("$" + o.Total, _class("price"));
    h.a("Details", _href($"/orders/{o.Id}"));
}
```

Attributes are structs passed as `params ReadOnlySpan<Attr>` (C# 13), which the compiler keeps on the stack. `Tag`, the value a `using` block disposes, is a struct too.

**Speed**, this run:

| | Time | vs by hand | Allocated |
|---|---|---|---|
| Page: by hand (`StringBuilder`) | 39.5 µs | 1.00 | 184 KB |
| Page: FluentHtml 1.0.0 (objects) | 117.0 µs | 2.97 | 377 KB |
| **Page: DirectHtml** | **42.5 µs** | **1.08** | **135 KB** |
| Page: writer with FluentHtml's attributes, mixed | 46.0 µs | 1.17 | 159 KB |
| Card: FluentHtml | 639 ns | | 2.91 KB |
| **Card: DirectHtml** | **269 ns** | | **1.49 KB** |

Two earlier runs the same day, same code in a scratch folder: FluentHtml 135 and 159 µs, DirectHtml 48 and 52 µs, by hand 48 µs both times.

- DirectHtml is 2.7 to 3× faster than FluentHtml and within 10% of the hand-written page.
- Its 135 KB is the output (a 24,761-character string, about 50 KB, plus the `StringWriter`'s buffer as it grows) and the strings the page formats (about six per row: ids, dates, totals, URLs). By that arithmetic the structure allocates nothing; not checked with a profiler.
- The hand-written page allocates more than DirectHtml because it starts with a 64K-character `StringBuilder` (128 KB).

**Using it alongside FluentHtml:**

| Check | Result |
|---|---|
| One file using FluentHtml's functions and writer methods (`using static Codezerg.FluentHtml.Html` plus `h.`) | Compiles with no warnings, same page (`MixedPages.cs`) |
| Forgetting `h.` on a single element there: `p("this paragraph is lost");` inside a `using` block | Compiles silently; FluentHtml's `p` builds a node and throws it away. Output `<main></main>` (`check` prints it) |
| A file importing only DirectHtml, same mistake | Compile error CS0103: `p` doesn't exist (checked with a temporary file) |
| A file importing both libraries' attributes | Compile error CS0121: `_class` is ambiguous (checked with a temporary file) |
| Writer using FluentHtml's attribute objects instead of structs | +3.5 µs, +24 KB on the page. The mixed page also writes a few FluentHtml nodes, so that's an upper bound |

**What it costs to write:**

- Pages are statements, not expressions. Components return nothing and take `h`; a layout would take its content as a lambda.
- The text comes before the attributes (`h.p("Hi", _class("x"))`), because `params` must be last.
- Text with tags inside gets long: `using (h.p()) { h.text("Hi "); h.strong(name); }` instead of FluentHtml's `p("Hi ", strong(name))`.
- Plain `foreach` and `if` replace `each` and `when`.
- A forgotten `using` leaves a tag open. The writer doesn't check yet; it could track open tags and throw at the first mismatch.

## Not covered

Only the elements and attributes the page needs exist. No open-tag tracking, no `<script>`/`<style>` text rules, no indented output, no ASP.NET Core result. Which .NET versions to support, and whether to write to a `TextWriter` or straight to the response, are open questions in the design.
