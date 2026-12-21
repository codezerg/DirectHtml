# CLAUDE.md

## What this is

DirectHtml writes HTML straight to the output from plain C# functions. Each call writes its tag as it runs; nothing is kept, so a page costs about what a hand-written `StringBuilder` costs. Elements are methods on a writer (`h.p("Hi")`), an element with children is a `using` block, and attributes are structs passed as `params ReadOnlySpan<Attr>` (C# 13), which stay on the stack. Same naming rule as FluentHtml: tags are plain, attributes start with `_`.

It is the sister of FluentHtml (`C:\GitHub\FluentHtml`, on NuGet as `Codezerg.FluentHtml`), which builds the page as objects first. It was split off because the function style is no longer fluent.

The design lives in Gregory's meta repo: `C:\GitHub\meta\ideas\directhtml.md`, with its open questions. Read it before changing anything here.

**No magic:** every function maps to HTML directly. Nothing inferred, nothing hidden.

## Phase

Spikes. Each spike lives in `spikes/NN-name/` with its findings in `spikes/NN-name/RESULTS.md`; `spikes/README.md` lists them. `src/Codezerg.DirectHtml` holds the writer from spike 1, with only the elements and attributes the benchmark page needs. It is not a finished API.

## Build and run

```
dotnet build Codezerg.DirectHtml.slnx -c Release
cd spikes/01-functions-only
dotnet run -c Release -- check    # every version gives the same HTML
dotnet run -c Release             # benchmarks
```

## Rules

- Package ID and namespace: `Codezerg.DirectHtml`. Not on NuGet; publish only when Gregory says so.
- Target `net10.0` for now; which versions to support is an open question.
- Commits use the author name `Gregory` (repo-local git config), as in FluentHtml.
- Write dates as `YYYY-MM-DD`.
