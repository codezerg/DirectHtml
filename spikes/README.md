# Spikes

| Spike | Status | Question |
|---|---|---|
| [01-functions-only](01-functions-only/RESULTS.md) | done | Can HTML be written with functions only, no objects, and how fast is it next to FluentHtml and a hand-written `StringBuilder`? Can it be used alongside FluentHtml? |
| [02-output](02-output/RESULTS.md) | done | Write to a `TextWriter`, to one char buffer, or to UTF-8 bytes? |
| [03-holes](03-holes/RESULTS.md) | done | Can text with tags inside be one line, `h.p($"Hi {h.strong(name)}")`? What can the compiler catch? |

The spikes don't use the library in `src/`: each keeps its own small writer, so its numbers can still be reproduced.
