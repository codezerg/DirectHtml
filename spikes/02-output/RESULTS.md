# Spike 2: where to write

Run 2026-12-26 on .NET 10.0.16, i5-12400F, Windows 11. The machine was busy, so single times moved by up to 40%; every version ran in turn, 266 rounds, and the order held at the 10%, 50% and 90% marks.

## Question

Spike 1 wrote to a `TextWriter`. Is it better to write into one char buffer and hand it over at the end, or straight into UTF-8 bytes?

## How to rerun

```
dotnet run -c Release -- check    # every version gives the same HTML, as a string and as bytes
dotnet run -c Release -- quick    # the times, in about 20 seconds
dotnet run -c Release             # BenchmarkDotNet, a few minutes; used for the allocations
```

The page is spike 1's: 100 orders, 24,761 characters. "Bytes" ends with the page as UTF-8 in a buffer that already exists, which is what sending a response does.

## Findings

| | String, median | Bytes, median | Bytes, fastest 10% | Allocated (bytes) |
|---|---|---|---|---|
| By hand (`StringBuilder`) | 54.2 µs | 55.9 µs | 44.7 µs | 184 KB |
| `TextWriter` (spike 1) | 66.9 µs | 71.1 µs | 54.8 µs | 135 KB |
| **One pooled char buffer** | **61.4 µs** | **61.2 µs** | **45.6 µs** | **22 KB** |
| One pooled UTF-8 buffer | 86.5 µs | 81.0 µs | 63.1 µs | 22 KB |

- **The char buffer wins.** It is as fast as the hand-written page when the page ends as bytes, and what's left of the allocations is the page's own strings (ids, dates, totals, URLs).
- **UTF-8 from the start is about a third slower.** A page is a few thousand small writes. Copying five characters is almost free; encoding five characters is a call each time. Encoding the whole page once at the end is vectorized and costs a couple of microseconds.

## Decision

Write into one pooled char buffer; encode once, when it's handed over. This also answers the design's worry about half a page sent with status 200: nothing leaves until the page is finished, so an exception midway is still a clean 500. Sending early is explicit: `await h.FlushAsync()`.
