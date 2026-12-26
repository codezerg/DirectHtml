using System.Buffers;
using System.IO.Pipelines;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text;

namespace Codezerg.DirectHtml;

/// <summary>
/// Writes HTML. Each call writes its element as it runs, and nothing else is kept:
/// <code>
/// using (h.article(_class("card")))          // &lt;article class="card"&gt;, closed at the end of the block
/// {
///     h.h2(order.Customer);                  // &lt;h2&gt;Ann&lt;/h2&gt;
///     h.p($"Total: {h.strong(total)}");      // &lt;p&gt;Total: &lt;strong&gt;$5&lt;/strong&gt;&lt;/p&gt;
/// }
/// </code>
/// An element with text is complete. An element without text is open, and goes in a <c>using</c>.
/// Attributes come last; add <c>using static Codezerg.DirectHtml.Attrs;</c> for them.
/// </summary>
public sealed partial class Html : IDisposable
{
    private static readonly SearchValues<char> SpecialInText = SearchValues.Create("&<>");
    private static readonly SearchValues<char> SpecialInAttribute = SearchValues.Create("&<>\"");
    private static readonly SearchValues<char> SpecialInComment = SearchValues.Create("<");

    private readonly TextWriter? _textWriter;
    private readonly PipeWriter? _pipeWriter;
    private readonly Stream? _stream;
    private readonly CancellationToken _cancellationToken;

    // The page so far, or since the last flush.
    private char[] _buffer = ArrayPool<char>.Shared.Rent(16 * 1024);
    private int _length;
    private long _flushed;

    // The size the buffer keeps to: when it's full, what is finished is written to the stream, or kept as UTF-8 for a response.
    // 0 for a buffer that grows with the page.
    private readonly int _bufferSize;

    // For a response: the parts of a long page that are finished, as UTF-8, waiting for FlushAsync.
    private Queue<ArraySegment<byte>>? _parts;

    // How many $"..." are being written, one inside the other, and where the outermost starts. From there on the page can
    // still move, because a start tag is to come in front.
    private int _openTexts;
    private long _firstOpenText;
    private int _firstOpenTextDepth;

    // The open elements, outermost first.
    private string[] _open = new string[16];
    private int _depth;

    // The first element found still open when the block around it closed. It is thrown when the page ends, not right there:
    // that block may be closing because of an exception, and throwing would hide it.
    private InvalidOperationException? _mistake;

    /// <summary>A writer that keeps the page in memory. <see cref="ToString"/> gives it.</summary>
    public Html()
    {
    }

    /// <summary>A writer for a file or any other <see cref="TextWriter"/>. Nothing is sent until <see cref="Flush"/> or <see cref="FlushAsync"/>.</summary>
    public Html(TextWriter output) => _textWriter = output ?? throw new ArgumentNullException(nameof(output));

    /// <summary>
    /// A writer that sends UTF-8, such as to <c>HttpResponse.BodyWriter</c>. Nothing is sent until <see cref="FlushAsync"/>.
    /// Once <paramref name="cancellationToken"/> is cancelled, <see cref="FlushAsync"/> throws, so a long page stops.
    /// </summary>
    public Html(PipeWriter output, CancellationToken cancellationToken = default)
    {
        _pipeWriter = output ?? throw new ArgumentNullException(nameof(output));
        _cancellationToken = cancellationToken;
        _bufferSize = _buffer.Length;
    }

    /// <summary>
    /// A writer that sends UTF-8 to a file, a <c>GZipStream</c> or any other <see cref="Stream"/>. Nothing is sent until
    /// <see cref="Flush"/> or <see cref="FlushAsync"/>, and the stream stays open: closing it is up to you.
    /// Once <paramref name="cancellationToken"/> is cancelled, both throw, so a long page stops.
    /// </summary>
    public Html(Stream output, CancellationToken cancellationToken = default)
    {
        _stream = output ?? throw new ArgumentNullException(nameof(output));
        _cancellationToken = cancellationToken;
    }

    /// <summary>
    /// A writer that keeps at most about <paramref name="bufferSize"/> characters of the page in memory. When they are full, they
    /// are written to the stream, and the page goes on: <c>new Html(file, bufferSize: 4096)</c>. The buffer grows only for a single
    /// text or <c>$"..."</c> that is longer, and then goes back to its size. End with <see cref="Flush"/> or <see cref="FlushAsync"/> as always.
    /// </summary>
    /// <remarks>
    /// A page that fails midway has then already been sent in part. A full buffer is written without <c>await</c>, which ASP.NET Core
    /// refuses for a response: there, call <see cref="FlushAsync"/> before the buffer is full, or use <c>Results.Html</c>.
    /// </remarks>
    public Html(Stream output, int bufferSize, CancellationToken cancellationToken = default) : this(output, cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bufferSize);
        ArrayPool<char>.Shared.Return(_buffer);
        _buffer = ArrayPool<char>.Shared.Rent(bufferSize);
        _bufferSize = _buffer.Length;       // the pool rounds up
    }

    private Html(bool indented) => _indented = indented;

    // Rendering

    /// <summary>Runs a page and returns its HTML: <c>Html.Render(h => Home(h, products))</c>.</summary>
    public static string Render(Action<Html> page)
    {
        using var h = new Html();
        page(h);
        h.CheckClosed();
        return h.ToString();
    }

    /// <summary>Runs a page and writes its HTML to a file or any other <see cref="TextWriter"/>, once the page is complete.</summary>
    public static void Render(TextWriter output, Action<Html> page)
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

    /// <summary>Runs a page that awaits, and writes its HTML to a file or any other <see cref="TextWriter"/>.</summary>
    public static async Task RenderAsync(TextWriter output, Func<Html, Task> page)
    {
        using var h = new Html(output);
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

    /// <summary>An async page needs <see cref="RenderAsync(Func{Html, Task})"/>.</summary>
    [Obsolete("This page is async, and RenderIndented can't wait for it. Write: await Html.RenderAsync(...)", error: true)]
    public static string RenderIndented(Func<Html, Task> page) => throw new NotSupportedException();

    /// <summary>What has been written, or what has been written since the last flush.</summary>
    public override string ToString() =>
        _parts is { Count: > 0 }
            ? string.Concat(_parts.Select(part => Encoding.UTF8.GetString(part))) + new string(_buffer, 0, _length)
            : new(_buffer, 0, _length);

    /// <summary>
    /// Throws if an element is still open, and names it. Render and <c>Results.Html</c> call it when the page ends;
    /// call it yourself only when you create the writer yourself.
    /// </summary>
    public void CheckClosed()
    {
        ThrowMistake();
        if (_depth > 0)
            throw StillOpen(_open[0], null);
    }

    /// <summary>True once part of the page has been sent, by <see cref="Flush"/>, <see cref="FlushAsync"/> or a full buffer.</summary>
    public bool HasFlushed { get; private set; }

    /// <summary>The size in UTF-8 of what has been written since the last flush, such as for a Content-Length header.</summary>
    public int GetByteCount()
    {
        int count = Encoding.UTF8.GetByteCount(_buffer, 0, Sendable);
        if (_parts != null)
            foreach (var part in _parts)
                count += part.Count;
        return count;
    }

    // An emoji is two chars. If the last one written is only the first half, it waits for the second.
    private int Sendable => SendableOf(_length);

    private int SendableOf(int length) => length > 0 && char.IsHighSurrogate(_buffer[length - 1]) ? length - 1 : length;

    /// <summary>
    /// Sends what has been written so far, so the browser can start on it: after the <c>&lt;head&gt;</c>, or every few hundred rows.
    /// After this the status code can't change, and an error can't become an error page.
    /// Does nothing when the page is rendered to a string.
    /// </summary>
    public async ValueTask FlushAsync(CancellationToken cancellationToken = default)
    {
        ThrowMistake();
        if (_pipeWriter != null)
        {
            // Check first: what the pipe has been given is sent sooner or later, even after an error page.
            _cancellationToken.ThrowIfCancellationRequested();
            cancellationToken.ThrowIfCancellationRequested();

            if (_parts is { Count: > 0 })
            {
                WritePartsToPipe();
            }
            else
            {
                int length = Sendable;
                Encoding.UTF8.GetBytes(_buffer.AsSpan(0, length), _pipeWriter);
                MarkFlushed(length);
            }
            await _pipeWriter.FlushAsync(cancellationToken.CanBeCanceled ? cancellationToken : _cancellationToken).ConfigureAwait(false);
        }
        else if (_stream != null)
        {
            _cancellationToken.ThrowIfCancellationRequested();
            cancellationToken.ThrowIfCancellationRequested();

            var token = cancellationToken.CanBeCanceled ? cancellationToken : _cancellationToken;
            var bytes = TakeBytes(_length, out int count);
            try
            {
                await _stream.WriteAsync(bytes.AsMemory(0, count), token).ConfigureAwait(false);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(bytes);
            }
            await _stream.FlushAsync(token).ConfigureAwait(false);
        }
        else if (_textWriter != null)
        {
            await _textWriter.WriteAsync(_buffer.AsMemory(0, _length), cancellationToken).ConfigureAwait(false);
            MarkFlushed(_length);
            await _textWriter.FlushAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// <see cref="FlushAsync"/> for a <see cref="TextWriter"/> or a <see cref="Stream"/>, in code that doesn't await.
    /// An HTTP response needs <see cref="FlushAsync"/>.
    /// </summary>
    public void Flush()
    {
        if (_pipeWriter != null)
            throw new InvalidOperationException("This page is sent asynchronously. Write: await h.FlushAsync()");
        ThrowMistake();
        if (_stream != null)
        {
            WriteToStream(_length);
            _stream.Flush();
        }
        else if (_textWriter != null)
        {
            _textWriter.Write(_buffer, 0, _length);
            MarkFlushed(_length);
            _textWriter.Flush();
        }
    }

    // In pieces of 64 KB, however small the parts are: Brotli as ASP.NET Core sets it compresses each piece by itself, and with
    // pieces of 4 KB a page came out 28% larger. Not more than 64 KB, because .NET rarely cleans up arrays over 85 KB.
    private void WritePartsToPipe()
    {
        int left = GetByteCount();
        AddPart(_length);
        var piece = _pipeWriter!.GetSpan(Math.Min(left, 64 * 1024));
        int used = 0;
        HasFlushed = true;
        while (_parts!.TryDequeue(out var part))
        {
            for (var bytes = part.AsSpan(); bytes.Length > 0;)
            {
                if (used == piece.Length)
                {
                    _pipeWriter.Advance(used);
                    left -= used;
                    piece = _pipeWriter.GetSpan(Math.Min(left, 64 * 1024));
                    used = 0;
                }
                int count = Math.Min(bytes.Length, piece.Length - used);
                bytes[..count].CopyTo(piece[used..]);
                used += count;
                bytes = bytes[count..];
            }
            ArrayPool<byte>.Shared.Return(part.Array!);
        }
        _pipeWriter.Advance(used);
    }

    private void WriteToStream(int length)
    {
        _cancellationToken.ThrowIfCancellationRequested();
        var bytes = TakeBytes(length, out int count);
        try
        {
            _stream!.Write(bytes, 0, count);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(bytes);
        }
    }

    // The first part of the buffer as UTF-8, in an array from the pool, for a stream. It counts as flushed from here on: when
    // a stream fails halfway, nobody knows how much of it was sent.
    private byte[] TakeBytes(int length, out int count)
    {
        length = SendableOf(length);
        var bytes = Encode(length, out count);
        MarkFlushed(length);
        return bytes;
    }

    private byte[] Encode(int length, out int count)
    {
        var bytes = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetByteCount(_buffer, 0, length));
        count = Encoding.UTF8.GetBytes(_buffer, 0, length, bytes, 0);
        return bytes;
    }

    private void MarkFlushed(int length)
    {
        HasFlushed |= length > 0;
        Remove(length);
    }

    private void Remove(int length)
    {
        _buffer.AsSpan(length, _length - length).CopyTo(_buffer);
        _flushed += length;
        _length -= length;
    }

    /// <summary>Gives the writer's memory back for the next page. It does not flush.</summary>
    public void Dispose()
    {
        if (_buffer.Length == 0)
            return;
        ArrayPool<char>.Shared.Return(_buffer);
        _buffer = [];
        _length = 0;
        while (_parts != null && _parts.TryDequeue(out var part))
            ArrayPool<byte>.Shared.Return(part.Array!);
    }

    // Text and raw HTML

    /// <summary>
    /// Text, encoded: <c>h.text("Fish &amp; chips")</c>. An element takes its text directly, so you need this only
    /// between other elements in a <c>using</c> block.
    /// </summary>
    public Written text(string? text)
    {
        _last = Last.Text;
        AppendEscaped(text, SpecialInText);
        return default;
    }

    /// <summary>Text, encoded, from part of a string.</summary>
    public Written text(ReadOnlySpan<char> text)
    {
        _last = Last.Text;
        AppendEscaped(text, SpecialInText);
        return default;
    }

    /// <summary>Text with values and elements in the holes: <c>h.text($"Read the {h.a("docs", _href("/docs"))}.")</c>.</summary>
    public Written text([InterpolatedStringHandlerArgument("")] scoped ref Content text)
    {
        _openTexts--;       // the holes have already written it
        return default;
    }

    /// <summary>HTML written as it is, not encoded. Only for HTML you trust: an SVG icon, Markdown output, a cached fragment.</summary>
    public Written raw(string? html)
    {
        _last = Last.Text;
        Append(html);
        return default;
    }

    /// <summary>HTML written as it is, not encoded. Only for HTML you trust.</summary>
    public Written raw(ReadOnlySpan<char> html)
    {
        _last = Last.Text;
        Append(html);
        return default;
    }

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

    // Any element by name

    /// <summary>
    /// Any element by name, complete with its text: <c>h.tag("sl-button", "Save", _attr("variant", "primary"))</c>.
    /// Also for a name you work out: <c>h.tag($"h{level}", "Title")</c>.
    /// </summary>
    public Written tag(string name, string? text, params ReadOnlySpan<Attr> attrs) => Element(CheckTagName(name), text, attrs);

    /// <summary>Any element by name, complete with its text, with values and elements in the holes.</summary>
    public Written tag(string name, [InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element(CheckTagName(name), ref text, attrs);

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
        if (_depth == _open.Length)
            Array.Resize(ref _open, _depth * 2);
        _open[_depth++] = name;
        return new Tag(this, _depth);
    }

    private void Close(int depth)
    {
        if (_depth != depth)
            WrongOrder(depth);
        var name = _open[--_depth];
        if (_openTexts > 0 && _depth < _firstOpenTextDepth)
            _openTexts = 0;         // a hole threw and the page caught it, so that $"..." will never be finished
        if (_indented)
            BreakBeforeEndTag(name);
        EndTag(name);
        if (_indented && Rules.IsInvisible(name))
            _last = Last.Text;
    }

    private Written Element(string name, string? text, scoped ReadOnlySpan<Attr> attrs)
    {
        StartTag(name, attrs);
        AppendEscaped(text, SpecialInText);
        EndTag(name);
        return default;
    }

    // C# ran the holes before this call, so the content is already in the buffer, from content.Start on.
    // The start tag is written after it, then the two swap places.
    private Written Element(string name, scoped ref Content content, scoped ReadOnlySpan<Attr> attrs)
    {
        int contentLength = _length - PositionOf(in content);
        _last = content.Before;
        StartTag(name, attrs);
        int start = PositionOf(in content);         // only now: a full buffer may have been sent up to here
        int tagLength = _length - start - contentLength;

        char[]? rented = null;
        Span<char> tag = tagLength <= 256 ? stackalloc char[tagLength] : (rented = ArrayPool<char>.Shared.Rent(tagLength)).AsSpan(0, tagLength);
        _buffer.AsSpan(start + contentLength, tagLength).CopyTo(tag);
        _buffer.AsSpan(start, contentLength).CopyTo(_buffer.AsSpan(start + tagLength));
        tag.CopyTo(_buffer.AsSpan(start));
        if (rented != null)
            ArrayPool<char>.Shared.Return(rented);

        _openTexts--;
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

    // Browsers drop one line break right after <textarea> and <pre>. If the text starts with one, a second keeps the text as it is.
    private Written Verbatim(string name, string? text, scoped ReadOnlySpan<Attr> attrs)
    {
        StartTag(name, attrs);
        if (text is ['\n' or '\r', ..])
            Append('\n');
        AppendEscaped(text, SpecialInText);
        EndTag(name);
        return default;
    }

    private Written Verbatim(string name, scoped ref Content content, scoped ReadOnlySpan<Attr> attrs)
    {
        int start = PositionOf(in content);
        if (start < _length && _buffer[start] is '\n' or '\r')
        {
            Append(' ');
            start = PositionOf(in content);
            _buffer.AsSpan(start, _length - start - 1).CopyTo(_buffer.AsSpan(start + 1));
            _buffer[start] = '\n';
        }
        return Element(name, ref content, attrs);
    }

    // Browsers don't decode entities in <script> and <style>, so code is written as it is, except for what could end
    // the element early: "</script" becomes "<\/script", and "<!--" in a script becomes "<\u0021--". Inside a JavaScript
    // or JSON string, which is where they turn up, both still mean the same.
    private Written Code(string name, string? code, scoped ReadOnlySpan<Attr> attrs)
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

    private int PositionOf(in Content content)
    {
        long start = content.Start - _flushed;
        if (start < 0)
            throw new InvalidOperationException("The page was flushed from inside an element's $\"...\", so its start tag can't be written any more. Flush between elements.");
        return (int)start;
    }

    private void StartTag(string name, scoped ReadOnlySpan<Attr> attrs)
    {
        if (_indented)
            BreakBeforeStartTag(name);

        var start = Reserve(name.Length + 1);
        start[0] = '<';
        name.CopyTo(start[1..]);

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

        Append('>');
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

    private void WrongOrder(int depth)
    {
        if (_depth < depth)
            throw new InvalidOperationException("This element was already closed. Its Tag was disposed twice, or after the element around it.");

        // Keeps the stack trace of this place, so the error still shows which block it was.
        _mistake ??= (InvalidOperationException)ExceptionDispatchInfo.SetCurrentStackTrace(StillOpen(_open[depth], _open[depth - 1]));
        _depth = depth;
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
            (name is "html" or "head" ? "" : $" For an empty element, give it an empty text: {call}\"\", ...)."));
    }

    // The buffer

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Append(char c)
    {
        if (_length >= _buffer.Length)
            Grow(1);
        _buffer[_length++] = c;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Append(scoped ReadOnlySpan<char> s)
    {
        if (s.Length > _buffer.Length - _length)
            Grow(s.Length);
        s.CopyTo(_buffer.AsSpan(_length));
        _length += s.Length;
    }

    // Room for a whole tag at once: one check instead of one for each piece.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Span<char> Reserve(int length)
    {
        if (length > _buffer.Length - _length)
            Grow(length);
        var room = _buffer.AsSpan(_length, length);
        _length += length;
        return room;
    }

    private void AppendEscaped(scoped ReadOnlySpan<char> s, SearchValues<char> special)
    {
        int i;
        while ((i = s.IndexOfAny(special)) >= 0)
        {
            Append(s[..i]);
            Append(s[i] switch { '&' => "&amp;", '<' => "&lt;", '>' => "&gt;", _ => "&quot;" });
            s = s[(i + 1)..];
        }
        Append(s);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void Grow(int needed)
    {
        ObjectDisposedException.ThrowIf(_buffer.Length == 0, this);
        long size = Math.Max(_buffer.Length * 2L, (long)_length + needed);
        if (_bufferSize > 0)
        {
            MoveFinished();
            long room = (long)_length + needed;
            if (room <= _bufferSize)
                size = _bufferSize;             // also after one long text: back to the size that was asked for
            else if (room <= _buffer.Length)
                return;
            if (size == _buffer.Length)
                return;
        }

        var other = ArrayPool<char>.Shared.Rent((int)Math.Min(size, Array.MaxLength));
        _buffer.AsSpan(0, _length).CopyTo(other);
        ArrayPool<char>.Shared.Return(_buffer);
        _buffer = other;
    }

    // Takes what can't move any more out of the buffer: everything, or everything before the $"..." that is being written.
    // A response keeps it until the page is flushed, so an error can still become an error page.
    private void MoveFinished()
    {
        int finished = (int)(_openTexts > 0 ? _firstOpenText - _flushed : _length);
        if (finished <= 0)
            return;
        if (_stream != null)
            WriteToStream(finished);
        else
            AddPart(finished);
    }

    private void AddPart(int length)
    {
        length = SendableOf(length);
        if (length == 0)
            return;
        var bytes = Encode(length, out int count);
        (_parts ??= new()).Enqueue(new(bytes, 0, count));
        Remove(length);
    }
}
