using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Codezerg.DirectHtml;

// The text of an element, written as $"...":  h.p(_class("lead"), $"Read the {h.a(_href("/docs"), "docs")}, {name}.")
//
// C# makes one of these from the $"...", in this order: it works out the attributes, calls the constructor, which writes the start
// tag, then runs each hole and hands over its value, and last calls p itself, which writes the end tag. So everything is written
// where it stands, and nothing has to be kept or moved.
//
// They are not ref structs, so that a hole can await.
public sealed partial class Html
{
    /// <summary>
    /// The text of an element, written as <c>$"..."</c>. Text and values in the holes are encoded; elements in the holes are
    /// written where they stand:
    /// <code>h.p($"Read the {h.a(_href("/docs"), "docs")}, {name}.")</code>
    /// You never create one: C# does, from the <c>$"..."</c>. Numbers and dates go straight into the page, with no string in
    /// between, formatted as C# formats them in any other <c>$"..."</c> (in the current culture).
    /// </summary>
    /// <typeparam name="TElement">The element, so that the start tag can be written before the text.</typeparam>
    [InterpolatedStringHandler]
    public readonly struct Content<TElement> where TElement : struct, IElement
    {
        private readonly Html _h;
        private readonly int _depth;

        /// <summary>Called by C#.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Content(int literalLength, int formattedCount, Html h) : this(literalLength, formattedCount, h, default(ReadOnlySpan<Attr>)) { }

        /// <summary>Called by C#.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Content(int literalLength, int formattedCount, Html h, Attr attr) : this(literalLength, formattedCount, h, new ReadOnlySpan<Attr>(in attr)) { }

        /// <summary>Called by C#.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Content(int literalLength, int formattedCount, Html h, scoped ReadOnlySpan<Attr> attrs)
        {
            _h = h;
            _depth = h.StartText(TElement.Name, attrs);
            if (TElement.IsVerbatim)
                h._verbatimStart = h.Position;
        }

        /// <summary>Called by C# for the text between the holes.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendLiteral(string text)
        {
            if (TElement.IsVerbatim)
                _h.KeepLineBreak(text);
            _h.AppendEscaped(text, SpecialInText);
        }

        /// <summary>Called by C# for an element in a hole, which has already been written.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(Written element) { }

        /// <summary>Called by C# for a string in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(string? value) => AppendFormatted(value.AsSpan());

        /// <summary>Called by C# for part of a string in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(ReadOnlySpan<char> value)
        {
            if (TElement.IsVerbatim)
                _h.KeepLineBreak(value);
            _h.AppendEscaped(value, SpecialInText);
        }

        /// <summary>Called by C# for a number, a date or any other value in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, string? format = null)
        {
            if (TElement.IsVerbatim)
                AppendFormatted(Format(value, format, null).AsSpan());
            else
                _h.AppendValue(value, format, null, SpecialInText);
        }

        /// <summary>Called by C# for a value with a width, <c>{name,10}</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, int alignment, string? format = null) => AppendFormatted(Aligned(Format(value, format, null), alignment).AsSpan());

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

        /// <summary>An attribute can't go in the text.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete(Messages.AttributeInText, error: true)]
        public void AppendFormatted(Attr attribute) => throw new NotSupportedException();

        internal Written End() => _h.EndText(_depth);
    }

    /// <summary>
    /// Text written as <c>$"..."</c>, for <see cref="text(Content)"/> and <c>h.tag</c>. Text and values in the holes are encoded;
    /// elements in the holes are written where they stand.
    /// </summary>
    [InterpolatedStringHandler]
    public readonly struct Content
    {
        private readonly Html _h;
        private readonly int _depth;

        /// <summary>Called by C#, for <c>h.text</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Content(int literalLength, int formattedCount, Html h)
        {
            _h = h;
            h._last = Last.Text;
        }

        /// <summary>Called by C#, for <c>h.tag</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Content(int literalLength, int formattedCount, Html h, string name) : this(literalLength, formattedCount, h, name, default(ReadOnlySpan<Attr>)) { }

        /// <summary>Called by C#, for <c>h.tag</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Content(int literalLength, int formattedCount, Html h, string name, Attr attr) : this(literalLength, formattedCount, h, name, new ReadOnlySpan<Attr>(in attr)) { }

        /// <summary>Called by C#, for <c>h.tag</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Content(int literalLength, int formattedCount, Html h, string name, scoped ReadOnlySpan<Attr> attrs)
        {
            _h = h;
            _depth = h.StartText(CheckTagName(name), attrs);
        }

        /// <summary>Called by C# for the text between the holes.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendLiteral(string text) => AppendFormatted(text.AsSpan());

        /// <summary>Called by C# for an element in a hole, which has already been written.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(Written element) { }

        /// <summary>Called by C# for a string in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(string? value) => AppendFormatted(value.AsSpan());

        /// <summary>Called by C# for part of a string in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted(ReadOnlySpan<char> value)
        {
            _h.KeepLineBreak(value);        // h.text can be the first thing in a <pre>
            _h.AppendEscaped(value, SpecialInText);
        }

        /// <summary>Called by C# for a number, a date or any other value in a hole.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, string? format = null)
        {
            if (_h.Position == _h._verbatimStart)
                AppendFormatted(Format(value, format, null).AsSpan());
            else
                _h.AppendValue(value, format, null, SpecialInText);
        }

        /// <summary>Called by C# for a value with a width, <c>{name,10}</c>.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void AppendFormatted<T>(T value, int alignment, string? format = null) => AppendFormatted(Aligned(Format(value, format, null), alignment).AsSpan());

        /// <summary>Called by C# for a function in a hole. It runs, and writes where it stands.</summary>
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

        /// <summary>An attribute can't go in the text.</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete(Messages.AttributeInText, error: true)]
        public void AppendFormatted(Attr attribute) => throw new NotSupportedException();

        internal Written End() => _h.EndText(_depth);
    }

    private static class Messages
    {
        public const string OpenInHole = "An open element can't go in a hole. Give it text: {h.strong(\"text\")}, or {h.strong($\"...\")} for more elements inside.";
        public const string AttributeInText = "An attribute can't go in the text. It comes before the text: h.p(_class(\"x\"), $\"...\").";
        public const string AsyncInHole = "Nothing would wait for an async function in a hole. Write it as a statement of its own: await content();";
    }

    private int StartText(string name, scoped ReadOnlySpan<Attr> attrs)
    {
        StartTag(name, attrs);
        _last = Last.Text;
        return Push(name, isText: true);
    }

    private Written EndText(int depth)
    {
        if (_depth != depth)
            CloseDownTo(depth);
        EndTag(_open[--_depth].Name);
        return default;
    }

    /// <summary>An element's name as a type, for <see cref="Content{TElement}"/>. You never need one.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public interface IElement
    {
        /// <summary>The name, such as "p".</summary>
        static abstract string Name { get; }

        /// <summary>True for &lt;pre&gt; and &lt;textarea&gt;, where a line break at the start of the text needs care.</summary>
        static virtual bool IsVerbatim => false;
    }
}
