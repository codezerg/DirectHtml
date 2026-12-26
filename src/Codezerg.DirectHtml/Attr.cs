using System.Buffers;
using System.ComponentModel;

namespace Codezerg.DirectHtml;

/// <summary>
/// One attribute, made by a function such as <c>_class("card")</c>. It comes before the text, and several go in brackets:
/// <c>h.p(_class("note"), "Hi")</c>, <c>h.a([_href("/"), _class("nav")], "Home")</c>.
/// A struct, so a list of them stays on the stack. The default value means "no attribute" and writes nothing.
/// </summary>
public readonly struct Attr
{
    private static readonly SearchValues<char> NotInNames = SearchValues.Create(" \t\n\f\r\0\"'<>/=");

    // Written one after the other, so "data-" + "user-id" needs no new string.
    internal readonly string? Prefix;

    // Null: no attribute.
    internal readonly string? Name;

    // Null: a bare attribute, such as "disabled".
    internal readonly string? Value;

    internal Attr(string? prefix, string name, string? value)
    {
        Prefix = prefix;
        Name = name;
        Value = value;
    }

    /// <summary>
    /// htmx 4: children inherit this attribute. <c>_hx_target("#list").inherited()</c> gives <c>hx-target:inherited="#list"</c>.
    /// In htmx 2 attributes are inherited without it.
    /// </summary>
    public Attr inherited() => Modified(":inherited");

    /// <summary>
    /// htmx 4: adds to an inherited value instead of replacing it.
    /// <c>_hx_include("#extra").inherited().append()</c> gives <c>hx-include:inherited:append="#extra"</c>.
    /// </summary>
    public Attr append() => Modified(":append");

    /// <summary>Text isn't an attribute. This is here for its message, which says where the text goes.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("The text comes last, after the attributes: h.p(_class(\"x\"), \"text\"), or h.p([_class(\"x\"), _id(\"y\")], \"text\") for more than one. An attribute is a function: _href(\"/docs\").", error: true)]
    public static implicit operator Attr(string? text) => throw new NotSupportedException();

    /// <summary>The attribute as text, for debugging. It is not encoded.</summary>
    public override string ToString() => Name == null ? "" : Value == null ? Prefix + Name : $"{Prefix}{Name}=\"{Value}\"";

    private Attr Modified(string modifier)
    {
        if (Name == null)
            return default;
        if (Prefix == null)
            return new Attr(Name, modifier, Value);
        return new Attr(Prefix + Name, modifier, Value);
    }

    /// <summary>Names given as strings are checked, because a space or a quote in one would break out of it.</summary>
    internal static string CheckName(string name)
    {
        if (string.IsNullOrEmpty(name) || name.AsSpan().ContainsAny(NotInNames))
            throw new ArgumentException($"\"{name}\" can't be a name in HTML: it is empty, or has a space, a quote or one of < > / =.", nameof(name));
        return name;
    }
}
