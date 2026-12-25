// Spike 3: just enough of a writer to test elements in the holes of an interpolated string.
using System.Buffers;
using System.Runtime.CompilerServices;

namespace Spike.Holes;

public readonly struct Attr(string? name, string? value)
{
    public readonly string? Name = name, Value = value;
}

public static class Attrs
{
    public static Attr _class(string? v) => v == null ? default : new("class", v);
    public static Attr _href(string? v) => v == null ? default : new("href", v);
    public static Attr _name(string? v) => v == null ? default : new("name", v);
}

public sealed class Html
{
    static readonly SearchValues<char> Special = SearchValues.Create("&<>\"");
    char[] _buffer = new char[64 * 1024];
    int _length;

    // What a finished element returns, so it can sit in a hole. A ref struct: an ordinary string can't hold it.
    public readonly ref struct Written { }

    public readonly struct Tag(Html h, string name) : IDisposable
    {
        public void Dispose() => h.Write("</" + name + ">");
    }

    [InterpolatedStringHandler]
    public struct Content
    {
        readonly Html _h;
        internal readonly int Start;
        public Content(int literalLength, int formattedCount, Html h) { _h = h; Start = h._length; }
        public void AppendLiteral(string s) => _h.Escaped(s);
        public void AppendFormatted(string? s) => _h.Escaped(s);
        public void AppendFormatted(Written element) { }   // already written, exactly here
        public void AppendFormatted<T>(T value, string? format = null)
        {
            if (value is ISpanFormattable)                     // no pattern variable: that would box an int
            {
                ((ISpanFormattable)value).TryFormat(_h._buffer.AsSpan(_h._length), out var n, format, null);
                _h._length += n;                           // the spike doesn't escape formatted values
            }
            else _h.Escaped(value?.ToString());
        }
        [Obsolete("An open element can't go in a hole. Give it text: h.strong(\"text\").", error: true)]
        public void AppendFormatted(Tag tag) { }
    }

    public Written p(string? text, params ReadOnlySpan<Attr> attrs) => Element("p", text, attrs);
    public Written p([InterpolatedStringHandlerArgument("")] ref Content text, params ReadOnlySpan<Attr> attrs) => Element("p", ref text, attrs);
    public Tag p(params ReadOnlySpan<Attr> attrs) => Open("p", attrs);
    public Written a(string? text, params ReadOnlySpan<Attr> attrs) => Element("a", text, attrs);
    public Written a([InterpolatedStringHandlerArgument("")] ref Content text, params ReadOnlySpan<Attr> attrs) => Element("a", ref text, attrs);
    public Tag a(params ReadOnlySpan<Attr> attrs) => Open("a", attrs);
    public Written strong(string? text, params ReadOnlySpan<Attr> attrs) => Element("strong", text, attrs);
    public Written strong([InterpolatedStringHandlerArgument("")] ref Content text, params ReadOnlySpan<Attr> attrs) => Element("strong", ref text, attrs);
    public Tag strong(params ReadOnlySpan<Attr> attrs) => Open("strong", attrs);
    public Written input(params ReadOnlySpan<Attr> attrs) { StartTag("input", attrs); return default; }
    public Written text(string? text) { Escaped(text); return default; }

    public override string ToString() => new(_buffer, 0, _length);
    public void Clear() => _length = 0;

    Tag Open(string name, scoped ReadOnlySpan<Attr> attrs) { StartTag(name, attrs); return new(this, name); }
    Written Element(string name, string? text, scoped ReadOnlySpan<Attr> attrs) { StartTag(name, attrs); Escaped(text); Write("</"); Write(name); Write(">"); return default; }

    // C# has already run the holes, so the content is in the buffer. Write the start tag after it, then swap the two.
    Written Element(string name, ref Content content, scoped ReadOnlySpan<Attr> attrs)
    {
        int middle = _length;
        StartTag(name, attrs);
        int tagLength = _length - middle;
        Span<char> tag = stackalloc char[tagLength];
        _buffer.AsSpan(middle, tagLength).CopyTo(tag);
        _buffer.AsSpan(content.Start, middle - content.Start).CopyTo(_buffer.AsSpan(content.Start + tagLength));
        tag.CopyTo(_buffer.AsSpan(content.Start));
        Write("</"); Write(name); Write(">");
        return default;
    }

    void StartTag(string name, scoped ReadOnlySpan<Attr> attrs)
    {
        Write("<"); Write(name);
        foreach (var a in attrs)
            if (a.Name != null) { Write(" "); Write(a.Name); Write("=\""); Escaped(a.Value); Write("\""); }
        Write(">");
    }

    void Escaped(ReadOnlySpan<char> s)
    {
        int i;
        while ((i = s.IndexOfAny(Special)) >= 0)
        {
            Write(s[..i]);
            Write(s[i] switch { '&' => "&amp;", '<' => "&lt;", '>' => "&gt;", _ => "&quot;" });
            s = s[(i + 1)..];
        }
        Write(s);
    }

    void Write(ReadOnlySpan<char> s) { s.CopyTo(_buffer.AsSpan(_length)); _length += s.Length; }
}
