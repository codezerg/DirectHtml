using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace Codezerg.DirectHtml;

/// <summary>
/// Writes HTML. Each call writes its element as it runs, and nothing else is kept:
/// <code>
/// using (h.article(_class("card")))                         // &lt;article class="card"&gt;, closed at the end of the block
/// {
///     h.h2(order.Customer);                                 // &lt;h2&gt;Ann&lt;/h2&gt;
///     h.p(_class("total"), $"Total: {h.strong(total)}");    // &lt;p class="total"&gt;Total: &lt;strong&gt;$5&lt;/strong&gt;&lt;/p&gt;
/// }
/// h.markup($"&lt;p class='note'&gt;Hi {name}&lt;/p&gt;");              // the same, written as HTML
/// </code>
/// An element with text is complete. An element without text is open, and goes in a <c>using</c>.
/// Attributes come before the text, as in HTML; add <c>using static Codezerg.DirectHtml.Attrs;</c> for them.
/// </summary>
public sealed partial class Html : IDisposable
{
    private static readonly SearchValues<char> SpecialInText = SearchValues.Create("&<>");
    private static readonly SearchValues<char> SpecialInAttribute = SearchValues.Create("&<>\"");
    private static readonly SearchValues<char> SpecialInMarkup = SearchValues.Create("&<>\"'");
    private static readonly SearchValues<char> SpecialInComment = SearchValues.Create("<");

    // The open elements, outermost first. IsText: its text is a $"..." that is being written.
    private (string Name, bool IsText)[] _open = new (string, bool)[16];
    private int _depth;

    // The first element found still open when the block around it closed. It is thrown when the page ends, not right there:
    // that block may be closing because of an exception, and throwing would hide it.
    private InvalidOperationException? _mistake;

    // Where the text of a <pre> or <textarea> starts, right after its start tag. See KeepLineBreak.
    private long _verbatimStart = -1;

    // Rendering

    /// <summary>Runs a page and returns its HTML: <c>Html.Render(h => Home(h, products))</c>.</summary>
    public static string Render(Action<Html> page)
    {
        using var h = new Html();
        page(h);
        h.CheckClosed();
        return h.ToString();
    }

    /// <summary>
    /// Runs a page and writes its HTML to a file or any other <see cref="TextWriter"/> as it goes, so a long page never sits in
    /// memory. A page that fails has then been written in part; if that matters, render it to a string first.
    /// </summary>
    public static void Render(TextWriter output, Action<Html> page)
    {
        using var h = new Html(output);
        page(h);
        h.CheckClosed();
        h.Flush();
    }

    /// <summary>
    /// Runs a page and writes its HTML as UTF-8 to a file, a <c>GZipStream</c> or any other <see cref="Stream"/> as it goes, so a
    /// long page never sits in memory. The stream stays open.
    /// </summary>
    public static void Render(Stream output, Action<Html> page)
    {
        using var h = new Html(output);
        page(h);
        h.CheckClosed();
        h.Flush();
    }

    /// <summary>Runs a page that awaits, and returns its HTML: <c>await Html.RenderAsync(async h => ...)</c>.</summary>
    public static async Task<string> RenderAsync(Func<Html, Task> page)
    {
        using var h = new Html();
        await page(h).ConfigureAwait(false);
        h.CheckClosed();
        return h.ToString();
    }

    /// <summary>Runs a page that awaits, and writes its HTML to a file or any other <see cref="TextWriter"/> as it goes.</summary>
    public static async Task RenderAsync(TextWriter output, Func<Html, Task> page)
    {
        using var h = new Html(output);
        await page(h).ConfigureAwait(false);
        h.CheckClosed();
        await h.FlushAsync().ConfigureAwait(false);
    }

    /// <summary>Runs a page that awaits, and writes its HTML as UTF-8 to a file or any other <see cref="Stream"/> as it goes.</summary>
    public static async Task RenderAsync(Stream output, Func<Html, Task> page, CancellationToken cancellationToken = default)
    {
        using var h = new Html(output, cancellationToken: cancellationToken);
        await page(h).ConfigureAwait(false);
        h.CheckClosed();
        await h.FlushAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Like <see cref="Render(Action{Html})"/>, with line breaks and indentation, for reading in a console or a test.
    /// Breaks are added only between block elements, where browsers ignore them.
    /// </summary>
    public static string RenderIndented(Action<Html> page)
    {
        using var h = new Html(indented: true);
        page(h);
        h.CheckClosed();
        return h.ToString();
    }

    // Without these, an async page would compile as "async void" and return before it had finished.

    /// <summary>An async page needs <see cref="RenderAsync(Func{Html, Task})"/>.</summary>
    [Obsolete("This page is async. Write: await Html.RenderAsync(...)", error: true)]
    public static string Render(Func<Html, Task> page) => throw new NotSupportedException();

    /// <summary>An async page needs <see cref="RenderAsync(TextWriter, Func{Html, Task})"/>.</summary>
    [Obsolete("This page is async. Write: await Html.RenderAsync(...)", error: true)]
    public static void Render(TextWriter output, Func<Html, Task> page) => throw new NotSupportedException();

    /// <summary>An async page needs <see cref="RenderAsync(Stream, Func{Html, Task}, CancellationToken)"/>.</summary>
    [Obsolete("This page is async. Write: await Html.RenderAsync(...)", error: true)]
    public static void Render(Stream output, Func<Html, Task> page) => throw new NotSupportedException();

    /// <summary>An async page needs <see cref="RenderAsync(Func{Html, Task})"/>.</summary>
    [Obsolete("This page is async, and RenderIndented can't wait for it. Write: await Html.RenderAsync(...)", error: true)]
    public static string RenderIndented(Func<Html, Task> page) => throw new NotSupportedException();

    /// <summary>
    /// Throws if an element is still open, and names it. Render and <c>Results.Html</c> call it when the page ends;
    /// call it yourself only when you create the writer yourself.
    /// </summary>
    public void CheckClosed()
    {
        ThrowMistake();
        if (_depth > 0)
            CloseDownTo(0);
        ThrowMistake();
    }

    // Text and raw HTML

    /// <summary>
    /// Text, encoded: <c>h.text("Fish &amp; chips")</c>. An element takes its text directly, so you need this only
    /// between other elements in a <c>using</c> block.
    /// </summary>
    public Written text(string? text) => this.text(text.AsSpan());

    /// <summary>Text, encoded, from part of a string.</summary>
    public Written text(ReadOnlySpan<char> text)
    {
        KeepLineBreak(text);
        AppendEscaped(text, SpecialInText);
        _last = Last.Text;
        return default;
    }

    /// <summary>Text with values and elements in the holes: <c>h.text($"Read the {h.a(_href("/docs"), "docs")}.")</c>.</summary>
    public Written text([InterpolatedStringHandlerArgument("")] Content text) => default;   // the holes have already written it

    /// <summary>HTML written as it is, not encoded. Only for HTML you trust: an SVG icon, Markdown output, a cached fragment.</summary>
    public Written raw(string? html) => raw(html.AsSpan());

    /// <summary>HTML written as it is, not encoded. Only for HTML you trust.</summary>
    public Written raw(ReadOnlySpan<char> html)
    {
        KeepLineBreak(html);
        Append(html);
        _last = Last.Text;
        return default;
    }

    /// <summary>Values in the holes of raw HTML would not be encoded, so this doesn't compile.</summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [Obsolete("raw doesn't encode the values in the holes. Write h.markup($\"...\"), which does. If you trust the values: h.raw((string)$\"...\").", error: true)]
    public Written raw([InterpolatedStringHandlerArgument("")] Content html) => throw new NotSupportedException();

    /// <summary>An HTML comment: <c>&lt;!-- text --&gt;</c>. Everyone who views the source can read it.</summary>
    public Written comment(string? text)
    {
        if (_indented)
            BreakBeforeStartTag("!--");
        Append("<!-- ");
        // "--" could end the comment, so each dash after a dash gets a space in front. "<" is encoded, because inside a
        // <noscript> browsers see no comment, only text up to "</noscript>".
        var rest = text.AsSpan();
        int i;
        while ((i = rest.IndexOf("--")) >= 0)
        {
            AppendEscaped(rest[..(i + 1)], SpecialInComment);
            Append(' ');
            rest = rest[(i + 1)..];
        }
        AppendEscaped(rest, SpecialInComment);
        Append(" -->");
        _last = After("!--");
        return default;
    }

    /// <summary>
    /// Calls a function for each item. A <c>foreach</c> does the same between statements; this one fits in a hole:
    /// <c>h.markup($"&lt;ul&gt;{h.each(users, user => h.li(user.Name))}&lt;/ul&gt;")</c>.
    /// </summary>
    public Written each<T>(IEnumerable<T> items, Action<T> part)
    {
        // By their own types, a list and an array need no enumerator object.
        if (items is List<T> list)
            foreach (var item in list) part(item);
        else if (items is T[] array)
            foreach (var item in array) part(item);
        else
            foreach (var item in items) part(item);
        return default;
    }

    // Any element by name

    /// <summary>
    /// Any element by name, complete with its text: <c>h.tag("sl-badge", "New")</c>.
    /// Also for a name you work out: <c>h.tag($"h{level}", "Title")</c>.
    /// </summary>
    public Written tag(string name, string? text) => Element(CheckTagName(name), default, text);

    /// <summary>Any element by name, complete with an attribute and its text: <c>h.tag("sl-button", _attr("variant", "primary"), "Save")</c>.</summary>
    public Written tag(string name, Attr attr, string? text) => Element(CheckTagName(name), new(in attr), text);

    /// <summary>Any element by name, complete with its attributes and its text.</summary>
    public Written tag(string name, scoped ReadOnlySpan<Attr> attrs, string? text) => Element(CheckTagName(name), attrs, text);

    /// <summary>Any element by name, complete with its text, with values and elements in the holes.</summary>
    public Written tag(string name, [InterpolatedStringHandlerArgument("", "name")] Content text) => text.End();

    /// <summary>Any element by name, complete with an attribute and its text, with values and elements in the holes.</summary>
    public Written tag(string name, Attr attr, [InterpolatedStringHandlerArgument("", "name", "attr")] Content text) => text.End();

    /// <summary>Any element by name, complete with its attributes and its text, with values and elements in the holes.</summary>
    public Written tag(string name, scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "name", "attrs")] Content text) => text.End();

    /// <summary>Opens any element by name, for a <c>using</c> block: <c>using (h.tag("sl-card")) { ... }</c>.</summary>
    public Tag tag(string name, params ReadOnlySpan<Attr> attrs) => Open(CheckTagName(name), attrs);

    private static string CheckTagName(string name)
    {
        Attr.CheckName(name);
        if (!char.IsAsciiLetter(name[0]))
            throw new ArgumentException($"\"{name}\" can't be an element: the name must start with a letter.", nameof(name));
        if (Rules.HasItsOwnFunction.Contains(name))
            throw new ArgumentException($"<{name}> follows its own rules. Write h.{name.ToLowerInvariant()}(...).", nameof(name));
        return name;
    }

    // Elements: every function in Html.Elements.cs is one of these

    /// <summary>
    /// What a complete element returns, so that it can go in a hole: <c>h.p($"Hi {h.strong(name)}")</c>. It holds nothing:
    /// the element has already been written, exactly where the hole is.
    /// <c>default</c> writes nothing, which makes a condition: <c>{(isNew ? h.strong("New") : default)}</c>.
    /// </summary>
    /// <remarks>It is a ref struct so that an element in an ordinary string, <c>string s = $"{h.b("x")}"</c>, doesn't compile.</remarks>
    public readonly ref struct Written
    {
    }

    /// <summary>
    /// An open element. Put it in a <c>using</c>, and the end of the block writes the end tag.
    /// <c>default</c> writes nothing, which makes an optional wrapper: <c>using (url != null ? h.a(_href(url)) : default)</c>.
    /// </summary>
    public readonly struct Tag : IDisposable
    {
        private readonly Html? _h;
        private readonly int _depth;

        internal Tag(Html h, int depth)
        {
            _h = h;
            _depth = depth;
        }

        /// <summary>Writes the end tag. Throws if an element inside is still open.</summary>
        public void Dispose() => _h?.Close(_depth);
    }

    private Tag Open(string name, scoped ReadOnlySpan<Attr> attrs)
    {
        StartTag(name, attrs);
        if (_indented)
            _last = Rules.IsInline(name) ? Last.Text : Last.BlockStart;
        return new Tag(this, Push(name, isText: false));
    }

    // <pre>, whose text can start with a line break.
    private Tag OpenVerbatim(string name, scoped ReadOnlySpan<Attr> attrs)
    {
        var tag = Open(name, attrs);
        _verbatimStart = Position;
        return tag;
    }

    private int Push(string name, bool isText)
    {
        if (_depth == _open.Length)
            Array.Resize(ref _open, _depth * 2);
        _open[_depth++] = (name, isText);
        return _depth;
    }

    private void Close(int depth)
    {
        if (_depth != depth)
            CloseDownTo(depth);
        var name = _open[--_depth].Name;
        if (_indented)
            BreakBeforeEndTag(name);
        EndTag(name);
        if (_indented && Rules.IsInvisible(name))
            _last = Last.Text;
    }

    private Written Element(string name, scoped ReadOnlySpan<Attr> attrs, string? text)
    {
        StartTag(name, attrs);
        AppendEscaped(text, SpecialInText);
        EndTag(name);
        return default;
    }

    // Elements that never have content: <br>, <img>.
    private Written Void(string name, scoped ReadOnlySpan<Attr> attrs)
    {
        StartTag(name, attrs);
        if (_indented)
            _last = After(name);
        return default;
    }

    private Written Verbatim(string name, scoped ReadOnlySpan<Attr> attrs, string? text)
    {
        StartTag(name, attrs);
        _verbatimStart = Position;
        KeepLineBreak(text);
        AppendEscaped(text, SpecialInText);
        EndTag(name);
        return default;
    }

    // Browsers drop one line break right after <pre> and <textarea>. If the text starts with one, a second keeps the text as it is.
    private void KeepLineBreak(scoped ReadOnlySpan<char> text)
    {
        if (Position == _verbatimStart && text is ['\n' or '\r', ..])
            Append('\n');
    }

    // Browsers don't decode entities in <script> and <style>, so code is written as it is, except for what could end
    // the element early: "</script" becomes "<\/script", and "<!--" in a script becomes "<\u0021--". Inside a JavaScript
    // or JSON string, which is where they turn up, both still mean the same.
    private Written Code(string name, scoped ReadOnlySpan<Attr> attrs, string? code)
    {
        StartTag(name, attrs);
        var rest = code.AsSpan();
        int i;
        while ((i = rest.IndexOf('<')) >= 0)
        {
            Append(rest[..(i + 1)]);
            rest = rest[(i + 1)..];
            if (rest is ['/', ..] && rest[1..].StartsWith(name, StringComparison.OrdinalIgnoreCase))
            {
                Append('\\');
            }
            else if (name == "script" && rest.StartsWith("!--"))
            {
                Append("\\u0021");
                rest = rest[1..];
            }
        }
        Append(rest);
        EndTag(name);
        return default;
    }

    private void StartTag(string name, scoped ReadOnlySpan<Attr> attrs)
    {
        if (_indented)
            BreakBeforeStartTag(name);

        var start = Reserve(name.Length + 1);
        start[0] = '<';
        name.CopyTo(start[1..]);
        Attributes(attrs);
        Append('>');
    }

    // Each with a space in front.
    private void Attributes(scoped ReadOnlySpan<Attr> attrs)
    {
        bool classWritten = false;
        for (int i = 0; i < attrs.Length; i++)
        {
            ref readonly var attr = ref attrs[i];
            if (attr.Name == null)
                continue;

            if (attr.Name == "class" && attr.Prefix == null)
            {
                if (!classWritten)
                    Classes(attrs[i..]);
                classWritten = true;
                continue;
            }

            Append(' ');
            if (attr.Prefix != null)
                Append(attr.Prefix);
            if (attr.Value == null)
            {
                Append(attr.Name);
                continue;
            }
            var assignment = Reserve(attr.Name.Length + 2);
            attr.Name.CopyTo(assignment);
            assignment[^2] = '=';
            assignment[^1] = '"';
            AppendEscaped(attr.Value, SpecialInAttribute);
            Append('"');
        }
    }

    // Several _class on one element add up: class="btn active".
    private void Classes(scoped ReadOnlySpan<Attr> attrs)
    {
        Append(" class=\"");
        bool first = true;
        foreach (ref readonly var attr in attrs)
        {
            if (attr.Name != "class" || attr.Prefix != null || string.IsNullOrEmpty(attr.Value))
                continue;
            if (!first)
                Append(' ');
            AppendEscaped(attr.Value, SpecialInAttribute);
            first = false;
        }
        Append('"');
    }

    private void EndTag(string name)
    {
        var end = Reserve(name.Length + 3);
        end[0] = '<';
        end[1] = '/';
        name.CopyTo(end[2..]);
        end[^1] = '>';
        if (_indented)
            _last = After(name);
    }

    // Mistakes

    // Elements inside this one are still open. Those whose text is a $"..." were left by an exception in a hole, which the page
    // caught, so they are closed here. The others are a forgotten using.
    private void CloseDownTo(int depth)
    {
        if (_depth < depth)
            throw new InvalidOperationException("This element was already closed. Its Tag was disposed twice, or after the element around it.");

        for (int i = depth; i < _depth && _mistake == null; i++)
            if (!_open[i].IsText)
                // Keeps the stack trace of this place, so the error still shows which block it was.
                _mistake = (InvalidOperationException)ExceptionDispatchInfo.SetCurrentStackTrace(StillOpen(_open[i].Name, depth == 0 ? null : _open[depth - 1].Name));

        while (_depth > depth)
            EndTag(_open[--_depth].Name);
    }

    private void ThrowMistake()
    {
        if (_mistake != null)
            ExceptionDispatchInfo.Throw(_mistake);
    }

    private static InvalidOperationException StillOpen(string name, string? inside)
    {
        string call = name.Contains('-') ? $"h.tag(\"{name}\", " : $"h.{name}(";
        return new InvalidOperationException(
            $"<{name}> is still open at the end of {(inside == null ? "the page" : $"<{inside}>")}. " +
            $"An element without text needs a using: using ({call}...)) {{ ... }}." +
            (name is "html" or "head" ? "" : $" For an empty element, give it an empty text: {call}..., \"\")."));
    }
}
