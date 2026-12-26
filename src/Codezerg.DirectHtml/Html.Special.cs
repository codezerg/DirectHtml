using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Codezerg.DirectHtml;

// The elements that follow their own rules. All the others are in Html.Elements.cs.
public sealed partial class Html
{
    /// <summary>Opens <c>&lt;html&gt;</c>, for a <c>using</c> block: the page. Writes &lt;!DOCTYPE html&gt; in front of it.</summary>
    public Tag html(params ReadOnlySpan<Attr> attrs)
    {
        Append("<!DOCTYPE html>\n");
        return Open("html", attrs);
    }

    /// <summary>Opens <c>&lt;head&gt;</c>, for a <c>using</c> block: what the page needs but doesn't show: title, styles, scripts.</summary>
    public Tag head(params ReadOnlySpan<Attr> attrs) => Open("head", attrs);

    /// <summary><c>&lt;style&gt;</c>: CSS, written as it is, not encoded. Never put user input in it.</summary>
    public Written style(string? css) => Code("style", default, css);
    /// <summary><c>&lt;style&gt;</c> with an attribute: CSS, written as it is, not encoded. Never put user input in it.</summary>
    public Written style(Attr attr, string? css) => Code("style", new(in attr), css);
    /// <summary><c>&lt;style&gt;</c> with attributes: CSS, written as it is, not encoded. Never put user input in it.</summary>
    public Written style(scoped ReadOnlySpan<Attr> attrs, string? css) => Code("style", attrs, css);

    /// <summary><c>&lt;script&gt;</c>: JavaScript, or data such as JSON, written as it is, not encoded. Never put user input in it.</summary>
    public Written script(string? code) => Code("script", default, code);
    /// <summary><c>&lt;script&gt;</c> with an attribute: <c>h.script(_type("application/json"), JsonSerializer.Serialize(data))</c>. Not encoded.</summary>
    public Written script(Attr attr, string? code) => Code("script", new(in attr), code);
    /// <summary><c>&lt;script&gt;</c> with attributes: JavaScript or data, written as it is, not encoded. Never put user input in it.</summary>
    public Written script(scoped ReadOnlySpan<Attr> attrs, string? code) => Code("script", attrs, code);
    /// <summary><c>&lt;script&gt;</c> from a file: <c>h.script(_src("/app.js"))</c>.</summary>
    public Written script(params ReadOnlySpan<Attr> attrs) => Code("script", attrs, null);

    // Values in the holes of code can't be encoded, so these don't compile.

    private const string InCode = "Values in code are not encoded, so one could add code of its own. Pass data as JSON or in a data- attribute. If you trust the values: ";

    /// <summary>Values in the holes of code can't be encoded, so this doesn't compile.</summary>
    [EditorBrowsable(EditorBrowsableState.Never), Obsolete(InCode + "h.style((string)$\"...\").", error: true)]
    public Written style([InterpolatedStringHandlerArgument("")] Content css) => throw new NotSupportedException();
    /// <summary>Values in the holes of code can't be encoded, so this doesn't compile.</summary>
    [EditorBrowsable(EditorBrowsableState.Never), Obsolete(InCode + "h.style(attributes, (string)$\"...\").", error: true)]
    public Written style(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("")] Content css) => throw new NotSupportedException();
    /// <summary>Values in the holes of code can't be encoded, so this doesn't compile.</summary>
    [EditorBrowsable(EditorBrowsableState.Never), Obsolete(InCode + "h.style(attribute, (string)$\"...\").", error: true)]
    public Written style(Attr attr, [InterpolatedStringHandlerArgument("")] Content css) => throw new NotSupportedException();
    /// <summary>Values in the holes of code can't be encoded, so this doesn't compile.</summary>
    [EditorBrowsable(EditorBrowsableState.Never), Obsolete(InCode + "h.script((string)$\"...\").", error: true)]
    public Written script([InterpolatedStringHandlerArgument("")] Content code) => throw new NotSupportedException();
    /// <summary>Values in the holes of code can't be encoded, so this doesn't compile.</summary>
    [EditorBrowsable(EditorBrowsableState.Never), Obsolete(InCode + "h.script(attributes, (string)$\"...\").", error: true)]
    public Written script(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("")] Content code) => throw new NotSupportedException();
    /// <summary>Values in the holes of code can't be encoded, so this doesn't compile.</summary>
    [EditorBrowsable(EditorBrowsableState.Never), Obsolete(InCode + "h.script(attribute, (string)$\"...\").", error: true)]
    public Written script(Attr attr, [InterpolatedStringHandlerArgument("")] Content code) => throw new NotSupportedException();
}
