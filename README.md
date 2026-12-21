# DirectHtml

HTML written straight to the output from plain C# functions. Each call writes its tag as it runs and nothing is kept, so a page costs about what a hand-written `StringBuilder` costs.

```csharp
using Codezerg.DirectHtml;
using static Codezerg.DirectHtml.Attrs;

static void Card(Html h, Order o)
{
    using (h.article(_class("card")))   // writes <article class="card">; the end of the block writes </article>
    {
        h.h2(o.Customer);
        h.p("$" + o.Total, _class("price"));
        h.a("Details", _href($"/orders/{o.Id}"));
    }
}
```

The sister of [FluentHtml](https://github.com/codezerg/FluentHtml), which builds the page as objects first. Same naming: tags are plain, attributes start with `_`.

## Status

Spike phase. Not on NuGet; the package will be `Codezerg.DirectHtml`. The writer in `src/` has only the elements and attributes the benchmark page uses.

## Speed

A 100-row orders page on .NET 10, from [spike 1](spikes/01-functions-only/RESULTS.md):

| | Time | Allocated |
|---|---|---|
| Hand-written `StringBuilder` | 39.5 µs | 184 KB |
| FluentHtml 1.0.0 | 117.0 µs | 377 KB |
| **DirectHtml** | **42.5 µs** | **135 KB** |

## Layout

- `src/Codezerg.DirectHtml`: the library (`net10.0`).
- `spikes/`: experiments, each with a `RESULTS.md`. [spikes/README.md](spikes/README.md) lists them.

## License

MIT
