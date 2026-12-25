namespace Codezerg.DirectHtml;

/// <summary>
/// How htmx puts the response in the page. Written exactly like this: htmx ignores a name in the wrong case, without an error.
/// For modifiers, pass a string instead: <c>_hx_swap("outerHTML swap:200ms")</c>.
/// </summary>
public enum HxSwap
{
    /// <summary>Replaces what's inside the target. The default.</summary>
    innerHTML,

    /// <summary>Replaces the target itself.</summary>
    outerHTML,

    /// <summary>Replaces what's inside the target with text, not HTML.</summary>
    textContent,

    /// <summary>In front of the target.</summary>
    beforebegin,

    /// <summary>First inside the target.</summary>
    afterbegin,

    /// <summary>Last inside the target.</summary>
    beforeend,

    /// <summary>After the target.</summary>
    afterend,

    /// <summary>Removes the target, whatever the response is.</summary>
    delete,

    /// <summary>Changes nothing. Out-of-band elements are still swapped.</summary>
    none,

    /// <summary>htmx 4: like innerHTML, but keeps focus, typed text and other state where it can.</summary>
    innerMorph,

    /// <summary>htmx 4: like outerHTML, but keeps focus, typed text and other state where it can.</summary>
    outerMorph,

    /// <summary>htmx 4: updates the target's attributes and replaces what's inside it.</summary>
    outerSync,
}
