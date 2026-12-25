// Spike 3: can text with tags inside be one line, h.p($"Hi {h.strong(name)}"), with nothing built and thrown away?
//   dotnet run -c Release
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Spike.Holes;
using static Spike.Holes.Attrs;

var h = new Html();
var name = "Bo & Co";
bool isNew = true;
var total = 1234.5m;

Show("a link in a sentence", () => h.p($"Read the {h.a("docs", _href("/docs"))}.", _class("lead")), "<p class=\"lead\">Read the <a href=\"/docs\">docs</a>.</p>");
Show("text is escaped", () => h.p($"Hi {name} <b>"), "<p>Hi Bo &amp; Co &lt;b&gt;</p>");
Show("nested holes", () => h.p($"a {h.strong($"b {h.a($"c {name}", _href("/x"))} d")} e"), "<p>a <strong>b <a href=\"/x\">c Bo &amp; Co</a> d</strong> e</p>");
Show("a condition", () => h.p($"Tea{(isNew ? h.strong(" new") : default)}{(!isNew ? h.strong(" old") : default)}"), "<p>Tea<strong> new</strong></p>");
Show("a void element", () => h.p($"Name {h.input(_name("n"))}"), "<p>Name <input name=\"n\"></p>");
Show("a component", () => h.p($"By {UserLink(h, name)}"), "<p>By <a href=\"/u\">Bo &amp; Co</a></p>");
Show("a format", () => h.p($"${total:0.00}"), "<p>$1234.50</p>");
Show("next to a block", () => { using (h.p(_class("x"))) h.strong($"n {1}"); }, "<p class=\"x\"><strong>n 1</strong></p>");
h.Clear(); await Async(h); Check("await in a hole and in a block", h.ToString(), "<p>x 7</p><p><strong>8</strong></p>");

// Allocations: the same line 1,000 times. The first rounds run code the JIT hasn't optimized yet, which boxes the number;
// the pause lets the optimized version take over.
for (int round = 0; round < 3; round++)
{
    Thread.Sleep(500);
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < 1000; i++) { h.Clear(); h.p($"#{i}: ${total:0.00}, see {h.a("docs", _href("/docs"))}.", _class("lead")); }
    Console.WriteLine($"allocated by 1,000 lines: {GC.GetAllocatedBytesForCurrentThread() - before} bytes");
}

// What must not compile.
Rejects("an element in an ordinary string", "string s = $\"see {h.a(\"docs\")}\";");
Rejects("an open element in a hole", "h.p($\"see {h.a()}\");");
Rejects("a forgotten h.", "p(\"text\");");
Rejects("keeping a Written across an await", "static async System.Threading.Tasks.Task M(Html h) { var w = h.p(\"x\"); await System.Threading.Tasks.Task.Yield(); h.p($\"{w}\"); }");
Accepts("a forgotten using", "h.p(_class(\"x\"));");
Accepts("await in an attribute", "static async System.Threading.Tasks.Task M(Html h) { h.p(\"x\", _class(await System.Threading.Tasks.Task.FromResult(\"c\")), _class(\"d\")); }");
Accepts("a spread attribute list", "static void M(Html h, params System.ReadOnlySpan<Attr> more) { h.p(\"x\", [_class(\"card\"), .. more]); }");
Accepts("an attribute array", "var set = new[] { _class(\"a\"), _href(\"b\") }; h.p(\"x\", set);");

static Html.Written UserLink(Html h, string name) => h.a(name, _href("/u"));

static async Task Async(Html h)
{
    h.p($"x {await Task.FromResult(7)}");
    using (h.p())
    {
        await Task.Yield();
        h.strong($"{await Task.FromResult(8)}");
    }
}

void Show(string what, Action write, string expected) { h.Clear(); write(); Check(what, h.ToString(), expected); }
static void Check(string what, string actual, string expected) => Console.WriteLine($"{(actual == expected ? "ok  " : "FAIL")} {what}: {actual}");
static void Rejects(string what, string code) { var e = Compile(code); Console.WriteLine($"{(e != null ? "ok  " : "FAIL")} doesn't compile: {what}: {e}"); }
static void Accepts(string what, string code) { var e = Compile(code); Console.WriteLine($"{(e == null ? "ok  " : "FAIL")} compiles: {what} {e}"); }

static string? Compile(string code)
{
    var tree = CSharpSyntaxTree.ParseText("using Spike.Holes; using static Spike.Holes.Attrs; var h = new Html(); " + code, new CSharpParseOptions(LanguageVersion.Preview));
    var refs = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(p => MetadataReference.CreateFromFile(p));
    var errors = CSharpCompilation.Create("x", [tree], refs).Emit(Stream.Null).Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
    return errors.Count == 0 ? null : string.Join("; ", errors.Select(d => d.Id + " " + d.GetMessage()));
}
