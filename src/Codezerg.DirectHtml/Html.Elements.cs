using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Codezerg.DirectHtml;

// Every element of the HTML Standard. Three shapes, by what follows the name:
//   h.p("text", attributes)         complete: <p>text</p>
//   h.p($"text {h.b("x")}", ...)    complete, with values and elements in the holes
//   using (h.p(attributes)) { }     open until the end of the block
// Elements that can't have content (img, input) are complete without text.
public sealed partial class Html
{
    // The page

    /// <summary>Opens <c>&lt;html&gt;</c>, for a <c>using</c> block: the page. Writes &lt;!DOCTYPE html&gt; in front of it.</summary>
    public Tag html(params ReadOnlySpan<Attr> attrs)
    {
        Append("<!DOCTYPE html>\n");
        return Open("html", attrs);
    }

    /// <summary>Opens <c>&lt;head&gt;</c>, for a <c>using</c> block: what the page needs but doesn't show: title, styles, scripts.</summary>
    public Tag head(params ReadOnlySpan<Attr> attrs) => Open("head", attrs);

    /// <summary><c>&lt;title&gt;</c>: the page's name, shown in the browser tab.</summary>
    public Written title(string? text, params ReadOnlySpan<Attr> attrs) => Element("title", text, attrs);
    /// <summary><c>&lt;title&gt;</c>, with values in the holes: the page's name, shown in the browser tab.</summary>
    public Written title([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("title", ref text, attrs);

    /// <summary><c>&lt;base&gt;</c>: the URL that relative links start from.</summary>
    public Written @base(params ReadOnlySpan<Attr> attrs) => Void("base", attrs);

    /// <summary><c>&lt;link&gt;</c>: a stylesheet, an icon or another related file.</summary>
    public Written link(params ReadOnlySpan<Attr> attrs) => Void("link", attrs);

    /// <summary><c>&lt;meta&gt;</c>: information about the page, such as its description.</summary>
    public Written meta(params ReadOnlySpan<Attr> attrs) => Void("meta", attrs);

    /// <summary><c>&lt;style&gt;</c>: CSS, written as it is, not encoded. Never put user input in it.</summary>
    public Written style(string? css, params ReadOnlySpan<Attr> attrs) => Code("style", css, attrs);
    /// <summary>Values in the holes of code can't be encoded, so this doesn't compile.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Values in code are not encoded, so one could add code of its own. Pass data as JSON or in a data- attribute. If you trust the values: h.style((string)$\"...\").", error: true)]
    public Written style([InterpolatedStringHandlerArgument("")] scoped ref Content code, params ReadOnlySpan<Attr> attrs) => throw new NotSupportedException();

    /// <summary><c>&lt;script&gt;</c>: JavaScript, or data such as JSON, written as it is, not encoded. Never put user input in it.</summary>
    public Written script(string? code, params ReadOnlySpan<Attr> attrs) => Code("script", code, attrs);
    /// <summary>Values in the holes of code can't be encoded, so this doesn't compile.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Values in code are not encoded, so one could add code of its own. Pass data as JSON or in a data- attribute. If you trust the values: h.script((string)$\"...\").", error: true)]
    public Written script([InterpolatedStringHandlerArgument("")] scoped ref Content code, params ReadOnlySpan<Attr> attrs) => throw new NotSupportedException();
    /// <summary><c>&lt;script&gt;</c> from a file: <c>h.script(_src("/app.js"))</c>.</summary>
    public Written script(params ReadOnlySpan<Attr> attrs) => Code("script", null, attrs);

    /// <summary><c>&lt;noscript&gt;</c> with text: shown when JavaScript is off.</summary>
    public Written noscript(string? text, params ReadOnlySpan<Attr> attrs) => Element("noscript", text, attrs);
    /// <summary><c>&lt;noscript&gt;</c> with text, and values and elements in the holes: shown when JavaScript is off.</summary>
    public Written noscript([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("noscript", ref text, attrs);
    /// <summary>Opens <c>&lt;noscript&gt;</c>, for a <c>using</c> block: shown when JavaScript is off.</summary>
    public Tag noscript(params ReadOnlySpan<Attr> attrs) => Open("noscript", attrs);

    /// <summary><c>&lt;template&gt;</c> with text: markup that JavaScript or htmx uses later.</summary>
    public Written template(string? text, params ReadOnlySpan<Attr> attrs) => Element("template", text, attrs);
    /// <summary><c>&lt;template&gt;</c> with text, and values and elements in the holes: markup that JavaScript or htmx uses later.</summary>
    public Written template([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("template", ref text, attrs);
    /// <summary>Opens <c>&lt;template&gt;</c>, for a <c>using</c> block: markup that JavaScript or htmx uses later.</summary>
    public Tag template(params ReadOnlySpan<Attr> attrs) => Open("template", attrs);

    /// <summary><c>&lt;slot&gt;</c> with text: the place in a web component where the page's own content goes.</summary>
    public Written slot(string? text, params ReadOnlySpan<Attr> attrs) => Element("slot", text, attrs);
    /// <summary><c>&lt;slot&gt;</c> with text, and values and elements in the holes: the place in a web component where the page's own content goes.</summary>
    public Written slot([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("slot", ref text, attrs);
    /// <summary>Opens <c>&lt;slot&gt;</c>, for a <c>using</c> block: the place in a web component where the page's own content goes.</summary>
    public Tag slot(params ReadOnlySpan<Attr> attrs) => Open("slot", attrs);

    /// <summary><c>&lt;body&gt;</c> with text: what the page shows.</summary>
    public Written body(string? text, params ReadOnlySpan<Attr> attrs) => Element("body", text, attrs);
    /// <summary><c>&lt;body&gt;</c> with text, and values and elements in the holes: what the page shows.</summary>
    public Written body([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("body", ref text, attrs);
    /// <summary>Opens <c>&lt;body&gt;</c>, for a <c>using</c> block: what the page shows.</summary>
    public Tag body(params ReadOnlySpan<Attr> attrs) => Open("body", attrs);

    // Sections

    /// <summary><c>&lt;header&gt;</c> with text: the top of the page or of a section.</summary>
    public Written header(string? text, params ReadOnlySpan<Attr> attrs) => Element("header", text, attrs);
    /// <summary><c>&lt;header&gt;</c> with text, and values and elements in the holes: the top of the page or of a section.</summary>
    public Written header([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("header", ref text, attrs);
    /// <summary>Opens <c>&lt;header&gt;</c>, for a <c>using</c> block: the top of the page or of a section.</summary>
    public Tag header(params ReadOnlySpan<Attr> attrs) => Open("header", attrs);

    /// <summary><c>&lt;nav&gt;</c> with text: a group of links for getting around.</summary>
    public Written nav(string? text, params ReadOnlySpan<Attr> attrs) => Element("nav", text, attrs);
    /// <summary><c>&lt;nav&gt;</c> with text, and values and elements in the holes: a group of links for getting around.</summary>
    public Written nav([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("nav", ref text, attrs);
    /// <summary>Opens <c>&lt;nav&gt;</c>, for a <c>using</c> block: a group of links for getting around.</summary>
    public Tag nav(params ReadOnlySpan<Attr> attrs) => Open("nav", attrs);

    /// <summary><c>&lt;main&gt;</c> with text: the main content. One per page.</summary>
    public Written main(string? text, params ReadOnlySpan<Attr> attrs) => Element("main", text, attrs);
    /// <summary><c>&lt;main&gt;</c> with text, and values and elements in the holes: the main content. One per page.</summary>
    public Written main([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("main", ref text, attrs);
    /// <summary>Opens <c>&lt;main&gt;</c>, for a <c>using</c> block: the main content. One per page.</summary>
    public Tag main(params ReadOnlySpan<Attr> attrs) => Open("main", attrs);

    /// <summary><c>&lt;section&gt;</c> with text: a part of the page, usually with its own heading.</summary>
    public Written section(string? text, params ReadOnlySpan<Attr> attrs) => Element("section", text, attrs);
    /// <summary><c>&lt;section&gt;</c> with text, and values and elements in the holes: a part of the page, usually with its own heading.</summary>
    public Written section([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("section", ref text, attrs);
    /// <summary>Opens <c>&lt;section&gt;</c>, for a <c>using</c> block: a part of the page, usually with its own heading.</summary>
    public Tag section(params ReadOnlySpan<Attr> attrs) => Open("section", attrs);

    /// <summary><c>&lt;article&gt;</c> with text: a piece that stands on its own: a post, a card, a comment.</summary>
    public Written article(string? text, params ReadOnlySpan<Attr> attrs) => Element("article", text, attrs);
    /// <summary><c>&lt;article&gt;</c> with text, and values and elements in the holes: a piece that stands on its own: a post, a card, a comment.</summary>
    public Written article([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("article", ref text, attrs);
    /// <summary>Opens <c>&lt;article&gt;</c>, for a <c>using</c> block: a piece that stands on its own: a post, a card, a comment.</summary>
    public Tag article(params ReadOnlySpan<Attr> attrs) => Open("article", attrs);

    /// <summary><c>&lt;aside&gt;</c> with text: content beside the main content: a sidebar, a note.</summary>
    public Written aside(string? text, params ReadOnlySpan<Attr> attrs) => Element("aside", text, attrs);
    /// <summary><c>&lt;aside&gt;</c> with text, and values and elements in the holes: content beside the main content: a sidebar, a note.</summary>
    public Written aside([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("aside", ref text, attrs);
    /// <summary>Opens <c>&lt;aside&gt;</c>, for a <c>using</c> block: content beside the main content: a sidebar, a note.</summary>
    public Tag aside(params ReadOnlySpan<Attr> attrs) => Open("aside", attrs);

    /// <summary><c>&lt;footer&gt;</c> with text: the bottom of the page or of a section.</summary>
    public Written footer(string? text, params ReadOnlySpan<Attr> attrs) => Element("footer", text, attrs);
    /// <summary><c>&lt;footer&gt;</c> with text, and values and elements in the holes: the bottom of the page or of a section.</summary>
    public Written footer([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("footer", ref text, attrs);
    /// <summary>Opens <c>&lt;footer&gt;</c>, for a <c>using</c> block: the bottom of the page or of a section.</summary>
    public Tag footer(params ReadOnlySpan<Attr> attrs) => Open("footer", attrs);

    /// <summary><c>&lt;address&gt;</c> with text: how to contact the author of the page or article.</summary>
    public Written address(string? text, params ReadOnlySpan<Attr> attrs) => Element("address", text, attrs);
    /// <summary><c>&lt;address&gt;</c> with text, and values and elements in the holes: how to contact the author of the page or article.</summary>
    public Written address([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("address", ref text, attrs);
    /// <summary>Opens <c>&lt;address&gt;</c>, for a <c>using</c> block: how to contact the author of the page or article.</summary>
    public Tag address(params ReadOnlySpan<Attr> attrs) => Open("address", attrs);

    /// <summary><c>&lt;hgroup&gt;</c> with text: a heading together with its subtitle.</summary>
    public Written hgroup(string? text, params ReadOnlySpan<Attr> attrs) => Element("hgroup", text, attrs);
    /// <summary><c>&lt;hgroup&gt;</c> with text, and values and elements in the holes: a heading together with its subtitle.</summary>
    public Written hgroup([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("hgroup", ref text, attrs);
    /// <summary>Opens <c>&lt;hgroup&gt;</c>, for a <c>using</c> block: a heading together with its subtitle.</summary>
    public Tag hgroup(params ReadOnlySpan<Attr> attrs) => Open("hgroup", attrs);

    /// <summary><c>&lt;search&gt;</c> with text: a search or filter form.</summary>
    public Written search(string? text, params ReadOnlySpan<Attr> attrs) => Element("search", text, attrs);
    /// <summary><c>&lt;search&gt;</c> with text, and values and elements in the holes: a search or filter form.</summary>
    public Written search([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("search", ref text, attrs);
    /// <summary>Opens <c>&lt;search&gt;</c>, for a <c>using</c> block: a search or filter form.</summary>
    public Tag search(params ReadOnlySpan<Attr> attrs) => Open("search", attrs);

    /// <summary><c>&lt;h1&gt;</c> with text: the page's heading.</summary>
    public Written h1(string? text, params ReadOnlySpan<Attr> attrs) => Element("h1", text, attrs);
    /// <summary><c>&lt;h1&gt;</c> with text, and values and elements in the holes: the page's heading.</summary>
    public Written h1([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("h1", ref text, attrs);
    /// <summary>Opens <c>&lt;h1&gt;</c>, for a <c>using</c> block: the page's heading.</summary>
    public Tag h1(params ReadOnlySpan<Attr> attrs) => Open("h1", attrs);

    /// <summary><c>&lt;h2&gt;</c> with text: a heading, level 2.</summary>
    public Written h2(string? text, params ReadOnlySpan<Attr> attrs) => Element("h2", text, attrs);
    /// <summary><c>&lt;h2&gt;</c> with text, and values and elements in the holes: a heading, level 2.</summary>
    public Written h2([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("h2", ref text, attrs);
    /// <summary>Opens <c>&lt;h2&gt;</c>, for a <c>using</c> block: a heading, level 2.</summary>
    public Tag h2(params ReadOnlySpan<Attr> attrs) => Open("h2", attrs);

    /// <summary><c>&lt;h3&gt;</c> with text: a heading, level 3.</summary>
    public Written h3(string? text, params ReadOnlySpan<Attr> attrs) => Element("h3", text, attrs);
    /// <summary><c>&lt;h3&gt;</c> with text, and values and elements in the holes: a heading, level 3.</summary>
    public Written h3([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("h3", ref text, attrs);
    /// <summary>Opens <c>&lt;h3&gt;</c>, for a <c>using</c> block: a heading, level 3.</summary>
    public Tag h3(params ReadOnlySpan<Attr> attrs) => Open("h3", attrs);

    /// <summary><c>&lt;h4&gt;</c> with text: a heading, level 4.</summary>
    public Written h4(string? text, params ReadOnlySpan<Attr> attrs) => Element("h4", text, attrs);
    /// <summary><c>&lt;h4&gt;</c> with text, and values and elements in the holes: a heading, level 4.</summary>
    public Written h4([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("h4", ref text, attrs);
    /// <summary>Opens <c>&lt;h4&gt;</c>, for a <c>using</c> block: a heading, level 4.</summary>
    public Tag h4(params ReadOnlySpan<Attr> attrs) => Open("h4", attrs);

    /// <summary><c>&lt;h5&gt;</c> with text: a heading, level 5.</summary>
    public Written h5(string? text, params ReadOnlySpan<Attr> attrs) => Element("h5", text, attrs);
    /// <summary><c>&lt;h5&gt;</c> with text, and values and elements in the holes: a heading, level 5.</summary>
    public Written h5([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("h5", ref text, attrs);
    /// <summary>Opens <c>&lt;h5&gt;</c>, for a <c>using</c> block: a heading, level 5.</summary>
    public Tag h5(params ReadOnlySpan<Attr> attrs) => Open("h5", attrs);

    /// <summary><c>&lt;h6&gt;</c> with text: a heading, level 6.</summary>
    public Written h6(string? text, params ReadOnlySpan<Attr> attrs) => Element("h6", text, attrs);
    /// <summary><c>&lt;h6&gt;</c> with text, and values and elements in the holes: a heading, level 6.</summary>
    public Written h6([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("h6", ref text, attrs);
    /// <summary>Opens <c>&lt;h6&gt;</c>, for a <c>using</c> block: a heading, level 6.</summary>
    public Tag h6(params ReadOnlySpan<Attr> attrs) => Open("h6", attrs);

    // Blocks

    /// <summary><c>&lt;div&gt;</c> with text: a box with no meaning of its own.</summary>
    public Written div(string? text, params ReadOnlySpan<Attr> attrs) => Element("div", text, attrs);
    /// <summary><c>&lt;div&gt;</c> with text, and values and elements in the holes: a box with no meaning of its own.</summary>
    public Written div([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("div", ref text, attrs);
    /// <summary>Opens <c>&lt;div&gt;</c>, for a <c>using</c> block: a box with no meaning of its own.</summary>
    public Tag div(params ReadOnlySpan<Attr> attrs) => Open("div", attrs);

    /// <summary><c>&lt;p&gt;</c> with text: a paragraph.</summary>
    public Written p(string? text, params ReadOnlySpan<Attr> attrs) => Element("p", text, attrs);
    /// <summary><c>&lt;p&gt;</c> with text, and values and elements in the holes: a paragraph.</summary>
    public Written p([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("p", ref text, attrs);
    /// <summary>Opens <c>&lt;p&gt;</c>, for a <c>using</c> block: a paragraph.</summary>
    public Tag p(params ReadOnlySpan<Attr> attrs) => Open("p", attrs);

    /// <summary><c>&lt;hr&gt;</c>: a line between two topics.</summary>
    public Written hr(params ReadOnlySpan<Attr> attrs) => Void("hr", attrs);

    /// <summary><c>&lt;pre&gt;</c> with text: text that keeps its spaces and line breaks.</summary>
    public Written pre(string? text, params ReadOnlySpan<Attr> attrs) => Verbatim("pre", text, attrs);
    /// <summary><c>&lt;pre&gt;</c> with text, and values and elements in the holes: text that keeps its spaces and line breaks.</summary>
    public Written pre([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Verbatim("pre", ref text, attrs);
    /// <summary>Opens <c>&lt;pre&gt;</c>, for a <c>using</c> block: text that keeps its spaces and line breaks.</summary>
    public Tag pre(params ReadOnlySpan<Attr> attrs) => Open("pre", attrs);

    /// <summary><c>&lt;blockquote&gt;</c> with text: a longer quotation.</summary>
    public Written blockquote(string? text, params ReadOnlySpan<Attr> attrs) => Element("blockquote", text, attrs);
    /// <summary><c>&lt;blockquote&gt;</c> with text, and values and elements in the holes: a longer quotation.</summary>
    public Written blockquote([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("blockquote", ref text, attrs);
    /// <summary>Opens <c>&lt;blockquote&gt;</c>, for a <c>using</c> block: a longer quotation.</summary>
    public Tag blockquote(params ReadOnlySpan<Attr> attrs) => Open("blockquote", attrs);

    /// <summary><c>&lt;figure&gt;</c> with text: a picture, table or code sample with a caption.</summary>
    public Written figure(string? text, params ReadOnlySpan<Attr> attrs) => Element("figure", text, attrs);
    /// <summary><c>&lt;figure&gt;</c> with text, and values and elements in the holes: a picture, table or code sample with a caption.</summary>
    public Written figure([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("figure", ref text, attrs);
    /// <summary>Opens <c>&lt;figure&gt;</c>, for a <c>using</c> block: a picture, table or code sample with a caption.</summary>
    public Tag figure(params ReadOnlySpan<Attr> attrs) => Open("figure", attrs);

    /// <summary><c>&lt;figcaption&gt;</c> with text: the caption of a figure.</summary>
    public Written figcaption(string? text, params ReadOnlySpan<Attr> attrs) => Element("figcaption", text, attrs);
    /// <summary><c>&lt;figcaption&gt;</c> with text, and values and elements in the holes: the caption of a figure.</summary>
    public Written figcaption([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("figcaption", ref text, attrs);
    /// <summary>Opens <c>&lt;figcaption&gt;</c>, for a <c>using</c> block: the caption of a figure.</summary>
    public Tag figcaption(params ReadOnlySpan<Attr> attrs) => Open("figcaption", attrs);

    /// <summary><c>&lt;ul&gt;</c> with text: a list with bullets.</summary>
    public Written ul(string? text, params ReadOnlySpan<Attr> attrs) => Element("ul", text, attrs);
    /// <summary><c>&lt;ul&gt;</c> with text, and values and elements in the holes: a list with bullets.</summary>
    public Written ul([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("ul", ref text, attrs);
    /// <summary>Opens <c>&lt;ul&gt;</c>, for a <c>using</c> block: a list with bullets.</summary>
    public Tag ul(params ReadOnlySpan<Attr> attrs) => Open("ul", attrs);

    /// <summary><c>&lt;ol&gt;</c> with text: a numbered list.</summary>
    public Written ol(string? text, params ReadOnlySpan<Attr> attrs) => Element("ol", text, attrs);
    /// <summary><c>&lt;ol&gt;</c> with text, and values and elements in the holes: a numbered list.</summary>
    public Written ol([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("ol", ref text, attrs);
    /// <summary>Opens <c>&lt;ol&gt;</c>, for a <c>using</c> block: a numbered list.</summary>
    public Tag ol(params ReadOnlySpan<Attr> attrs) => Open("ol", attrs);

    /// <summary><c>&lt;li&gt;</c> with text: an item in a list.</summary>
    public Written li(string? text, params ReadOnlySpan<Attr> attrs) => Element("li", text, attrs);
    /// <summary><c>&lt;li&gt;</c> with text, and values and elements in the holes: an item in a list.</summary>
    public Written li([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("li", ref text, attrs);
    /// <summary>Opens <c>&lt;li&gt;</c>, for a <c>using</c> block: an item in a list.</summary>
    public Tag li(params ReadOnlySpan<Attr> attrs) => Open("li", attrs);

    /// <summary><c>&lt;menu&gt;</c> with text: a list of commands, such as a toolbar.</summary>
    public Written menu(string? text, params ReadOnlySpan<Attr> attrs) => Element("menu", text, attrs);
    /// <summary><c>&lt;menu&gt;</c> with text, and values and elements in the holes: a list of commands, such as a toolbar.</summary>
    public Written menu([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("menu", ref text, attrs);
    /// <summary>Opens <c>&lt;menu&gt;</c>, for a <c>using</c> block: a list of commands, such as a toolbar.</summary>
    public Tag menu(params ReadOnlySpan<Attr> attrs) => Open("menu", attrs);

    /// <summary><c>&lt;dl&gt;</c> with text: a list of names and values.</summary>
    public Written dl(string? text, params ReadOnlySpan<Attr> attrs) => Element("dl", text, attrs);
    /// <summary><c>&lt;dl&gt;</c> with text, and values and elements in the holes: a list of names and values.</summary>
    public Written dl([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("dl", ref text, attrs);
    /// <summary>Opens <c>&lt;dl&gt;</c>, for a <c>using</c> block: a list of names and values.</summary>
    public Tag dl(params ReadOnlySpan<Attr> attrs) => Open("dl", attrs);

    /// <summary><c>&lt;dt&gt;</c> with text: a name in a dl.</summary>
    public Written dt(string? text, params ReadOnlySpan<Attr> attrs) => Element("dt", text, attrs);
    /// <summary><c>&lt;dt&gt;</c> with text, and values and elements in the holes: a name in a dl.</summary>
    public Written dt([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("dt", ref text, attrs);
    /// <summary>Opens <c>&lt;dt&gt;</c>, for a <c>using</c> block: a name in a dl.</summary>
    public Tag dt(params ReadOnlySpan<Attr> attrs) => Open("dt", attrs);

    /// <summary><c>&lt;dd&gt;</c> with text: a value in a dl.</summary>
    public Written dd(string? text, params ReadOnlySpan<Attr> attrs) => Element("dd", text, attrs);
    /// <summary><c>&lt;dd&gt;</c> with text, and values and elements in the holes: a value in a dl.</summary>
    public Written dd([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("dd", ref text, attrs);
    /// <summary>Opens <c>&lt;dd&gt;</c>, for a <c>using</c> block: a value in a dl.</summary>
    public Tag dd(params ReadOnlySpan<Attr> attrs) => Open("dd", attrs);

    /// <summary><c>&lt;details&gt;</c> with text: a part that opens and closes.</summary>
    public Written details(string? text, params ReadOnlySpan<Attr> attrs) => Element("details", text, attrs);
    /// <summary><c>&lt;details&gt;</c> with text, and values and elements in the holes: a part that opens and closes.</summary>
    public Written details([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("details", ref text, attrs);
    /// <summary>Opens <c>&lt;details&gt;</c>, for a <c>using</c> block: a part that opens and closes.</summary>
    public Tag details(params ReadOnlySpan<Attr> attrs) => Open("details", attrs);

    /// <summary><c>&lt;summary&gt;</c> with text: the line you click to open a details.</summary>
    public Written summary(string? text, params ReadOnlySpan<Attr> attrs) => Element("summary", text, attrs);
    /// <summary><c>&lt;summary&gt;</c> with text, and values and elements in the holes: the line you click to open a details.</summary>
    public Written summary([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("summary", ref text, attrs);
    /// <summary>Opens <c>&lt;summary&gt;</c>, for a <c>using</c> block: the line you click to open a details.</summary>
    public Tag summary(params ReadOnlySpan<Attr> attrs) => Open("summary", attrs);

    /// <summary><c>&lt;dialog&gt;</c> with text: a dialog box.</summary>
    public Written dialog(string? text, params ReadOnlySpan<Attr> attrs) => Element("dialog", text, attrs);
    /// <summary><c>&lt;dialog&gt;</c> with text, and values and elements in the holes: a dialog box.</summary>
    public Written dialog([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("dialog", ref text, attrs);
    /// <summary>Opens <c>&lt;dialog&gt;</c>, for a <c>using</c> block: a dialog box.</summary>
    public Tag dialog(params ReadOnlySpan<Attr> attrs) => Open("dialog", attrs);

    // Text

    /// <summary><c>&lt;a&gt;</c> with text: a link.</summary>
    public Written a(string? text, params ReadOnlySpan<Attr> attrs) => Element("a", text, attrs);
    /// <summary><c>&lt;a&gt;</c> with text, and values and elements in the holes: a link.</summary>
    public Written a([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("a", ref text, attrs);
    /// <summary>Opens <c>&lt;a&gt;</c>, for a <c>using</c> block: a link.</summary>
    public Tag a(params ReadOnlySpan<Attr> attrs) => Open("a", attrs);

    /// <summary><c>&lt;span&gt;</c> with text: a piece of text with no meaning of its own.</summary>
    public Written span(string? text, params ReadOnlySpan<Attr> attrs) => Element("span", text, attrs);
    /// <summary><c>&lt;span&gt;</c> with text, and values and elements in the holes: a piece of text with no meaning of its own.</summary>
    public Written span([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("span", ref text, attrs);
    /// <summary>Opens <c>&lt;span&gt;</c>, for a <c>using</c> block: a piece of text with no meaning of its own.</summary>
    public Tag span(params ReadOnlySpan<Attr> attrs) => Open("span", attrs);

    /// <summary><c>&lt;strong&gt;</c> with text: important text, usually bold.</summary>
    public Written strong(string? text, params ReadOnlySpan<Attr> attrs) => Element("strong", text, attrs);
    /// <summary><c>&lt;strong&gt;</c> with text, and values and elements in the holes: important text, usually bold.</summary>
    public Written strong([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("strong", ref text, attrs);
    /// <summary>Opens <c>&lt;strong&gt;</c>, for a <c>using</c> block: important text, usually bold.</summary>
    public Tag strong(params ReadOnlySpan<Attr> attrs) => Open("strong", attrs);

    /// <summary><c>&lt;em&gt;</c> with text: stressed text, usually italic.</summary>
    public Written em(string? text, params ReadOnlySpan<Attr> attrs) => Element("em", text, attrs);
    /// <summary><c>&lt;em&gt;</c> with text, and values and elements in the holes: stressed text, usually italic.</summary>
    public Written em([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("em", ref text, attrs);
    /// <summary>Opens <c>&lt;em&gt;</c>, for a <c>using</c> block: stressed text, usually italic.</summary>
    public Tag em(params ReadOnlySpan<Attr> attrs) => Open("em", attrs);

    /// <summary><c>&lt;b&gt;</c> with text: bold, without extra importance.</summary>
    public Written b(string? text, params ReadOnlySpan<Attr> attrs) => Element("b", text, attrs);
    /// <summary><c>&lt;b&gt;</c> with text, and values and elements in the holes: bold, without extra importance.</summary>
    public Written b([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("b", ref text, attrs);
    /// <summary>Opens <c>&lt;b&gt;</c>, for a <c>using</c> block: bold, without extra importance.</summary>
    public Tag b(params ReadOnlySpan<Attr> attrs) => Open("b", attrs);

    /// <summary><c>&lt;i&gt;</c> with text: italic, such as a term or an icon.</summary>
    public Written i(string? text, params ReadOnlySpan<Attr> attrs) => Element("i", text, attrs);
    /// <summary><c>&lt;i&gt;</c> with text, and values and elements in the holes: italic, such as a term or an icon.</summary>
    public Written i([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("i", ref text, attrs);
    /// <summary>Opens <c>&lt;i&gt;</c>, for a <c>using</c> block: italic, such as a term or an icon.</summary>
    public Tag i(params ReadOnlySpan<Attr> attrs) => Open("i", attrs);

    /// <summary><c>&lt;u&gt;</c> with text: underlined.</summary>
    public Written u(string? text, params ReadOnlySpan<Attr> attrs) => Element("u", text, attrs);
    /// <summary><c>&lt;u&gt;</c> with text, and values and elements in the holes: underlined.</summary>
    public Written u([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("u", ref text, attrs);
    /// <summary>Opens <c>&lt;u&gt;</c>, for a <c>using</c> block: underlined.</summary>
    public Tag u(params ReadOnlySpan<Attr> attrs) => Open("u", attrs);

    /// <summary><c>&lt;s&gt;</c> with text: no longer right, such as an old price.</summary>
    public Written s(string? text, params ReadOnlySpan<Attr> attrs) => Element("s", text, attrs);
    /// <summary><c>&lt;s&gt;</c> with text, and values and elements in the holes: no longer right, such as an old price.</summary>
    public Written s([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("s", ref text, attrs);
    /// <summary>Opens <c>&lt;s&gt;</c>, for a <c>using</c> block: no longer right, such as an old price.</summary>
    public Tag s(params ReadOnlySpan<Attr> attrs) => Open("s", attrs);

    /// <summary><c>&lt;small&gt;</c> with text: small print.</summary>
    public Written small(string? text, params ReadOnlySpan<Attr> attrs) => Element("small", text, attrs);
    /// <summary><c>&lt;small&gt;</c> with text, and values and elements in the holes: small print.</summary>
    public Written small([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("small", ref text, attrs);
    /// <summary>Opens <c>&lt;small&gt;</c>, for a <c>using</c> block: small print.</summary>
    public Tag small(params ReadOnlySpan<Attr> attrs) => Open("small", attrs);

    /// <summary><c>&lt;mark&gt;</c> with text: highlighted.</summary>
    public Written mark(string? text, params ReadOnlySpan<Attr> attrs) => Element("mark", text, attrs);
    /// <summary><c>&lt;mark&gt;</c> with text, and values and elements in the holes: highlighted.</summary>
    public Written mark([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("mark", ref text, attrs);
    /// <summary>Opens <c>&lt;mark&gt;</c>, for a <c>using</c> block: highlighted.</summary>
    public Tag mark(params ReadOnlySpan<Attr> attrs) => Open("mark", attrs);

    /// <summary><c>&lt;abbr&gt;</c> with text: an abbreviation. Its title says what it stands for.</summary>
    public Written abbr(string? text, params ReadOnlySpan<Attr> attrs) => Element("abbr", text, attrs);
    /// <summary><c>&lt;abbr&gt;</c> with text, and values and elements in the holes: an abbreviation. Its title says what it stands for.</summary>
    public Written abbr([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("abbr", ref text, attrs);
    /// <summary>Opens <c>&lt;abbr&gt;</c>, for a <c>using</c> block: an abbreviation. Its title says what it stands for.</summary>
    public Tag abbr(params ReadOnlySpan<Attr> attrs) => Open("abbr", attrs);

    /// <summary><c>&lt;cite&gt;</c> with text: the title of a book, film or other work.</summary>
    public Written cite(string? text, params ReadOnlySpan<Attr> attrs) => Element("cite", text, attrs);
    /// <summary><c>&lt;cite&gt;</c> with text, and values and elements in the holes: the title of a book, film or other work.</summary>
    public Written cite([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("cite", ref text, attrs);
    /// <summary>Opens <c>&lt;cite&gt;</c>, for a <c>using</c> block: the title of a book, film or other work.</summary>
    public Tag cite(params ReadOnlySpan<Attr> attrs) => Open("cite", attrs);

    /// <summary><c>&lt;q&gt;</c> with text: a short quotation. The browser adds the quotation marks.</summary>
    public Written q(string? text, params ReadOnlySpan<Attr> attrs) => Element("q", text, attrs);
    /// <summary><c>&lt;q&gt;</c> with text, and values and elements in the holes: a short quotation. The browser adds the quotation marks.</summary>
    public Written q([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("q", ref text, attrs);
    /// <summary>Opens <c>&lt;q&gt;</c>, for a <c>using</c> block: a short quotation. The browser adds the quotation marks.</summary>
    public Tag q(params ReadOnlySpan<Attr> attrs) => Open("q", attrs);

    /// <summary><c>&lt;dfn&gt;</c> with text: a term where it's defined.</summary>
    public Written dfn(string? text, params ReadOnlySpan<Attr> attrs) => Element("dfn", text, attrs);
    /// <summary><c>&lt;dfn&gt;</c> with text, and values and elements in the holes: a term where it's defined.</summary>
    public Written dfn([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("dfn", ref text, attrs);
    /// <summary>Opens <c>&lt;dfn&gt;</c>, for a <c>using</c> block: a term where it's defined.</summary>
    public Tag dfn(params ReadOnlySpan<Attr> attrs) => Open("dfn", attrs);

    /// <summary><c>&lt;code&gt;</c> with text: code.</summary>
    public Written code(string? text, params ReadOnlySpan<Attr> attrs) => Element("code", text, attrs);
    /// <summary><c>&lt;code&gt;</c> with text, and values and elements in the holes: code.</summary>
    public Written code([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("code", ref text, attrs);
    /// <summary>Opens <c>&lt;code&gt;</c>, for a <c>using</c> block: code.</summary>
    public Tag code(params ReadOnlySpan<Attr> attrs) => Open("code", attrs);

    /// <summary><c>&lt;kbd&gt;</c> with text: a key to press.</summary>
    public Written kbd(string? text, params ReadOnlySpan<Attr> attrs) => Element("kbd", text, attrs);
    /// <summary><c>&lt;kbd&gt;</c> with text, and values and elements in the holes: a key to press.</summary>
    public Written kbd([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("kbd", ref text, attrs);
    /// <summary>Opens <c>&lt;kbd&gt;</c>, for a <c>using</c> block: a key to press.</summary>
    public Tag kbd(params ReadOnlySpan<Attr> attrs) => Open("kbd", attrs);

    /// <summary><c>&lt;samp&gt;</c> with text: a program's output.</summary>
    public Written samp(string? text, params ReadOnlySpan<Attr> attrs) => Element("samp", text, attrs);
    /// <summary><c>&lt;samp&gt;</c> with text, and values and elements in the holes: a program's output.</summary>
    public Written samp([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("samp", ref text, attrs);
    /// <summary>Opens <c>&lt;samp&gt;</c>, for a <c>using</c> block: a program's output.</summary>
    public Tag samp(params ReadOnlySpan<Attr> attrs) => Open("samp", attrs);

    /// <summary><c>&lt;var&gt;</c> with text: a variable.</summary>
    public Written @var(string? text, params ReadOnlySpan<Attr> attrs) => Element("var", text, attrs);
    /// <summary><c>&lt;var&gt;</c> with text, and values and elements in the holes: a variable.</summary>
    public Written @var([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("var", ref text, attrs);
    /// <summary>Opens <c>&lt;var&gt;</c>, for a <c>using</c> block: a variable.</summary>
    public Tag @var(params ReadOnlySpan<Attr> attrs) => Open("var", attrs);

    /// <summary><c>&lt;sub&gt;</c> with text: lowered text, as in H2O.</summary>
    public Written sub(string? text, params ReadOnlySpan<Attr> attrs) => Element("sub", text, attrs);
    /// <summary><c>&lt;sub&gt;</c> with text, and values and elements in the holes: lowered text, as in H2O.</summary>
    public Written sub([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("sub", ref text, attrs);
    /// <summary>Opens <c>&lt;sub&gt;</c>, for a <c>using</c> block: lowered text, as in H2O.</summary>
    public Tag sub(params ReadOnlySpan<Attr> attrs) => Open("sub", attrs);

    /// <summary><c>&lt;sup&gt;</c> with text: raised text, as in x2.</summary>
    public Written sup(string? text, params ReadOnlySpan<Attr> attrs) => Element("sup", text, attrs);
    /// <summary><c>&lt;sup&gt;</c> with text, and values and elements in the holes: raised text, as in x2.</summary>
    public Written sup([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("sup", ref text, attrs);
    /// <summary>Opens <c>&lt;sup&gt;</c>, for a <c>using</c> block: raised text, as in x2.</summary>
    public Tag sup(params ReadOnlySpan<Attr> attrs) => Open("sup", attrs);

    /// <summary><c>&lt;time&gt;</c> with text: a date or time. _datetime gives it in a form programs can read.</summary>
    public Written time(string? text, params ReadOnlySpan<Attr> attrs) => Element("time", text, attrs);
    /// <summary><c>&lt;time&gt;</c> with text, and values and elements in the holes: a date or time. _datetime gives it in a form programs can read.</summary>
    public Written time([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("time", ref text, attrs);
    /// <summary>Opens <c>&lt;time&gt;</c>, for a <c>using</c> block: a date or time. _datetime gives it in a form programs can read.</summary>
    public Tag time(params ReadOnlySpan<Attr> attrs) => Open("time", attrs);

    /// <summary><c>&lt;data&gt;</c> with text: text with a value that programs can read.</summary>
    public Written data(string? text, params ReadOnlySpan<Attr> attrs) => Element("data", text, attrs);
    /// <summary><c>&lt;data&gt;</c> with text, and values and elements in the holes: text with a value that programs can read.</summary>
    public Written data([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("data", ref text, attrs);
    /// <summary>Opens <c>&lt;data&gt;</c>, for a <c>using</c> block: text with a value that programs can read.</summary>
    public Tag data(params ReadOnlySpan<Attr> attrs) => Open("data", attrs);

    /// <summary><c>&lt;del&gt;</c> with text: deleted text.</summary>
    public Written del(string? text, params ReadOnlySpan<Attr> attrs) => Element("del", text, attrs);
    /// <summary><c>&lt;del&gt;</c> with text, and values and elements in the holes: deleted text.</summary>
    public Written del([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("del", ref text, attrs);
    /// <summary>Opens <c>&lt;del&gt;</c>, for a <c>using</c> block: deleted text.</summary>
    public Tag del(params ReadOnlySpan<Attr> attrs) => Open("del", attrs);

    /// <summary><c>&lt;ins&gt;</c> with text: inserted text.</summary>
    public Written ins(string? text, params ReadOnlySpan<Attr> attrs) => Element("ins", text, attrs);
    /// <summary><c>&lt;ins&gt;</c> with text, and values and elements in the holes: inserted text.</summary>
    public Written ins([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("ins", ref text, attrs);
    /// <summary>Opens <c>&lt;ins&gt;</c>, for a <c>using</c> block: inserted text.</summary>
    public Tag ins(params ReadOnlySpan<Attr> attrs) => Open("ins", attrs);

    /// <summary><c>&lt;bdi&gt;</c> with text: text whose direction is worked out on its own, such as a user name.</summary>
    public Written bdi(string? text, params ReadOnlySpan<Attr> attrs) => Element("bdi", text, attrs);
    /// <summary><c>&lt;bdi&gt;</c> with text, and values and elements in the holes: text whose direction is worked out on its own, such as a user name.</summary>
    public Written bdi([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("bdi", ref text, attrs);
    /// <summary>Opens <c>&lt;bdi&gt;</c>, for a <c>using</c> block: text whose direction is worked out on its own, such as a user name.</summary>
    public Tag bdi(params ReadOnlySpan<Attr> attrs) => Open("bdi", attrs);

    /// <summary><c>&lt;bdo&gt;</c> with text: text in the direction you give.</summary>
    public Written bdo(string? text, params ReadOnlySpan<Attr> attrs) => Element("bdo", text, attrs);
    /// <summary><c>&lt;bdo&gt;</c> with text, and values and elements in the holes: text in the direction you give.</summary>
    public Written bdo([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("bdo", ref text, attrs);
    /// <summary>Opens <c>&lt;bdo&gt;</c>, for a <c>using</c> block: text in the direction you give.</summary>
    public Tag bdo(params ReadOnlySpan<Attr> attrs) => Open("bdo", attrs);

    /// <summary><c>&lt;ruby&gt;</c> with text: text with its pronunciation above it.</summary>
    public Written ruby(string? text, params ReadOnlySpan<Attr> attrs) => Element("ruby", text, attrs);
    /// <summary><c>&lt;ruby&gt;</c> with text, and values and elements in the holes: text with its pronunciation above it.</summary>
    public Written ruby([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("ruby", ref text, attrs);
    /// <summary>Opens <c>&lt;ruby&gt;</c>, for a <c>using</c> block: text with its pronunciation above it.</summary>
    public Tag ruby(params ReadOnlySpan<Attr> attrs) => Open("ruby", attrs);

    /// <summary><c>&lt;rt&gt;</c> with text: the pronunciation in a ruby.</summary>
    public Written rt(string? text, params ReadOnlySpan<Attr> attrs) => Element("rt", text, attrs);
    /// <summary><c>&lt;rt&gt;</c> with text, and values and elements in the holes: the pronunciation in a ruby.</summary>
    public Written rt([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("rt", ref text, attrs);
    /// <summary>Opens <c>&lt;rt&gt;</c>, for a <c>using</c> block: the pronunciation in a ruby.</summary>
    public Tag rt(params ReadOnlySpan<Attr> attrs) => Open("rt", attrs);

    /// <summary><c>&lt;rp&gt;</c> with text: a bracket around an rt, for browsers without ruby.</summary>
    public Written rp(string? text, params ReadOnlySpan<Attr> attrs) => Element("rp", text, attrs);
    /// <summary><c>&lt;rp&gt;</c> with text, and values and elements in the holes: a bracket around an rt, for browsers without ruby.</summary>
    public Written rp([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("rp", ref text, attrs);
    /// <summary>Opens <c>&lt;rp&gt;</c>, for a <c>using</c> block: a bracket around an rt, for browsers without ruby.</summary>
    public Tag rp(params ReadOnlySpan<Attr> attrs) => Open("rp", attrs);

    /// <summary><c>&lt;br&gt;</c>: a line break.</summary>
    public Written br(params ReadOnlySpan<Attr> attrs) => Void("br", attrs);

    /// <summary><c>&lt;wbr&gt;</c>: a place where a long word may break.</summary>
    public Written wbr(params ReadOnlySpan<Attr> attrs) => Void("wbr", attrs);

    // Pictures, sound and embedded pages

    /// <summary><c>&lt;img&gt;</c>: a picture. _alt describes it.</summary>
    public Written img(params ReadOnlySpan<Attr> attrs) => Void("img", attrs);

    /// <summary><c>&lt;picture&gt;</c> with text: a picture with several sources.</summary>
    public Written picture(string? text, params ReadOnlySpan<Attr> attrs) => Element("picture", text, attrs);
    /// <summary><c>&lt;picture&gt;</c> with text, and values and elements in the holes: a picture with several sources.</summary>
    public Written picture([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("picture", ref text, attrs);
    /// <summary>Opens <c>&lt;picture&gt;</c>, for a <c>using</c> block: a picture with several sources.</summary>
    public Tag picture(params ReadOnlySpan<Attr> attrs) => Open("picture", attrs);

    /// <summary><c>&lt;source&gt;</c>: one source of a picture, audio or video.</summary>
    public Written source(params ReadOnlySpan<Attr> attrs) => Void("source", attrs);

    /// <summary><c>&lt;audio&gt;</c> with text: a sound player.</summary>
    public Written audio(string? text, params ReadOnlySpan<Attr> attrs) => Element("audio", text, attrs);
    /// <summary><c>&lt;audio&gt;</c> with text, and values and elements in the holes: a sound player.</summary>
    public Written audio([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("audio", ref text, attrs);
    /// <summary>Opens <c>&lt;audio&gt;</c>, for a <c>using</c> block: a sound player.</summary>
    public Tag audio(params ReadOnlySpan<Attr> attrs) => Open("audio", attrs);

    /// <summary><c>&lt;video&gt;</c> with text: a video player.</summary>
    public Written video(string? text, params ReadOnlySpan<Attr> attrs) => Element("video", text, attrs);
    /// <summary><c>&lt;video&gt;</c> with text, and values and elements in the holes: a video player.</summary>
    public Written video([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("video", ref text, attrs);
    /// <summary>Opens <c>&lt;video&gt;</c>, for a <c>using</c> block: a video player.</summary>
    public Tag video(params ReadOnlySpan<Attr> attrs) => Open("video", attrs);

    /// <summary><c>&lt;track&gt;</c>: subtitles for a video.</summary>
    public Written track(params ReadOnlySpan<Attr> attrs) => Void("track", attrs);

    /// <summary><c>&lt;canvas&gt;</c> with text: an area that JavaScript draws on.</summary>
    public Written canvas(string? text, params ReadOnlySpan<Attr> attrs) => Element("canvas", text, attrs);
    /// <summary><c>&lt;canvas&gt;</c> with text, and values and elements in the holes: an area that JavaScript draws on.</summary>
    public Written canvas([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("canvas", ref text, attrs);
    /// <summary>Opens <c>&lt;canvas&gt;</c>, for a <c>using</c> block: an area that JavaScript draws on.</summary>
    public Tag canvas(params ReadOnlySpan<Attr> attrs) => Open("canvas", attrs);

    /// <summary><c>&lt;svg&gt;</c> with text: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Written svg(string? text, params ReadOnlySpan<Attr> attrs) => Element("svg", text, attrs);
    /// <summary><c>&lt;svg&gt;</c> with text, and values and elements in the holes: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Written svg([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("svg", ref text, attrs);
    /// <summary>Opens <c>&lt;svg&gt;</c>, for a <c>using</c> block: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Tag svg(params ReadOnlySpan<Attr> attrs) => Open("svg", attrs);

    /// <summary><c>&lt;math&gt;</c> with text: a formula, in MathML.</summary>
    public Written math(string? text, params ReadOnlySpan<Attr> attrs) => Element("math", text, attrs);
    /// <summary><c>&lt;math&gt;</c> with text, and values and elements in the holes: a formula, in MathML.</summary>
    public Written math([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("math", ref text, attrs);
    /// <summary>Opens <c>&lt;math&gt;</c>, for a <c>using</c> block: a formula, in MathML.</summary>
    public Tag math(params ReadOnlySpan<Attr> attrs) => Open("math", attrs);

    /// <summary><c>&lt;map&gt;</c> with text: clickable areas on a picture.</summary>
    public Written map(string? text, params ReadOnlySpan<Attr> attrs) => Element("map", text, attrs);
    /// <summary><c>&lt;map&gt;</c> with text, and values and elements in the holes: clickable areas on a picture.</summary>
    public Written map([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("map", ref text, attrs);
    /// <summary>Opens <c>&lt;map&gt;</c>, for a <c>using</c> block: clickable areas on a picture.</summary>
    public Tag map(params ReadOnlySpan<Attr> attrs) => Open("map", attrs);

    /// <summary><c>&lt;area&gt;</c>: one area in a map.</summary>
    public Written area(params ReadOnlySpan<Attr> attrs) => Void("area", attrs);

    /// <summary><c>&lt;iframe&gt;</c>: another page inside this one.</summary>
    public Written iframe(params ReadOnlySpan<Attr> attrs) => Element("iframe", null, attrs);

    /// <summary><c>&lt;embed&gt;</c>: content shown by a plug-in.</summary>
    public Written embed(params ReadOnlySpan<Attr> attrs) => Void("embed", attrs);

    /// <summary><c>&lt;object&gt;</c> with text: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Written @object(string? text, params ReadOnlySpan<Attr> attrs) => Element("object", text, attrs);
    /// <summary><c>&lt;object&gt;</c> with text, and values and elements in the holes: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Written @object([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("object", ref text, attrs);
    /// <summary>Opens <c>&lt;object&gt;</c>, for a <c>using</c> block: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Tag @object(params ReadOnlySpan<Attr> attrs) => Open("object", attrs);

    // Tables

    /// <summary><c>&lt;table&gt;</c> with text: a table.</summary>
    public Written table(string? text, params ReadOnlySpan<Attr> attrs) => Element("table", text, attrs);
    /// <summary><c>&lt;table&gt;</c> with text, and values and elements in the holes: a table.</summary>
    public Written table([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("table", ref text, attrs);
    /// <summary>Opens <c>&lt;table&gt;</c>, for a <c>using</c> block: a table.</summary>
    public Tag table(params ReadOnlySpan<Attr> attrs) => Open("table", attrs);

    /// <summary><c>&lt;caption&gt;</c> with text: the table's title.</summary>
    public Written caption(string? text, params ReadOnlySpan<Attr> attrs) => Element("caption", text, attrs);
    /// <summary><c>&lt;caption&gt;</c> with text, and values and elements in the holes: the table's title.</summary>
    public Written caption([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("caption", ref text, attrs);
    /// <summary>Opens <c>&lt;caption&gt;</c>, for a <c>using</c> block: the table's title.</summary>
    public Tag caption(params ReadOnlySpan<Attr> attrs) => Open("caption", attrs);

    /// <summary><c>&lt;colgroup&gt;</c> with text: a group of columns.</summary>
    public Written colgroup(string? text, params ReadOnlySpan<Attr> attrs) => Element("colgroup", text, attrs);
    /// <summary><c>&lt;colgroup&gt;</c> with text, and values and elements in the holes: a group of columns.</summary>
    public Written colgroup([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("colgroup", ref text, attrs);
    /// <summary>Opens <c>&lt;colgroup&gt;</c>, for a <c>using</c> block: a group of columns.</summary>
    public Tag colgroup(params ReadOnlySpan<Attr> attrs) => Open("colgroup", attrs);

    /// <summary><c>&lt;col&gt;</c>: one or more columns in a colgroup.</summary>
    public Written col(params ReadOnlySpan<Attr> attrs) => Void("col", attrs);

    /// <summary><c>&lt;thead&gt;</c> with text: the heading rows.</summary>
    public Written thead(string? text, params ReadOnlySpan<Attr> attrs) => Element("thead", text, attrs);
    /// <summary><c>&lt;thead&gt;</c> with text, and values and elements in the holes: the heading rows.</summary>
    public Written thead([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("thead", ref text, attrs);
    /// <summary>Opens <c>&lt;thead&gt;</c>, for a <c>using</c> block: the heading rows.</summary>
    public Tag thead(params ReadOnlySpan<Attr> attrs) => Open("thead", attrs);

    /// <summary><c>&lt;tbody&gt;</c> with text: the rows.</summary>
    public Written tbody(string? text, params ReadOnlySpan<Attr> attrs) => Element("tbody", text, attrs);
    /// <summary><c>&lt;tbody&gt;</c> with text, and values and elements in the holes: the rows.</summary>
    public Written tbody([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("tbody", ref text, attrs);
    /// <summary>Opens <c>&lt;tbody&gt;</c>, for a <c>using</c> block: the rows.</summary>
    public Tag tbody(params ReadOnlySpan<Attr> attrs) => Open("tbody", attrs);

    /// <summary><c>&lt;tfoot&gt;</c> with text: the closing rows, such as totals.</summary>
    public Written tfoot(string? text, params ReadOnlySpan<Attr> attrs) => Element("tfoot", text, attrs);
    /// <summary><c>&lt;tfoot&gt;</c> with text, and values and elements in the holes: the closing rows, such as totals.</summary>
    public Written tfoot([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("tfoot", ref text, attrs);
    /// <summary>Opens <c>&lt;tfoot&gt;</c>, for a <c>using</c> block: the closing rows, such as totals.</summary>
    public Tag tfoot(params ReadOnlySpan<Attr> attrs) => Open("tfoot", attrs);

    /// <summary><c>&lt;tr&gt;</c> with text: a row.</summary>
    public Written tr(string? text, params ReadOnlySpan<Attr> attrs) => Element("tr", text, attrs);
    /// <summary><c>&lt;tr&gt;</c> with text, and values and elements in the holes: a row.</summary>
    public Written tr([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("tr", ref text, attrs);
    /// <summary>Opens <c>&lt;tr&gt;</c>, for a <c>using</c> block: a row.</summary>
    public Tag tr(params ReadOnlySpan<Attr> attrs) => Open("tr", attrs);

    /// <summary><c>&lt;th&gt;</c> with text: a heading cell.</summary>
    public Written th(string? text, params ReadOnlySpan<Attr> attrs) => Element("th", text, attrs);
    /// <summary><c>&lt;th&gt;</c> with text, and values and elements in the holes: a heading cell.</summary>
    public Written th([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("th", ref text, attrs);
    /// <summary>Opens <c>&lt;th&gt;</c>, for a <c>using</c> block: a heading cell.</summary>
    public Tag th(params ReadOnlySpan<Attr> attrs) => Open("th", attrs);

    /// <summary><c>&lt;td&gt;</c> with text: a cell.</summary>
    public Written td(string? text, params ReadOnlySpan<Attr> attrs) => Element("td", text, attrs);
    /// <summary><c>&lt;td&gt;</c> with text, and values and elements in the holes: a cell.</summary>
    public Written td([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("td", ref text, attrs);
    /// <summary>Opens <c>&lt;td&gt;</c>, for a <c>using</c> block: a cell.</summary>
    public Tag td(params ReadOnlySpan<Attr> attrs) => Open("td", attrs);

    // Forms

    /// <summary><c>&lt;form&gt;</c> with text: a form.</summary>
    public Written form(string? text, params ReadOnlySpan<Attr> attrs) => Element("form", text, attrs);
    /// <summary><c>&lt;form&gt;</c> with text, and values and elements in the holes: a form.</summary>
    public Written form([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("form", ref text, attrs);
    /// <summary>Opens <c>&lt;form&gt;</c>, for a <c>using</c> block: a form.</summary>
    public Tag form(params ReadOnlySpan<Attr> attrs) => Open("form", attrs);

    /// <summary><c>&lt;label&gt;</c> with text: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Written label(string? text, params ReadOnlySpan<Attr> attrs) => Element("label", text, attrs);
    /// <summary><c>&lt;label&gt;</c> with text, and values and elements in the holes: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Written label([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("label", ref text, attrs);
    /// <summary>Opens <c>&lt;label&gt;</c>, for a <c>using</c> block: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Tag label(params ReadOnlySpan<Attr> attrs) => Open("label", attrs);

    /// <summary><c>&lt;input&gt;</c>: a field. _type says which kind.</summary>
    public Written input(params ReadOnlySpan<Attr> attrs) => Void("input", attrs);

    /// <summary><c>&lt;button&gt;</c> with text: a button. Inside a form it submits, unless _type("button").</summary>
    public Written button(string? text, params ReadOnlySpan<Attr> attrs) => Element("button", text, attrs);
    /// <summary><c>&lt;button&gt;</c> with text, and values and elements in the holes: a button. Inside a form it submits, unless _type("button").</summary>
    public Written button([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("button", ref text, attrs);
    /// <summary>Opens <c>&lt;button&gt;</c>, for a <c>using</c> block: a button. Inside a form it submits, unless _type("button").</summary>
    public Tag button(params ReadOnlySpan<Attr> attrs) => Open("button", attrs);

    /// <summary><c>&lt;textarea&gt;</c>: a field for several lines. The text is its value.</summary>
    public Written textarea(string? text, params ReadOnlySpan<Attr> attrs) => Verbatim("textarea", text, attrs);
    /// <summary><c>&lt;textarea&gt;</c>, with values in the holes: a field for several lines. The text is its value.</summary>
    public Written textarea([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Verbatim("textarea", ref text, attrs);
    /// <summary><c>&lt;textarea&gt;</c>, empty: a field for several lines. The text is its value.</summary>
    public Written textarea(params ReadOnlySpan<Attr> attrs) => Verbatim("textarea", null, attrs);

    /// <summary><c>&lt;select&gt;</c> with text: a list to choose from.</summary>
    public Written select(string? text, params ReadOnlySpan<Attr> attrs) => Element("select", text, attrs);
    /// <summary><c>&lt;select&gt;</c> with text, and values and elements in the holes: a list to choose from.</summary>
    public Written select([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("select", ref text, attrs);
    /// <summary>Opens <c>&lt;select&gt;</c>, for a <c>using</c> block: a list to choose from.</summary>
    public Tag select(params ReadOnlySpan<Attr> attrs) => Open("select", attrs);

    /// <summary><c>&lt;option&gt;</c> with text: a choice in a select.</summary>
    public Written option(string? text, params ReadOnlySpan<Attr> attrs) => Element("option", text, attrs);
    /// <summary><c>&lt;option&gt;</c> with text, and values and elements in the holes: a choice in a select.</summary>
    public Written option([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("option", ref text, attrs);
    /// <summary>Opens <c>&lt;option&gt;</c>, for a <c>using</c> block: a choice in a select.</summary>
    public Tag option(params ReadOnlySpan<Attr> attrs) => Open("option", attrs);

    /// <summary><c>&lt;optgroup&gt;</c> with text: a group of choices in a select.</summary>
    public Written optgroup(string? text, params ReadOnlySpan<Attr> attrs) => Element("optgroup", text, attrs);
    /// <summary><c>&lt;optgroup&gt;</c> with text, and values and elements in the holes: a group of choices in a select.</summary>
    public Written optgroup([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("optgroup", ref text, attrs);
    /// <summary>Opens <c>&lt;optgroup&gt;</c>, for a <c>using</c> block: a group of choices in a select.</summary>
    public Tag optgroup(params ReadOnlySpan<Attr> attrs) => Open("optgroup", attrs);

    /// <summary><c>&lt;selectedcontent&gt;</c>: in a customized select, a copy of the chosen option.</summary>
    public Written selectedcontent(params ReadOnlySpan<Attr> attrs) => Element("selectedcontent", null, attrs);

    /// <summary><c>&lt;datalist&gt;</c> with text: suggestions for an input. _list on the input is this element's id.</summary>
    public Written datalist(string? text, params ReadOnlySpan<Attr> attrs) => Element("datalist", text, attrs);
    /// <summary><c>&lt;datalist&gt;</c> with text, and values and elements in the holes: suggestions for an input. _list on the input is this element's id.</summary>
    public Written datalist([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("datalist", ref text, attrs);
    /// <summary>Opens <c>&lt;datalist&gt;</c>, for a <c>using</c> block: suggestions for an input. _list on the input is this element's id.</summary>
    public Tag datalist(params ReadOnlySpan<Attr> attrs) => Open("datalist", attrs);

    /// <summary><c>&lt;fieldset&gt;</c> with text: a group of fields.</summary>
    public Written fieldset(string? text, params ReadOnlySpan<Attr> attrs) => Element("fieldset", text, attrs);
    /// <summary><c>&lt;fieldset&gt;</c> with text, and values and elements in the holes: a group of fields.</summary>
    public Written fieldset([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("fieldset", ref text, attrs);
    /// <summary>Opens <c>&lt;fieldset&gt;</c>, for a <c>using</c> block: a group of fields.</summary>
    public Tag fieldset(params ReadOnlySpan<Attr> attrs) => Open("fieldset", attrs);

    /// <summary><c>&lt;legend&gt;</c> with text: the title of a fieldset.</summary>
    public Written legend(string? text, params ReadOnlySpan<Attr> attrs) => Element("legend", text, attrs);
    /// <summary><c>&lt;legend&gt;</c> with text, and values and elements in the holes: the title of a fieldset.</summary>
    public Written legend([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("legend", ref text, attrs);
    /// <summary>Opens <c>&lt;legend&gt;</c>, for a <c>using</c> block: the title of a fieldset.</summary>
    public Tag legend(params ReadOnlySpan<Attr> attrs) => Open("legend", attrs);

    /// <summary><c>&lt;output&gt;</c> with text: the result of a calculation.</summary>
    public Written output(string? text, params ReadOnlySpan<Attr> attrs) => Element("output", text, attrs);
    /// <summary><c>&lt;output&gt;</c> with text, and values and elements in the holes: the result of a calculation.</summary>
    public Written output([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("output", ref text, attrs);
    /// <summary>Opens <c>&lt;output&gt;</c>, for a <c>using</c> block: the result of a calculation.</summary>
    public Tag output(params ReadOnlySpan<Attr> attrs) => Open("output", attrs);

    /// <summary><c>&lt;progress&gt;</c> with text: how far a task has come.</summary>
    public Written progress(string? text, params ReadOnlySpan<Attr> attrs) => Element("progress", text, attrs);
    /// <summary><c>&lt;progress&gt;</c> with text, and values and elements in the holes: how far a task has come.</summary>
    public Written progress([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("progress", ref text, attrs);
    /// <summary>Opens <c>&lt;progress&gt;</c>, for a <c>using</c> block: how far a task has come.</summary>
    public Tag progress(params ReadOnlySpan<Attr> attrs) => Open("progress", attrs);

    /// <summary><c>&lt;meter&gt;</c> with text: a measurement within a range, such as disk space.</summary>
    public Written meter(string? text, params ReadOnlySpan<Attr> attrs) => Element("meter", text, attrs);
    /// <summary><c>&lt;meter&gt;</c> with text, and values and elements in the holes: a measurement within a range, such as disk space.</summary>
    public Written meter([InterpolatedStringHandlerArgument("")] scoped ref Content text, params ReadOnlySpan<Attr> attrs) => Element("meter", ref text, attrs);
    /// <summary>Opens <c>&lt;meter&gt;</c>, for a <c>using</c> block: a measurement within a range, such as disk space.</summary>
    public Tag meter(params ReadOnlySpan<Attr> attrs) => Open("meter", attrs);
}
