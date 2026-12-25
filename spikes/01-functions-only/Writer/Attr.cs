// Spike code (spikes/01-functions-only): only the attributes the benchmark page uses.
namespace Codezerg.DirectHtml;

/// <summary>
/// An attribute, passed after an element's text: <c>h.p("Hi", _class("note"))</c>.
/// A struct, so a list of them stays on the stack. The default value means "no attribute" and is skipped.
/// </summary>
public readonly struct Attr
{
    public readonly string Prefix;
    public readonly string Name;
    public readonly string Value;
    public readonly bool Bare;

    public Attr(string prefix, string name, string value, bool bare)
    {
        Prefix = prefix;
        Name = name;
        Value = value;
        Bare = bare;
    }
}

/// <summary>
/// Attribute functions. Add <c>using static Codezerg.DirectHtml.Attrs;</c>.
/// Rule: an attribute is its HTML name with <c>_</c> in front. A null value, or false for a flag, leaves it out.
/// </summary>
public static class Attrs
{
    static Attr A(string name, string value) => value == null ? default : new Attr(null, name, value, false);

    public static Attr _class(string v) => A("class", v);
    public static Attr _class(string v, bool when) => when ? A("class", v) : default;
    public static Attr _id(string v) => A("id", v);
    public static Attr _lang(string v) => A("lang", v);
    public static Attr _charset(string v) => A("charset", v);
    public static Attr _name(string v) => A("name", v);
    public static Attr _content(string v) => A("content", v);
    public static Attr _rel(string v) => A("rel", v);
    public static Attr _href(string v) => A("href", v);
    public static Attr _src(string v) => A("src", v);
    public static Attr _datetime(string v) => A("datetime", v);
    public static Attr _hx_post(string v) => A("hx-post", v);
    public static Attr _hx_target(string v) => A("hx-target", v);
    public static Attr _hx_swap(string v) => A("hx-swap", v);
    public static Attr _disabled(bool on = true) => on ? new Attr(null, "disabled", null, true) : default;
    public static Attr _aria(string name, string v) => v == null ? default : new Attr("aria-", name, v, false);
}
