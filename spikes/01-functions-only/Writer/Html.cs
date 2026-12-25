// Spike code (spikes/01-functions-only): only the elements the benchmark page uses.
using System;
using System.IO;

namespace Codezerg.DirectHtml;

/// <summary>
/// Writes HTML straight to a <see cref="TextWriter"/>. Each call writes its tag as it runs; nothing is kept.
/// An element with children is a <c>using</c> block: opening writes the start tag, the end of the block writes the end tag.
/// <code>
/// using (h.article(_class("card")))
/// {
///     h.h2(order.Customer);
///     h.a("Details", _href($"/orders/{order.Id}"));
/// }
/// </code>
/// Attributes are passed as <c>params ReadOnlySpan&lt;Attr&gt;</c>, which C# 13 and later keep on the stack.
/// </summary>
public sealed class Html
{
    private readonly TextWriter _out;
    private char[] _buffer;

    public Html(TextWriter output) => _out = output ?? throw new ArgumentNullException(nameof(output));

    /// <summary>An open element. Disposing it writes the end tag.</summary>
    public readonly struct Tag : IDisposable
    {
        private readonly Html _h;
        private readonly string _name;
        internal Tag(Html h, string name) { _h = h; _name = name; }
        public void Dispose() => _h.End(_name);
    }

    // Plumbing
    public Tag Open(string name, ReadOnlySpan<Attr> attrs) { StartTag(name, attrs); return new Tag(this, name); }
    public void Element(string name, string text, ReadOnlySpan<Attr> attrs) { StartTag(name, attrs); Text(text); End(name); }
    public void Void(string name, ReadOnlySpan<Attr> attrs) => StartTag(name, attrs);
    public void End(string name) { _out.Write("</"); _out.Write(name); _out.Write('>'); }
    public void Text(string text) { if (!string.IsNullOrEmpty(text)) Escape(text, inAttribute: false); }

    // Elements used by the benchmark page
    public Tag html(params ReadOnlySpan<Attr> attrs) { _out.Write("<!DOCTYPE html>\n"); return Open("html", attrs); }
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
        _out.Write('<');
        _out.Write(name);
        bool classWritten = false;
        for (int i = 0; i < attrs.Length; i++)
        {
            var a = attrs[i];
            if (a.Name == null)
                continue;

            if (a.Name == "class")
            {
                // Several _class values add up into one attribute, written in place, no string built.
                if (classWritten)
                    continue;
                classWritten = true;
                _out.Write(" class=\"");
                bool first = true;
                for (int j = i; j < attrs.Length; j++)
                {
                    if (attrs[j].Name != "class")
                        continue;
                    if (!first)
                        _out.Write(' ');
                    Escape(attrs[j].Value, inAttribute: true);
                    first = false;
                }
                _out.Write('"');
                continue;
            }

            _out.Write(' ');
            if (a.Prefix != null)
                _out.Write(a.Prefix);
            _out.Write(a.Name);
            if (!a.Bare)
            {
                _out.Write("=\"");
                Escape(a.Value, inAttribute: true);
                _out.Write('"');
            }
        }
        _out.Write('>');
    }

    // Same escaping as FluentHtml's HtmlWriter.
    private void Escape(string value, bool inAttribute)
    {
        int start = 0;
        for (int i = 0; i < value.Length; i++)
        {
            string entity;
            switch (value[i])
            {
                case '&': entity = "&amp;"; break;
                case '<': entity = "&lt;"; break;
                case '>': entity = "&gt;"; break;
                case '"' when inAttribute: entity = "&quot;"; break;
                default: continue;
            }
            Segment(value, start, i - start);
            _out.Write(entity);
            start = i + 1;
        }
        if (start == 0)
            _out.Write(value);
        else
            Segment(value, start, value.Length - start);
    }

    private void Segment(string value, int start, int length)
    {
        if (length <= 0)
            return;
        if (_buffer == null || _buffer.Length < length)
            _buffer = new char[Math.Max(length, 256)];
        value.CopyTo(start, _buffer, 0, length);
        _out.Write(_buffer, 0, length);
    }
}
