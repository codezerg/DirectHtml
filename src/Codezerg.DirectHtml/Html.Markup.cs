using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Codezerg.DirectHtml;

// HTML as it is, with values in the holes. The analyzer (DH0003) reads the HTML while you type.
public sealed partial class Html
{
    /// <summary>
    /// HTML, written as HTML, with values in the holes. The values are encoded; the HTML around them is not:
    /// <code>
    /// h.markup($"""
    ///     &lt;tr id="order-{order.Id}" {_class("paid", order.IsPaid)}&gt;
    ///       &lt;td&gt;{order.Customer}&lt;/td&gt;
    ///       &lt;td&gt;{order.Total:0.00} {(order.IsNew ? h.b("new") : default)}&lt;/td&gt;
    ///     &lt;/tr&gt;
    ///     """);
    /// </code>
    /// A hole takes text, numbers and dates, attributes, elements, components that return <see cref="Written"/>, and functions such as
    /// the content of a layout. A list is <see cref="each"/>. An element that isn't closed, or a value where it isn't safe, doesn't compile.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Written markup([InterpolatedStringHandlerArgument("")] Markup html)
    {
        _last = Last.Text;
        return default;         // the holes have already written it
    }

    /// <summary>An ordinary string can hold values that aren't encoded, so this doesn't compile.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Write h.markup($\"...\") with the $\"...\" right there, so that its values are encoded. For a string of HTML you trust: h.raw(html).", error: true)]
    public Written markup(string html) => throw new NotSupportedException();

    /// <summary>
    /// HTML written as <c>$"..."</c>, for <see cref="markup(Markup)"/>. You never create one: C# does, from the <c>$"..."</c>.
    /// Numbers and dates go straight into the page, with no string in between: in text as the visitor writes them (the current culture),
    /// and in a tag the same in every language, because browsers read those.
    /// </summary>
    [InterpolatedStringHandler]
    public readonly struct Markup
    {
        private readonly Html _h;

        /// <summary>Called by C#.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Markup(int literalLength, int formattedCount, Html h) => _h = h;

        /// <summary>Called by C# for the HTML between the holes.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendLiteral(string html) => _h.Append(html);

        /// <summary>Called by C# for an element in a hole, which has already been written.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(Written element) { }

        /// <summary>Called by C# for a string in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(string? value) => _h.AppendEscaped(value, SpecialInMarkup);

        /// <summary>Called by C# for part of a string in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(ReadOnlySpan<char> value) => _h.AppendEscaped(value, SpecialInMarkup);

        /// <summary>Called by C# for a number, a date or any other value in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, string? format = null) =>
            _h.AppendValue(value, format, format == null && IsSameEverywhere(value) ? CultureInfo.InvariantCulture : _h.CultureHere(), SpecialInMarkup);

        /// <summary>Called by C# for a value with a width, <c>{name,10}</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, int alignment, string? format = null) => _h.AppendEscaped(Aligned(Format(value, format, _h.CultureHere()), alignment), SpecialInMarkup);

        /// <summary>Called by C# for an attribute in a tag: <c>&lt;button {_disabled(isLocked)}&gt;</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(Attr attribute) => AppendFormatted(new ReadOnlySpan<Attr>(in attribute));

        /// <summary>Called by C# for a set of attributes in a tag.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(Attr[]? attributes) => AppendFormatted((ReadOnlySpan<Attr>)attributes);

        /// <summary>Called by C# for a set of attributes in a tag.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(ReadOnlySpan<Attr> attributes)
        {
            // Each attribute brings its own space, so the one in front of the hole goes. Without it an absent attribute leaves nothing.
            if (_h._length > 0 && _h._buffer[_h._length - 1] == ' ')
                _h._length--;
            _h.Attributes(attributes);
        }

        /// <summary>Called by C# for a function in a hole, such as the content of a layout. It runs, and writes where it stands.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(Action? part) => part?.Invoke();

        /// <summary>An async function can't go in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete(Messages.AsyncInHole, error: true)]
        public void AppendFormatted(Func<Task> part) => throw new NotSupportedException();

        /// <summary>An open element can't go in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete(Messages.OpenInHole, error: true)]
        public void AppendFormatted(Tag element) => throw new NotSupportedException();
    }

    // Where the buffer began, for when it doesn't show that itself. See PlaceAt.
    private char _placeBefore = InText;

    private const char InText = '\0', InTag = ' ';

    // Attributes are read by browsers, which know only 12.5, never 12,5.
    private CultureInfo CultureHere()
    {
        var culture = CultureInfo.CurrentCulture;
        return ReferenceEquals(culture, CultureInfo.InvariantCulture) || IsInText() ? culture : CultureInfo.InvariantCulture;
    }

    // PlaceAt for the usual case, in a few nanoseconds: the last tag is near, and has one kind of quote. Backwards, up to its "<".
    private bool IsInText()
    {
        var html = _buffer.AsSpan(0, _length);
        bool closed = false;
        char quote = '\0';
        int quotes = 0;                     // in front of the first ">"
        for (int i = html.Length - 1, last = Math.Max(0, html.Length - 100); i >= last; i--)
        {
            char c = html[i];
            if (c == '>')
            {
                closed = true;
                quotes = 0;
                quote = '\0';
            }
            else if (c is '"' or '\'')
            {
                if (quotes++ > 0 && c != quote)
                    break;
                quote = c;
            }
            else if (c == '<')
            {
                if (i + 1 == html.Length || !(char.IsAsciiLetter(html[i + 1]) || html[i + 1] == '/'))
                    break;
                if (!closed)
                    return false;
                if (quotes % 2 == 0)
                    return true;
                break;                      // that ">" is part of a value
            }
        }
        return PlaceAt(html) == InText;
    }

    // Most values are ids and counts. A whole number that isn't negative looks the same in every culture, so it needn't look around.
    // The JIT keeps only the line for the type at hand.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsSameEverywhere<T>(T value) =>
        typeof(T) == typeof(int) ? Unsafe.As<T, int>(ref value) >= 0 :
        typeof(T) == typeof(long) ? Unsafe.As<T, long>(ref value) >= 0 :
        false;

    // Where the end of this HTML is: in the text, in a tag, or in the value of an attribute, which gives its quote.
    private char PlaceAt(ReadOnlySpan<char> html)
    {
        // Values are encoded, so a "<" is where a tag starts. In "1 < 2" it isn't one.
        char place = _placeBefore;
        int start = html.LastIndexOf('<');
        if (start >= 0)
        {
            html = html[(start + 1)..];
            if (html is [not ('/' or '!') and var next, ..] && !char.IsAsciiLetter(next))
                return InText;
            place = InTag;
        }

        while (place != InText)
        {
            int i = place == InTag ? html.IndexOfAny('>', '"', '\'') : html.IndexOf(place);
            if (i < 0)
                return place;
            place = place != InTag ? InTag : html[i] == '>' ? InText : html[i];
            html = html[(i + 1)..];
        }
        return place;
    }
}
