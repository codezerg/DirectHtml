using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Codezerg.DirectHtml;

public sealed partial class Html
{
    /// <summary>
    /// The text of an element, written as <c>$"..."</c>. Text and values in the holes are encoded; elements in the holes are
    /// written where they stand:
    /// <code>h.p($"Read the {h.a("docs", _href("/docs"))}, {name}.")</code>
    /// You never create one: C# does, from the <c>$"..."</c>. Numbers and dates go straight into the page, with no string in
    /// between, formatted as C# formats them in any other <c>$"..."</c> (in the current culture).
    /// </summary>
    [InterpolatedStringHandler]
    public readonly struct Content
    {
        private readonly Html _h;
        internal readonly long Start;
        internal readonly Last Before;

        /// <summary>Called by C#.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Content(int literalLength, int formattedCount, Html h)
        {
            _h = h;
            Start = h._flushed + h._length;
            if (h._openTexts++ == 0)
            {
                h._firstOpenText = Start;
                h._firstOpenTextDepth = h._depth;
            }
            Before = h._last;
            h._last = Last.Text;
        }

        /// <summary>Called by C# for the text between the holes.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendLiteral(string text) => _h.AppendEscaped(text, SpecialInText);

        /// <summary>Called by C# for an element in a hole, which has already been written.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(Written element)
        {
        }

        /// <summary>Called by C# for a string in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(string? value) => _h.AppendEscaped(value, SpecialInText);

        /// <summary>Called by C# for part of a string in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(ReadOnlySpan<char> value) => _h.AppendEscaped(value, SpecialInText);

        /// <summary>Called by C# for a number, a date or any other value in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, string? format = null) => _h.AppendValue(value, format);

        /// <summary>Called by C# for a value with a width, <c>{name,10}</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, int alignment, string? format = null)
        {
            var text = (value is IFormattable ? ((IFormattable)value).ToString(format, null) : value?.ToString()) ?? "";
            _h.AppendEscaped(alignment < 0 ? text.PadRight(-alignment) : text.PadLeft(alignment), SpecialInText);
        }

        /// <summary>An open element can't go in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("An open element can't go in a hole. Give it text: {h.strong(\"text\")}, or {h.strong($\"...\")} for more elements inside.", error: true)]
        public void AppendFormatted(Tag element) => throw new NotSupportedException();

        /// <summary>An attribute can't go in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("An attribute can't go in the text. Pass it after the text: h.p($\"...\", _class(\"x\")).", error: true)]
        public void AppendFormatted(Attr attribute) => throw new NotSupportedException();
    }

    private void AppendValue<T>(T value, string? format)
    {
        // No pattern variable here: it would box numbers. Cast in place, and the JIT calls TryFormat directly.
        if (value is ISpanFormattable)
        {
            int written;
            while (!((ISpanFormattable)value).TryFormat(_buffer.AsSpan(_length), out written, format, null))
                Grow(_buffer.Length - _length + 1);

            var formatted = _buffer.AsSpan(_length, written);
            if (formatted.ContainsAny(SpecialInText))
                AppendEscaped(formatted.ToString(), SpecialInText);
            else
                _length += written;
        }
        else
        {
            AppendEscaped(value is IFormattable ? ((IFormattable)value).ToString(format, null) : value?.ToString(), SpecialInText);
        }
    }
}
