using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Codezerg.DirectHtml;

/// <summary>
/// The value of an attribute, written as <c>$"..."</c>: <c>_style($"width: {percent}%")</c>. Numbers and dates in the holes are
/// written the same in every language (the invariant culture), because attributes are read by browsers: <c>12.5</c>, never
/// <c>12,5</c>. For text that people read, such as a tooltip, format it yourself: <c>_title($"Total: {total.ToString("0.00")}")</c>
/// follows the current culture.
/// You never create one: C# does, from the <c>$"..."</c>.
/// </summary>
/// <remarks>Not a ref struct, so that a hole can await: <c>_href($"/orders/{await NextId()}")</c>.</remarks>
[InterpolatedStringHandler]
public struct AttrText
{
    // One buffer for each thread, taken while a value is written. Quicker than ArrayPool, and a page has hundreds of values.
    [ThreadStatic]
    private static char[]? _spare;

    private char[] _buffer;
    private int _length;

    /// <summary>Called by C#.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public AttrText(int literalLength, int formattedCount)
    {
        _buffer = _spare ?? new char[256];
        _spare = null;      // a value with another one in its holes, or an await, must not share it
    }

    /// <summary>Called by C# for the text between the holes.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AppendLiteral(string text)
    {
        if (text.TryCopyTo(_buffer.AsSpan(_length)))
            _length += text.Length;
        else
            Append(text);
    }

    /// <summary>Called by C# for a string in a hole.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void AppendFormatted(string? value) => Append(value);

    /// <summary>Called by C# for part of a string in a hole.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void AppendFormatted(ReadOnlySpan<char> value) => Append(value);

    /// <summary>Called by C# for a number, a date or any other value in a hole.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void AppendFormatted<T>(T value, string? format = null)
    {
        // As in Html.AppendValue: no pattern variable, which would box numbers.
        if (value is ISpanFormattable)
        {
            int written;
            while (!((ISpanFormattable)value).TryFormat(_buffer.AsSpan(_length), out written, format, CultureInfo.InvariantCulture))
                Grow(_buffer.Length - _length + 1);
            _length += written;
        }
        else
        {
            Append(Format(value, format));
        }
    }

    /// <summary>Called by C# for a value with a width, <c>{id,10}</c>.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public void AppendFormatted<T>(T value, int alignment, string? format = null)
    {
        var text = Format(value, format) ?? "";
        Append(alignment < 0 ? text.PadRight(-alignment) : text.PadLeft(alignment));
    }

    /// <summary>An open element can't go in an attribute.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("An element can't go in an attribute.", error: true)]
    public void AppendFormatted(Html.Tag element) => throw new NotSupportedException();

    /// <summary>An attribute can't go in another one.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("An attribute can't go in the value of another one. Pass both to the element: h.p([_id(\"x\"), _class(\"y\")], \"...\").", error: true)]
    public void AppendFormatted(Attr attribute) => throw new NotSupportedException();

    internal string ToStringAndClear()
    {
        var text = new string(_buffer, 0, _length);
        if (_buffer.Length <= 4096)
            _spare = _buffer;
        _buffer = [];
        _length = 0;
        return text;
    }

    private static string? Format<T>(T value, string? format) =>
        value is IFormattable ? ((IFormattable)value).ToString(format, CultureInfo.InvariantCulture) : value?.ToString();

    private void Append(scoped ReadOnlySpan<char> text)
    {
        if (text.Length > _buffer.Length - _length)
            Grow(text.Length);
        text.CopyTo(_buffer.AsSpan(_length));
        _length += text.Length;
    }

    private void Grow(int needed)
    {
        Array.Resize(ref _buffer, Math.Max(_buffer.Length * 2, _length + needed));
    }
}
