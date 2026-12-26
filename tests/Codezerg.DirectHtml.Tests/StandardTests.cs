using System.Reflection;

namespace Codezerg.DirectHtml.Tests;

// Nothing from the HTML Standard is missing, and every function writes the name it has.
public class StandardTests
{
    private static readonly Dictionary<string, string[]> Standard = Read();

    // Every function that isn't an element.
    private static readonly string[] Helpers = ["text", "raw", "comment", "tag", "markup", "each"];

    private static readonly string[] VoidElements = ["area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "source", "track", "wbr"];

    private static ILookup<string, MethodInfo> Elements { get; } = typeof(Html)
        .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
        .Where(m => char.IsLower(m.Name[0]) && !m.IsSpecialName && !Helpers.Contains(m.Name)).ToLookup(m => m.Name);

    [Fact]
    public void Every_element_is_there_and_no_other() =>
        Assert.Equal(Standard["elements"].Order(), Elements.Select(e => e.Key).Order());

    [Fact]
    public void Every_element_has_the_overloads_its_kind_needs()
    {
        foreach (var element in Elements)
        {
            // Each kind of text, by itself, after an attribute and after several. And without text: open (Tag) or complete (Written).
            static string Kind(Type type) => type == typeof(string) ? "text" : type == typeof(Attr) ? "attr" : type.Name.StartsWith("ReadOnlySpan") ? "attrs" : "holes";
            var shape = string.Join(" ", element.Where(m => m.GetCustomAttribute<ObsoleteAttribute>() == null)
                .Select(m => string.Join("+", m.GetParameters().Select(p => Kind(p.ParameterType))) is var kinds && kinds == "attrs" ? m.ReturnType.Name : kinds).Order());
            const string Text = "attr+text attrs+text text", Holes = "attr+holes attr+text attrs+holes attrs+text holes text";
            var expected = element.Key switch
            {
                "html" or "head" => "Tag",
                "title" => Holes,
                "textarea" => Holes + " Written",
                "script" => Text + " Written",
                "style" => Text,
                "iframe" or "selectedcontent" => "Written",
                var name when VoidElements.Contains(name) => "Written",
                _ => "attr+holes attr+text attrs+holes attrs+text holes Tag text",
            };
            Assert.Equal($"{element.Key}: {expected}", $"{element.Key}: {shape}");
        }
    }

    [Fact]
    public void Every_attribute_is_there()
    {
        var ours = typeof(Attrs).GetMethods(BindingFlags.Public | BindingFlags.Static).Where(m => m.GetParameters()[0].Name != "name").Select(m => m.Name).ToHashSet();
        var missing = Standard["attributes"].Concat(Standard["events"]).Where(name => !ours.Contains("_" + name.Replace('-', '_')));
        Assert.Equal(["data"], missing);     // <object data>: _data("x", ...) is data-x, so it's _attr("data", url)
    }

    [Fact]
    public void Every_attribute_writes_the_name_it_has_and_null_and_false_leave_it_out()
    {
        foreach (var method in typeof(Attrs).GetMethods(BindingFlags.Public | BindingFlags.Static).Where(m => m.GetParameters().Length == 1 && m.Name != "_attr"))
        {
            var name = method.Name[1..].Replace('_', '-');
            var parameter = method.GetParameters()[0].ParameterType;
            if (parameter.IsByRef) continue;       // $"...", which reflection can't pass
            var type = Nullable.GetUnderlyingType(parameter) ?? parameter;
            Attr Call(object? value) => (Attr)method.Invoke(null, [value])!;

            if (type == typeof(string))
            {
                Assert.Equal($"{name}=\"v\"", Call("v").ToString());
                Assert.Equal("", Call(null).ToString());
            }
            else if (type == typeof(bool))
            {
                bool flag = Call(true).ToString() == name;
                Assert.Equal(flag ? name : $"{name}=\"true\"", Call(true).ToString());
                Assert.Equal(flag ? "" : $"{name}=\"false\"", Call(false).ToString());
                if (Standard["boolean attributes"].Contains(name)) Assert.True(flag, name);
            }
            else if (type == typeof(HxSwap)) Assert.Equal($"{name}=\"none\"", Call(HxSwap.none).ToString());
            else
            {
                Assert.Equal($"{name}=\"5\"", Call(type == typeof(char) ? '5' : Convert.ChangeType(5, type)).ToString());
                Assert.Equal("", Call(null).ToString());
            }
        }
    }

    // Without it, $"..." would go to the string version and follow the visitor's language: "width: 12,5%".
    [Fact]
    public void Every_attribute_that_takes_text_takes_values_too()
    {
        var all = typeof(Attrs).GetMethods(BindingFlags.Public | BindingFlags.Static).ToLookup(m => m.Name + "(" + string.Join(", ", m.GetParameters().Select(p => p.ParameterType.Name)) + ")");
        // The last string is the value; in _attr, _data, _aria, _hx_on and _hx_status a name comes first.
        var text = typeof(Attrs).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(m => m.GetParameters() is var p && p.LastOrDefault(x => x.Name != "on") is { Name: "value" or "script" } last && last.ParameterType == typeof(string)).ToList();
        Assert.True(text.Count > 250);
        Assert.All(text, m =>
        {
            var types = m.GetParameters().Select(p => p.Name is "value" or "script" ? "AttrText&" : p.ParameterType.Name);
            var values = Assert.Single(all[m.Name + "(" + string.Join(", ", types) + ")"]);
            Assert.Equal(Priority(m), Priority(values));
        });
        static int Priority(MethodInfo m) => m.GetCustomAttribute<System.Runtime.CompilerServices.OverloadResolutionPriorityAttribute>()?.Priority ?? 0;
    }

    [Fact]
    public void Boolean_attributes_are_flags() =>
        Assert.All(Standard["boolean attributes"], name => Assert.NotNull(typeof(Attrs).GetMethod("_" + name, [typeof(bool)])));

    // The functions take a span, which reflection can't pass, so a small program that calls them all is compiled and run.
    [Fact]
    public void Every_element_writes_the_name_it_has()
    {
        var names = Elements.Select(e => e.Key).Where(n => n is not ("html" or "head")).ToList();
        string At(string n) => n is "base" or "object" or "var" ? "@" + n : n;
        var calls = names.Select(n => VoidElements.Contains(n) || n is "iframe" or "selectedcontent"
            ? $"h.{At(n)}(_id(\"i\"));"
            : $"h.{At(n)}(_id(\"i\"), \"t\");" + (n is "script" or "style" ? "" : $"h.{At(n)}([_id(\"i\"), _lang(\"x\")], $\"{{1}}\"); h.{At(n)}($\"{{2}}\");") + (n is "script" or "style" or "title" or "textarea" ? "" : $"using (h.{At(n)}(_id(\"i\"))) h.text(\"o\");"));
        var expected = names.Select(n => VoidElements.Contains(n) ? $"<{n} id=\"i\">" : n is "iframe" or "selectedcontent" ? $"<{n} id=\"i\"></{n}>"
            : $"<{n} id=\"i\">t</{n}>" + (n is "script" or "style" ? "" : $"<{n} id=\"i\" lang=\"x\">1</{n}><{n}>2</{n}>") + (n is "script" or "style" or "title" or "textarea" ? "" : $"<{n} id=\"i\">o</{n}>"));

        var code = "using Codezerg.DirectHtml; using static Codezerg.DirectHtml.Attrs; public static class All { public static string Run() => Html.Render(h => { " + string.Join("\n", calls) + " }); }";
        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Append(typeof(Html).Assembly.Location).Distinct()
            .Select(p => Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(p));
        using var image = new MemoryStream();
        var result = Microsoft.CodeAnalysis.CSharp.CSharpCompilation.Create("all", [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(code)], references,
            new(Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary)).Emit(image);
        Assert.True(result.Success, string.Join("\n", result.Diagnostics));

        Assert.Equal(string.Concat(expected), Assembly.Load(image.ToArray()).GetType("All")!.GetMethod("Run")!.Invoke(null, null));
    }

    private static Dictionary<string, string[]> Read()
    {
        using var reader = new StreamReader(typeof(StandardTests).Assembly.GetManifestResourceStream("Codezerg.DirectHtml.Tests.HtmlStandard.txt")!);
        return reader.ReadToEnd().ReplaceLineEndings("\n").Split('\n').Where(l => !l.StartsWith('#')).Aggregate(new List<List<string>> { new() }, (parts, line) =>
        {
            if (line.Length == 0) parts.Add([]); else parts[^1].Add(line);
            return parts;
        }).Where(p => p.Count > 0).ToDictionary(p => p[0], p => p.Skip(1).ToArray());
    }
}
