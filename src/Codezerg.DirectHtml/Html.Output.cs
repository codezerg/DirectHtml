using System.Buffers;
using System.IO.Pipelines;
using System.Runtime.CompilerServices;
using System.Text;

namespace Codezerg.DirectHtml;

// Where the page goes. The writer only ever moves forward, so everything in the buffer is finished: when it's full, it is handed
// to the output, and the output decides what to do with it. A file writes it. Results.Html holds it until the page is complete.
public sealed partial class Html
{
    private const int DefaultBufferSize = 4096;

    // At most one of these. None: the page stays in the buffer, which grows with it, for ToString.
    private readonly TextWriter? _textWriter;
    private readonly Stream? _stream;
    private readonly IBufferWriter<byte>? _bytes;
    private readonly bool _hasOutput;
    private readonly CancellationToken _cancellationToken;

    private char[] _buffer;
    private int _length;
    private long _handedOver;

    /// <summary>A writer that keeps the page in memory. <see cref="ToString"/> gives it.</summary>
    public Html() => _buffer = ArrayPool<char>.Shared.Rent(16 * 1024);

    private Html(bool indented) : this() => _indented = indented;

    private Html(object output, int bufferSize, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bufferSize);
        _hasOutput = true;
        _cancellationToken = cancellationToken;
        _buffer = ArrayPool<char>.Shared.Rent(bufferSize);
    }

    /// <summary>A writer for a file or any other <see cref="TextWriter"/>. It gets the page as it is written. End with <see cref="Flush"/> or <see cref="FlushAsync"/>.</summary>
    public Html(TextWriter output) : this(output, DefaultBufferSize, default) => _textWriter = output;

    /// <summary>
    /// A writer that sends UTF-8 to a file, a <c>GZipStream</c> or any other <see cref="Stream"/>. The stream gets the page each time
    /// about <paramref name="bufferSize"/> characters are full, so a long page never sits in memory, and it stays open: closing it is up
    /// to you. End with <see cref="Flush"/> or <see cref="FlushAsync"/>, or let <see cref="Render(Stream, Action{Html})"/> do it all.
    /// Once <paramref name="cancellationToken"/> is cancelled, the next write throws, so a long page stops.
    /// </summary>
    /// <remarks>
    /// Not for the body of an HTTP response: a full buffer is written without <c>await</c>, which ASP.NET Core refuses there.
    /// Use <c>Results.Html</c>, or pass the response's <c>BodyWriter</c>.
    /// </remarks>
    public Html(Stream output, int bufferSize = DefaultBufferSize, CancellationToken cancellationToken = default)
        : this((object)output, bufferSize, cancellationToken) => _stream = output;

    /// <summary>
    /// A writer that puts UTF-8 in a buffer or a pipe, such as <c>HttpResponse.BodyWriter</c>, as it is written. A pipe sends it at
    /// <see cref="FlushAsync"/>. In ASP.NET Core <c>Results.Html</c> does more: it holds the page back, so an error halfway still
    /// becomes an error page.
    /// </summary>
    public Html(IBufferWriter<byte> output, int bufferSize = DefaultBufferSize, CancellationToken cancellationToken = default)
        : this((object)output, bufferSize, cancellationToken) => _bytes = output;

    /// <summary>The page so far. A writer with an output gives only what the output doesn't have yet.</summary>
    public override string ToString() => new(_buffer, 0, _length);

    /// <summary>
    /// Sends what has been written so far, so the browser can start on it: after the <c>&lt;head&gt;</c>, or every few hundred rows.
    /// After this the status code can't change, and an error can't become an error page.
    /// Does nothing when the page is rendered to a string.
    /// </summary>
    public async ValueTask FlushAsync(CancellationToken cancellationToken = default)
    {
        ThrowMistake();
        if (!_hasOutput)
            return;

        // Check first: what a pipe has been given is sent sooner or later.
        _cancellationToken.ThrowIfCancellationRequested();
        cancellationToken.ThrowIfCancellationRequested();
        var token = cancellationToken.CanBeCanceled ? cancellationToken : _cancellationToken;

        if (_stream != null)
        {
            var bytes = TakeBytes(out int count);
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
            int length = Take();
            await _textWriter.WriteAsync(_buffer.AsMemory(0, length), token).ConfigureAwait(false);
            await _textWriter.FlushAsync(token).ConfigureAwait(false);
        }
        else
        {
            HandOver();
            if (_bytes is PipeWriter pipe)
                await pipe.FlushAsync(token).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// <see cref="FlushAsync"/> for a <see cref="TextWriter"/>, a <see cref="Stream"/> or a buffer, in code that doesn't await.
    /// A pipe, such as an HTTP response, needs <see cref="FlushAsync"/>.
    /// </summary>
    public void Flush()
    {
        if (_bytes is PipeWriter)
            throw new InvalidOperationException("This page is sent asynchronously. Write: await h.FlushAsync()");
        ThrowMistake();
        if (!_hasOutput)
            return;
        HandOver();
        _textWriter?.Flush();
        _stream?.Flush();
    }

    /// <summary>Gives the writer's memory back for the next page. It does not flush.</summary>
    public void Dispose()
    {
        if (_buffer.Length == 0)
            return;
        ArrayPool<char>.Shared.Return(_buffer);
        _buffer = [];
        _length = 0;
    }

    // Gives the output what is in the buffer. It counts as handed over from there on: when an output fails halfway, nobody knows
    // how much of it was written.
    private void HandOver()
    {
        _cancellationToken.ThrowIfCancellationRequested();
        if (_bytes != null)
        {
            int count = WholeCharacters;
            Encoding.UTF8.GetBytes(_buffer.AsSpan(0, count), _bytes);
            Remove(count);
        }
        else if (_stream != null)
        {
            var bytes = TakeBytes(out int count);
            try
            {
                _stream.Write(bytes, 0, count);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(bytes);
            }
        }
        else
        {
            int length = Take();
            _textWriter!.Write(_buffer, 0, length);
        }
    }

    // An emoji is two chars. If the last one in the buffer is only the first half, it waits for the second.
    private int WholeCharacters => _length > 0 && char.IsHighSurrogate(_buffer[_length - 1]) ? _length - 1 : _length;

    private byte[] TakeBytes(out int count)
    {
        int length = WholeCharacters;
        var bytes = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetByteCount(_buffer, 0, length));
        count = Encoding.UTF8.GetBytes(_buffer, 0, length, bytes, 0);
        Remove(length);
        return bytes;
    }

    private int Take()
    {
        int length = _length;
        Remove(length);
        return length;
    }

    private void Remove(int count)
    {
        _placeBefore = PlaceAt(_buffer.AsSpan(0, count));
        _buffer.AsSpan(count, _length - count).CopyTo(_buffer);
        _length -= count;
        _handedOver += count;
    }

    private long Position => _handedOver + _length;

    // The buffer

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Append(char c)
    {
        if (_length >= _buffer.Length)
            MakeRoom(1);
        _buffer[_length++] = c;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Append(scoped ReadOnlySpan<char> s)
    {
        if (s.TryCopyTo(_buffer.AsSpan(_length)))
            _length += s.Length;
        else
            AppendLong(s);
    }

    // With an output, a text longer than the buffer goes through it in pieces, so the buffer keeps its size.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private void AppendLong(scoped ReadOnlySpan<char> s)
    {
        ObjectDisposedException.ThrowIf(_buffer.Length == 0, this);
        if (!_hasOutput)
            MakeRoom(s.Length);

        while (s.Length > _buffer.Length - _length)
        {
            int room = _buffer.Length - _length;
            s[..room].CopyTo(_buffer.AsSpan(_length));
            _length += room;
            s = s[room..];
            HandOver();
        }
        s.CopyTo(_buffer.AsSpan(_length));
        _length += s.Length;
    }

    // Room for a whole tag at once: one check instead of one for each piece.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Span<char> Reserve(int length)
    {
        if (length > _buffer.Length - _length)
            MakeRoom(length);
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
            Append(s[i] switch { '&' => "&amp;", '<' => "&lt;", '>' => "&gt;", '\'' => "&#39;", _ => "&quot;" });
            s = s[(i + 1)..];
        }
        Append(s);
    }

    private void AppendValue<T>(T value, string? format, IFormatProvider? culture, SearchValues<char> special)
    {
        // No pattern variable here: it would box numbers. Cast in place, and the JIT calls TryFormat directly.
        if (value is ISpanFormattable)
        {
            int written;
            while (!((ISpanFormattable)value).TryFormat(_buffer.AsSpan(_length), out written, format, culture))
                MakeRoom(_buffer.Length - _length + 1);

            var formatted = _buffer.AsSpan(_length, written);
            if (formatted.ContainsAny(special))
                AppendEscaped(formatted.ToString(), special);
            else
                _length += written;
        }
        else
        {
            AppendEscaped(Format(value, format, culture), special);
        }
    }

    private static string? Format<T>(T value, string? format, IFormatProvider? culture) =>
        value is IFormattable ? ((IFormattable)value).ToString(format, culture) : value?.ToString();

    private static string Aligned(string? text, int alignment) => alignment < 0 ? (text ?? "").PadRight(-alignment) : (text ?? "").PadLeft(alignment);

    // Room for something that has to be written in one piece. It fits once the buffer is handed over, or else the buffer grows.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private void MakeRoom(int needed)
    {
        ObjectDisposedException.ThrowIf(_buffer.Length == 0, this);
        if (_hasOutput)
        {
            HandOver();
            if (needed <= _buffer.Length - _length)
                return;
        }

        var bigger = ArrayPool<char>.Shared.Rent((int)Math.Min(Math.Max(_buffer.Length * 2L, (long)_length + needed), Array.MaxLength));
        _buffer.AsSpan(0, _length).CopyTo(bigger);
        ArrayPool<char>.Shared.Return(_buffer);
        _buffer = bigger;
    }
}
