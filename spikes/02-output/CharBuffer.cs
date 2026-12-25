using System.Buffers;
using System.Text;
using Codezerg.DirectHtml;

namespace Spike.Chars;

// Writes into one pooled char buffer; turned into a string or UTF-8 bytes at the end.
public sealed class Html : IDisposable
{
    private static readonly SearchValues<char> Plain = SearchValues.Create("&<>"), Quoted = SearchValues.Create("&<>\"");
    private char[] _buffer = ArrayPool<char>.Shared.Rent(16 * 1024);
    private int _length;

    private void Write(ReadOnlySpan<char> s)
    {
        if (s.Length > _buffer.Length - _length) Grow(s.Length);
        s.CopyTo(_buffer.AsSpan(_length));
        _length += s.Length;
    }

    // Punctuation: < > " = and spaces, all ASCII.
    private void Write(char c)
    {
        if (_length == _buffer.Length) Grow(1);
        _buffer[_length++] = c;
    }

    private void Grow(int extra)
    {
        var bigger = ArrayPool<char>.Shared.Rent(Math.Max(_buffer.Length * 2, _length + extra));
        _buffer.AsSpan(0, _length).CopyTo(bigger);
        ArrayPool<char>.Shared.Return(_buffer);
        _buffer = bigger;
    }

    public override string ToString() => new(_buffer, 0, _length);
    public void WriteTo(IBufferWriter<byte> output) => Encoding.UTF8.GetBytes(_buffer.AsSpan(0, _length), output);
    public void Dispose() => ArrayPool<char>.Shared.Return(_buffer);

    public readonly struct Tag : IDisposable
    {
        private readonly Html _h;
        private readonly string _name;
        internal Tag(Html h, string name) { _h = h; _name = name; }
        public void Dispose() => _h.End(_name);
    }

    public Tag Open(string name, ReadOnlySpan<Attr> attrs) { StartTag(name, attrs); return new Tag(this, name); }
    public void Element(string name, string text, ReadOnlySpan<Attr> attrs) { StartTag(name, attrs); Escape(text, Plain); End(name); }
    public void Void(string name, ReadOnlySpan<Attr> attrs) => StartTag(name, attrs);
    public void End(string name) { Write("</"); Write(name); Write('>'); }

    public Tag html(params ReadOnlySpan<Attr> attrs) { Write("<!DOCTYPE html>\n"); return Open("html", attrs); }
    public Tag head(params ReadOnlySpan<Attr> attrs) => Open("head", attrs);
    public void meta(params ReadOnlySpan<Attr> attrs) => Void("meta", attrs);
    public void title(string text) => Element("title", text, default);
    public void link(params ReadOnlySpan<Attr> attrs) => Void("link", attrs);
    public void script(params ReadOnlySpan<Attr> attrs) => Element("script", null, attrs);
    public Tag body(params ReadOnlySpan<Attr> attrs) => Open("body", attrs);
    public Tag header(params ReadOnlySpan<Attr> attrs) => Open("header", attrs);
    public Tag nav(params ReadOnlySpan<Attr> attrs) => Open("nav", attrs);
    public Tag main(params ReadOnlySpan<Attr> attrs) => Open("main", attrs);
    public Tag footer(params ReadOnlySpan<Attr> attrs) => Open("footer", attrs);
    public Tag article(params ReadOnlySpan<Attr> attrs) => Open("article", attrs);
    public Tag table(params ReadOnlySpan<Attr> attrs) => Open("table", attrs);
    public Tag thead(params ReadOnlySpan<Attr> attrs) => Open("thead", attrs);
    public Tag tbody(params ReadOnlySpan<Attr> attrs) => Open("tbody", attrs);
    public Tag tr(params ReadOnlySpan<Attr> attrs) => Open("tr", attrs);
    public Tag td(params ReadOnlySpan<Attr> attrs) => Open("td", attrs);
    public void td(string text, params ReadOnlySpan<Attr> attrs) => Element("td", text, attrs);
    public void th(string text, params ReadOnlySpan<Attr> attrs) => Element("th", text, attrs);
    public void h1(string text, params ReadOnlySpan<Attr> attrs) => Element("h1", text, attrs);
    public void h2(string text, params ReadOnlySpan<Attr> attrs) => Element("h2", text, attrs);
    public void p(string text, params ReadOnlySpan<Attr> attrs) => Element("p", text, attrs);
    public void a(string text, params ReadOnlySpan<Attr> attrs) => Element("a", text, attrs);
    public void time(string text, params ReadOnlySpan<Attr> attrs) => Element("time", text, attrs);
    public void button(string text, params ReadOnlySpan<Attr> attrs) => Element("button", text, attrs);


    private void StartTag(string name, ReadOnlySpan<Attr> attrs)
    {
        Write('<'); Write(name);
        bool classWritten = false;
        for (int i = 0; i < attrs.Length; i++)
        {
            var a = attrs[i];
            if (a.Name == null) continue;
            if (a.Name == "class")
            {
                if (classWritten) continue;
                classWritten = true;
                Write(" class=\"");
                bool first = true;
                for (int j = i; j < attrs.Length; j++)
                {
                    if (attrs[j].Name != "class") continue;
                    if (!first) Write(' ');
                    Escape(attrs[j].Value, Quoted);
                    first = false;
                }
                Write('"');
                continue;
            }
            Write(' ');
            if (a.Prefix != null) Write(a.Prefix);
            Write(a.Name);
            if (!a.Bare) { Write("=\""); Escape(a.Value, Quoted); Write('"'); }
        }
        Write('>');
    }

    private void Escape(ReadOnlySpan<char> s, SearchValues<char> special)
    {
        int i;
        while ((i = s.IndexOfAny(special)) >= 0)
        {
            Write(s[..i]);
            Write(s[i] switch { '&' => "&amp;", '<' => "&lt;", '>' => "&gt;", _ => "&quot;" });
            s = s[(i + 1)..];
        }
        Write(s);
    }
}
