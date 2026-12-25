# CLAUDE.md

## What this is

DirectHtml writes HTML straight to the output from plain C# functions. Each call writes its tag as it runs and nothing is kept, so a page costs about what a hand-written `StringBuilder` costs. It is the sister of FluentHtml (`C:\GitHub\FluentHtml`), which builds the page as objects first.

The design and its decisions live in Gregory's meta repo: `C:\GitHub\meta\ideas\directhtml.md`.

**No magic:** every function maps to HTML directly. Nothing inferred, nothing hidden. **Pleasant to use:** between two designs, pick the one a C# developer would guess. **Fast:** the structure of a page allocates nothing, and a test checks it.

## Commands

```
dotnet test tests/Codezerg.DirectHtml.Tests -c Release              # about 5 seconds
dotnet build Codezerg.DirectHtml.slnx -c Release                    # everything, spikes included
dotnet run examples/counter.cs                                      # one-file example apps
dotnet run --project demo/Codezerg.DirectHtml.Demo                  # htmx shopping list
dotnet run -c Release --project perf/Codezerg.DirectHtml.Perf       # times and memory, 20 seconds; or: -- load, -- bench
```

## Layout

- `src/Codezerg.DirectHtml/`: the library, net10.0, no dependencies.
  - `Html.cs`: the writer. Rendering, flushing, text, tags, encoding, the buffer, and the errors for elements left open.
  - `Html.Content.cs`: the interpolated string handler behind `h.p($"...")`.
  - `Html.Elements.cs`: one block per element. `Html.Indented.cs`: line breaks for `RenderIndented`.
  - `Attr.cs`: the attribute struct. `Attrs.cs`, `Attrs.Htmx.cs`: one function per attribute. `Attrs.Values.cs`: the same functions taking `$"..."`, through `AttrText.cs`, which formats numbers and dates the same in every language.
- `src/Codezerg.DirectHtml.Analyzers/`: DH0001, a forgotten `using`, and DH0002, a part of the page that nothing awaits. Ships inside the core package.
- `src/Codezerg.DirectHtml.AspNetCore/`: `Results.Html`, htmx request and response headers. AOT-compatible.
- `tests/`: `MistakeTests` compiles wrong code and expects errors. `StandardTests` checks elements and attributes against `HtmlStandard.txt`. `ReadmeTests` holds the README's examples.
- `spikes/`: the experiments behind the design, each with a `RESULTS.md`. They keep their own small writers and don't use `src/`.

## How the writer works

- The page goes into one pooled char buffer and is encoded to UTF-8 once, when it's sent (spike 2).
- In `h.p($"Hi {h.b("x")}", _class("y"))`, C# runs the holes before `p` itself runs. So the content lands in the buffer first; `Element(name, ref content, attrs)` then writes the start tag after it and swaps the two (spike 3).
- Complete elements return `Written`, a ref struct, so an element in an ordinary string doesn't compile. Open elements return `Tag`, an ordinary struct, so `await` works inside a `using` block.
- An element left open is noticed when the block around it closes, but thrown only when the page ends (or flushes). The block may be closing because of an exception, which a second one would hide.
- Bytes given to a `PipeWriter` are sent sooner or later, even after an error page. So everything that can fail is checked before.
- A pattern variable on a generic value (`value is ISpanFormattable f`) boxes numbers. Cast in place instead.

## Conventions

- Elements and attributes are lowercase, as in HTML. An attribute is its HTML name with `_` in front and `_` for each dash. Everything that isn't HTML uses normal C# names.
- An attribute function leaves the attribute out for null, or for `false` on a flag.
- An attribute function that takes a string needs its `$"..."` twin in `Attrs.Values.cs`; a test names the missing ones.
- A new element or attribute gets a `/// <summary>` that says what it's for, in plain words. When the HTML Standard changes, update `HtmlStandard.txt` and the tests say what's missing.
- Every README example must compile: add it to `ReadmeTests.cs`. Keep `Codezerg.DirectHtml.llms.txt` in step.
- Every project in the repo needs its own file name, or BenchmarkDotNet refuses to run.

## Rules

- Not on NuGet; publish only when Gregory says so.
- Commits use the author name `Gregory` (repo-local git config), as in FluentHtml.
- Write dates as `YYYY-MM-DD`.

## Releasing

1. Set `<Version>` in `src/Directory.Build.props`, and `#:package Codezerg.DirectHtml.AspNetCore@<version>` in `README.md` and `examples/*.cs`. **First release only:** the examples still have a `#:project` line, which becomes the `#:package` line; take the "Not on NuGet yet" note out of the README, and add the install commands and a NuGet badge.
2. Commit and push, and wait for CI to pass.
3. Publish a GitHub release tagged `v<version>`. `.github/workflows/publish.yml` checks that everything agrees, tests, packs and pushes both packages through Trusted Publishing. nuget.org needs a policy for this repo first (owner `codezerg`, repo `DirectHtml`, workflow `publish.yml`, glob `Codezerg.DirectHtml*`), and the repo needs the secret `NUGET_USER`.

A version can't be replaced or deleted on nuget.org once pushed, only unlisted.
