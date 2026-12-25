# Spike 3: elements in the holes of `$"..."`

Run 2026-12-26 on .NET 10.0.16, C# 14.

## Question

Text with a tag inside took a block in spike 1:

```csharp
using (h.p()) { h.text("Read the "); h.a("docs", _href("/docs")); h.text("."); }
```

Can it be one line, with nothing built and thrown away?

## Answer

Yes:

```csharp
h.p($"Read the {h.a("docs", _href("/docs"))}.")     // <p>Read the <a href="/docs">docs</a>.</p>
```

C# runs an interpolated string piece by piece, left to right, when the parameter is an *interpolated string handler*. So `h.a(...)` runs exactly where it stands in the sentence and writes itself there. The one problem is that `p`'s start tag comes first in HTML but its attributes come last in C#. The writer writes the start tag after the content and swaps the two inside its buffer. That needs the char buffer from spike 2; a `TextWriter` can't do it.

Numbers and dates in holes are formatted straight into the buffer: `h.td($"{o.Total:0.00}")` makes no string.

## How to rerun

```
dotnet run -c Release
```

## Findings

| Check | Result |
|---|---|
| Nested holes, a condition (`{(isNew ? h.strong("new") : default)}`), void elements, a component that returns its element, `await` in a hole | All give the right HTML |
| Allocated by 1,000 lines like `h.p($"#{i}: ${total:0.00}, see {h.a(...)}.", _class("lead"))` | 0 bytes, once the JIT has optimized the code |
| `string s = $"see {h.a("docs")}"`, which would write the link in the wrong place | Doesn't compile (CS9244): elements return a `ref struct`, which an ordinary string can't hold |
| An open element in a hole, `{h.a()}` | Doesn't compile (CS0619), with a message that says what to write |
| Keeping an element's result across an `await` | Doesn't compile (CS4007) |
| A forgotten `h.` | Doesn't compile (CS0103) |
| Attribute sets: an `Attr[]`, or `[_class("card"), .. more]` | Compile and work, so no extra API is needed for them |
| **A forgotten `using`**, `h.p(_class("x"));` | **Compiles.** This is the one mistake the types can't catch; it needs an analyzer |

## Decision

Every element takes its text as a string or as `$"..."` with elements in the holes. A forgotten `using` becomes a compile error through an analyzer in the package, and the writer also tracks open elements and throws.
