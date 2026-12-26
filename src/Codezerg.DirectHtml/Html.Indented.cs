using System.Collections.Frozen;

namespace Codezerg.DirectHtml;

// RenderIndented: line breaks between block elements only. Next to text or an inline element, a break would show as a space.
public sealed partial class Html
{
    private readonly bool _indented;
    private Last _last;

    // What was written last, which decides whether a line break is safe here.
    internal enum Last : byte
    {
        Text,
        BlockStart,
        BlockEnd,
    }

    private void BreakBeforeStartTag(string name)
    {
        // Not in a $"...": what is written on one line stays on one line.
        if (_last != Last.Text && !Rules.IsInline(name) && !(_depth > 0 && _open[_depth - 1].IsText) && !InsidePre())
            BreakLine();
    }

    private void BreakBeforeEndTag(string name)
    {
        if (_last == Last.BlockEnd && !Rules.IsInline(name) && name != "pre" && !InsidePre())
            BreakLine();
    }

    // What has just been written, for the next break. Next to text, an element that doesn't show is still next to text.
    private Last After(string name) =>
        Rules.IsInline(name) || _last == Last.Text && Rules.IsInvisible(name) ? Last.Text : Last.BlockEnd;

    // Every space and line break in a <pre> shows.
    private bool InsidePre()
    {
        foreach (var (name, _) in _open.AsSpan(0, _depth))
            if (name == "pre")
                return true;
        return false;
    }

    private void BreakLine()
    {
        Append('\n');
        for (int i = 0; i < _depth; i++)
            Append("  ");
    }

    private static class Rules
    {
        /// <summary>Elements that <c>h.tag(name)</c> would get wrong: they have no end tag, or their text is not encoded.</summary>
        public static readonly FrozenSet<string> HasItsOwnFunction = FrozenSet.Create(StringComparer.OrdinalIgnoreCase,
            "area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "source", "track", "wbr", "script", "style", "textarea");

        // Elements that sit in a line of text.
        private static readonly FrozenSet<string> Inline = FrozenSet.Create(StringComparer.OrdinalIgnoreCase,
            "a", "abbr", "audio", "b", "bdi", "bdo", "br", "button", "canvas", "cite", "code", "data", "del", "dfn", "em", "embed", "i",
            "iframe", "img", "input", "ins", "kbd", "label", "map", "mark", "math", "meter", "object", "output", "picture", "progress", "q",
            "ruby", "s", "samp", "select", "selectedcontent", "slot", "small", "span", "strong", "sub", "sup", "svg", "textarea", "time",
            "u", "var", "video", "wbr");

        // Elements that take no room on the page. "!--" is a comment.
        public static bool IsInvisible(string name) =>
            name is "script" or "style" or "link" or "meta" or "base" or "title" or "template" or "noscript" or "!--";

        // A name with a dash is a custom element, which is inline until its CSS says otherwise.
        public static bool IsInline(string name) => Inline.Contains(name) || name != "!--" && name.Contains('-');
    }
}
