using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Codezerg.DirectHtml;

// Written by tools/elements.cs from tools/elements.txt. Change those, not this file.
//
// Every element of the HTML Standard. What follows the name says what is written:
//   h.p("text")                        complete: <p>text</p>
//   h.p(_id("a"), "text")              with an attribute, or several: h.p([_id("a"), _class("b")], "text")
//   h.p(_id("a"), $"text {h.b("x")}")  with values and elements in the holes
//   using (h.p(_id("a"))) { }          no text: open until the end of the block
// Elements that can't have content (img, input) are complete without text.
public sealed partial class Html
{
    // The page

    /// <summary><c>&lt;title&gt;</c> with text: the page's name, shown in the browser tab.</summary>
    public Written title(string? text) => Element("title", default, text);
    /// <summary><c>&lt;title&gt;</c> with an attribute and text: the page's name, shown in the browser tab.</summary>
    public Written title(Attr attr, string? text) => Element("title", new(in attr), text);
    /// <summary><c>&lt;title&gt;</c> with attributes and text: the page's name, shown in the browser tab.</summary>
    public Written title(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("title", attrs, text);
    /// <summary><c>&lt;title&gt;</c> with text, and values in the holes: the page's name, shown in the browser tab.</summary>
    public Written title([InterpolatedStringHandlerArgument("")] Content<Elements.Title> text) => text.End();
    /// <summary><c>&lt;title&gt;</c> with an attribute and text, and values in the holes: the page's name, shown in the browser tab.</summary>
    public Written title(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Title> text) => text.End();
    /// <summary><c>&lt;title&gt;</c> with attributes and text, and values in the holes: the page's name, shown in the browser tab.</summary>
    public Written title(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Title> text) => text.End();

    /// <summary><c>&lt;base&gt;</c>: the URL that relative links start from.</summary>
    public Written @base(params ReadOnlySpan<Attr> attrs) => Void("base", attrs);

    /// <summary><c>&lt;link&gt;</c>: a stylesheet, an icon or another related file.</summary>
    public Written link(params ReadOnlySpan<Attr> attrs) => Void("link", attrs);

    /// <summary><c>&lt;meta&gt;</c>: information about the page, such as its description.</summary>
    public Written meta(params ReadOnlySpan<Attr> attrs) => Void("meta", attrs);

    /// <summary><c>&lt;noscript&gt;</c> with text: shown when JavaScript is off.</summary>
    public Written noscript(string? text) => Element("noscript", default, text);
    /// <summary><c>&lt;noscript&gt;</c> with an attribute and text: shown when JavaScript is off.</summary>
    public Written noscript(Attr attr, string? text) => Element("noscript", new(in attr), text);
    /// <summary><c>&lt;noscript&gt;</c> with attributes and text: shown when JavaScript is off.</summary>
    public Written noscript(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("noscript", attrs, text);
    /// <summary><c>&lt;noscript&gt;</c> with text, and values and elements in the holes: shown when JavaScript is off.</summary>
    public Written noscript([InterpolatedStringHandlerArgument("")] Content<Elements.Noscript> text) => text.End();
    /// <summary><c>&lt;noscript&gt;</c> with an attribute and text, and values and elements in the holes: shown when JavaScript is off.</summary>
    public Written noscript(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Noscript> text) => text.End();
    /// <summary><c>&lt;noscript&gt;</c> with attributes and text, and values and elements in the holes: shown when JavaScript is off.</summary>
    public Written noscript(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Noscript> text) => text.End();
    /// <summary>Opens <c>&lt;noscript&gt;</c>, for a <c>using</c> block: shown when JavaScript is off.</summary>
    public Tag noscript(params ReadOnlySpan<Attr> attrs) => Open("noscript", attrs);

    /// <summary><c>&lt;template&gt;</c> with text: markup that JavaScript or htmx uses later.</summary>
    public Written template(string? text) => Element("template", default, text);
    /// <summary><c>&lt;template&gt;</c> with an attribute and text: markup that JavaScript or htmx uses later.</summary>
    public Written template(Attr attr, string? text) => Element("template", new(in attr), text);
    /// <summary><c>&lt;template&gt;</c> with attributes and text: markup that JavaScript or htmx uses later.</summary>
    public Written template(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("template", attrs, text);
    /// <summary><c>&lt;template&gt;</c> with text, and values and elements in the holes: markup that JavaScript or htmx uses later.</summary>
    public Written template([InterpolatedStringHandlerArgument("")] Content<Elements.Template> text) => text.End();
    /// <summary><c>&lt;template&gt;</c> with an attribute and text, and values and elements in the holes: markup that JavaScript or htmx uses later.</summary>
    public Written template(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Template> text) => text.End();
    /// <summary><c>&lt;template&gt;</c> with attributes and text, and values and elements in the holes: markup that JavaScript or htmx uses later.</summary>
    public Written template(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Template> text) => text.End();
    /// <summary>Opens <c>&lt;template&gt;</c>, for a <c>using</c> block: markup that JavaScript or htmx uses later.</summary>
    public Tag template(params ReadOnlySpan<Attr> attrs) => Open("template", attrs);

    /// <summary><c>&lt;slot&gt;</c> with text: the place in a web component where the page's own content goes.</summary>
    public Written slot(string? text) => Element("slot", default, text);
    /// <summary><c>&lt;slot&gt;</c> with an attribute and text: the place in a web component where the page's own content goes.</summary>
    public Written slot(Attr attr, string? text) => Element("slot", new(in attr), text);
    /// <summary><c>&lt;slot&gt;</c> with attributes and text: the place in a web component where the page's own content goes.</summary>
    public Written slot(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("slot", attrs, text);
    /// <summary><c>&lt;slot&gt;</c> with text, and values and elements in the holes: the place in a web component where the page's own content goes.</summary>
    public Written slot([InterpolatedStringHandlerArgument("")] Content<Elements.Slot> text) => text.End();
    /// <summary><c>&lt;slot&gt;</c> with an attribute and text, and values and elements in the holes: the place in a web component where the page's own content goes.</summary>
    public Written slot(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Slot> text) => text.End();
    /// <summary><c>&lt;slot&gt;</c> with attributes and text, and values and elements in the holes: the place in a web component where the page's own content goes.</summary>
    public Written slot(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Slot> text) => text.End();
    /// <summary>Opens <c>&lt;slot&gt;</c>, for a <c>using</c> block: the place in a web component where the page's own content goes.</summary>
    public Tag slot(params ReadOnlySpan<Attr> attrs) => Open("slot", attrs);

    /// <summary><c>&lt;body&gt;</c> with text: what the page shows.</summary>
    public Written body(string? text) => Element("body", default, text);
    /// <summary><c>&lt;body&gt;</c> with an attribute and text: what the page shows.</summary>
    public Written body(Attr attr, string? text) => Element("body", new(in attr), text);
    /// <summary><c>&lt;body&gt;</c> with attributes and text: what the page shows.</summary>
    public Written body(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("body", attrs, text);
    /// <summary><c>&lt;body&gt;</c> with text, and values and elements in the holes: what the page shows.</summary>
    public Written body([InterpolatedStringHandlerArgument("")] Content<Elements.Body> text) => text.End();
    /// <summary><c>&lt;body&gt;</c> with an attribute and text, and values and elements in the holes: what the page shows.</summary>
    public Written body(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Body> text) => text.End();
    /// <summary><c>&lt;body&gt;</c> with attributes and text, and values and elements in the holes: what the page shows.</summary>
    public Written body(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Body> text) => text.End();
    /// <summary>Opens <c>&lt;body&gt;</c>, for a <c>using</c> block: what the page shows.</summary>
    public Tag body(params ReadOnlySpan<Attr> attrs) => Open("body", attrs);

    // Sections

    /// <summary><c>&lt;header&gt;</c> with text: the top of the page or of a section.</summary>
    public Written header(string? text) => Element("header", default, text);
    /// <summary><c>&lt;header&gt;</c> with an attribute and text: the top of the page or of a section.</summary>
    public Written header(Attr attr, string? text) => Element("header", new(in attr), text);
    /// <summary><c>&lt;header&gt;</c> with attributes and text: the top of the page or of a section.</summary>
    public Written header(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("header", attrs, text);
    /// <summary><c>&lt;header&gt;</c> with text, and values and elements in the holes: the top of the page or of a section.</summary>
    public Written header([InterpolatedStringHandlerArgument("")] Content<Elements.Header> text) => text.End();
    /// <summary><c>&lt;header&gt;</c> with an attribute and text, and values and elements in the holes: the top of the page or of a section.</summary>
    public Written header(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Header> text) => text.End();
    /// <summary><c>&lt;header&gt;</c> with attributes and text, and values and elements in the holes: the top of the page or of a section.</summary>
    public Written header(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Header> text) => text.End();
    /// <summary>Opens <c>&lt;header&gt;</c>, for a <c>using</c> block: the top of the page or of a section.</summary>
    public Tag header(params ReadOnlySpan<Attr> attrs) => Open("header", attrs);

    /// <summary><c>&lt;nav&gt;</c> with text: a group of links for getting around.</summary>
    public Written nav(string? text) => Element("nav", default, text);
    /// <summary><c>&lt;nav&gt;</c> with an attribute and text: a group of links for getting around.</summary>
    public Written nav(Attr attr, string? text) => Element("nav", new(in attr), text);
    /// <summary><c>&lt;nav&gt;</c> with attributes and text: a group of links for getting around.</summary>
    public Written nav(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("nav", attrs, text);
    /// <summary><c>&lt;nav&gt;</c> with text, and values and elements in the holes: a group of links for getting around.</summary>
    public Written nav([InterpolatedStringHandlerArgument("")] Content<Elements.Nav> text) => text.End();
    /// <summary><c>&lt;nav&gt;</c> with an attribute and text, and values and elements in the holes: a group of links for getting around.</summary>
    public Written nav(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Nav> text) => text.End();
    /// <summary><c>&lt;nav&gt;</c> with attributes and text, and values and elements in the holes: a group of links for getting around.</summary>
    public Written nav(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Nav> text) => text.End();
    /// <summary>Opens <c>&lt;nav&gt;</c>, for a <c>using</c> block: a group of links for getting around.</summary>
    public Tag nav(params ReadOnlySpan<Attr> attrs) => Open("nav", attrs);

    /// <summary><c>&lt;main&gt;</c> with text: the main content. One per page.</summary>
    public Written main(string? text) => Element("main", default, text);
    /// <summary><c>&lt;main&gt;</c> with an attribute and text: the main content. One per page.</summary>
    public Written main(Attr attr, string? text) => Element("main", new(in attr), text);
    /// <summary><c>&lt;main&gt;</c> with attributes and text: the main content. One per page.</summary>
    public Written main(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("main", attrs, text);
    /// <summary><c>&lt;main&gt;</c> with text, and values and elements in the holes: the main content. One per page.</summary>
    public Written main([InterpolatedStringHandlerArgument("")] Content<Elements.Main> text) => text.End();
    /// <summary><c>&lt;main&gt;</c> with an attribute and text, and values and elements in the holes: the main content. One per page.</summary>
    public Written main(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Main> text) => text.End();
    /// <summary><c>&lt;main&gt;</c> with attributes and text, and values and elements in the holes: the main content. One per page.</summary>
    public Written main(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Main> text) => text.End();
    /// <summary>Opens <c>&lt;main&gt;</c>, for a <c>using</c> block: the main content. One per page.</summary>
    public Tag main(params ReadOnlySpan<Attr> attrs) => Open("main", attrs);

    /// <summary><c>&lt;section&gt;</c> with text: a part of the page, usually with its own heading.</summary>
    public Written section(string? text) => Element("section", default, text);
    /// <summary><c>&lt;section&gt;</c> with an attribute and text: a part of the page, usually with its own heading.</summary>
    public Written section(Attr attr, string? text) => Element("section", new(in attr), text);
    /// <summary><c>&lt;section&gt;</c> with attributes and text: a part of the page, usually with its own heading.</summary>
    public Written section(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("section", attrs, text);
    /// <summary><c>&lt;section&gt;</c> with text, and values and elements in the holes: a part of the page, usually with its own heading.</summary>
    public Written section([InterpolatedStringHandlerArgument("")] Content<Elements.Section> text) => text.End();
    /// <summary><c>&lt;section&gt;</c> with an attribute and text, and values and elements in the holes: a part of the page, usually with its own heading.</summary>
    public Written section(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Section> text) => text.End();
    /// <summary><c>&lt;section&gt;</c> with attributes and text, and values and elements in the holes: a part of the page, usually with its own heading.</summary>
    public Written section(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Section> text) => text.End();
    /// <summary>Opens <c>&lt;section&gt;</c>, for a <c>using</c> block: a part of the page, usually with its own heading.</summary>
    public Tag section(params ReadOnlySpan<Attr> attrs) => Open("section", attrs);

    /// <summary><c>&lt;article&gt;</c> with text: a piece that stands on its own: a post, a card, a comment.</summary>
    public Written article(string? text) => Element("article", default, text);
    /// <summary><c>&lt;article&gt;</c> with an attribute and text: a piece that stands on its own: a post, a card, a comment.</summary>
    public Written article(Attr attr, string? text) => Element("article", new(in attr), text);
    /// <summary><c>&lt;article&gt;</c> with attributes and text: a piece that stands on its own: a post, a card, a comment.</summary>
    public Written article(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("article", attrs, text);
    /// <summary><c>&lt;article&gt;</c> with text, and values and elements in the holes: a piece that stands on its own: a post, a card, a comment.</summary>
    public Written article([InterpolatedStringHandlerArgument("")] Content<Elements.Article> text) => text.End();
    /// <summary><c>&lt;article&gt;</c> with an attribute and text, and values and elements in the holes: a piece that stands on its own: a post, a card, a comment.</summary>
    public Written article(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Article> text) => text.End();
    /// <summary><c>&lt;article&gt;</c> with attributes and text, and values and elements in the holes: a piece that stands on its own: a post, a card, a comment.</summary>
    public Written article(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Article> text) => text.End();
    /// <summary>Opens <c>&lt;article&gt;</c>, for a <c>using</c> block: a piece that stands on its own: a post, a card, a comment.</summary>
    public Tag article(params ReadOnlySpan<Attr> attrs) => Open("article", attrs);

    /// <summary><c>&lt;aside&gt;</c> with text: content beside the main content: a sidebar, a note.</summary>
    public Written aside(string? text) => Element("aside", default, text);
    /// <summary><c>&lt;aside&gt;</c> with an attribute and text: content beside the main content: a sidebar, a note.</summary>
    public Written aside(Attr attr, string? text) => Element("aside", new(in attr), text);
    /// <summary><c>&lt;aside&gt;</c> with attributes and text: content beside the main content: a sidebar, a note.</summary>
    public Written aside(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("aside", attrs, text);
    /// <summary><c>&lt;aside&gt;</c> with text, and values and elements in the holes: content beside the main content: a sidebar, a note.</summary>
    public Written aside([InterpolatedStringHandlerArgument("")] Content<Elements.Aside> text) => text.End();
    /// <summary><c>&lt;aside&gt;</c> with an attribute and text, and values and elements in the holes: content beside the main content: a sidebar, a note.</summary>
    public Written aside(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Aside> text) => text.End();
    /// <summary><c>&lt;aside&gt;</c> with attributes and text, and values and elements in the holes: content beside the main content: a sidebar, a note.</summary>
    public Written aside(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Aside> text) => text.End();
    /// <summary>Opens <c>&lt;aside&gt;</c>, for a <c>using</c> block: content beside the main content: a sidebar, a note.</summary>
    public Tag aside(params ReadOnlySpan<Attr> attrs) => Open("aside", attrs);

    /// <summary><c>&lt;footer&gt;</c> with text: the bottom of the page or of a section.</summary>
    public Written footer(string? text) => Element("footer", default, text);
    /// <summary><c>&lt;footer&gt;</c> with an attribute and text: the bottom of the page or of a section.</summary>
    public Written footer(Attr attr, string? text) => Element("footer", new(in attr), text);
    /// <summary><c>&lt;footer&gt;</c> with attributes and text: the bottom of the page or of a section.</summary>
    public Written footer(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("footer", attrs, text);
    /// <summary><c>&lt;footer&gt;</c> with text, and values and elements in the holes: the bottom of the page or of a section.</summary>
    public Written footer([InterpolatedStringHandlerArgument("")] Content<Elements.Footer> text) => text.End();
    /// <summary><c>&lt;footer&gt;</c> with an attribute and text, and values and elements in the holes: the bottom of the page or of a section.</summary>
    public Written footer(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Footer> text) => text.End();
    /// <summary><c>&lt;footer&gt;</c> with attributes and text, and values and elements in the holes: the bottom of the page or of a section.</summary>
    public Written footer(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Footer> text) => text.End();
    /// <summary>Opens <c>&lt;footer&gt;</c>, for a <c>using</c> block: the bottom of the page or of a section.</summary>
    public Tag footer(params ReadOnlySpan<Attr> attrs) => Open("footer", attrs);

    /// <summary><c>&lt;address&gt;</c> with text: how to contact the author of the page or article.</summary>
    public Written address(string? text) => Element("address", default, text);
    /// <summary><c>&lt;address&gt;</c> with an attribute and text: how to contact the author of the page or article.</summary>
    public Written address(Attr attr, string? text) => Element("address", new(in attr), text);
    /// <summary><c>&lt;address&gt;</c> with attributes and text: how to contact the author of the page or article.</summary>
    public Written address(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("address", attrs, text);
    /// <summary><c>&lt;address&gt;</c> with text, and values and elements in the holes: how to contact the author of the page or article.</summary>
    public Written address([InterpolatedStringHandlerArgument("")] Content<Elements.Address> text) => text.End();
    /// <summary><c>&lt;address&gt;</c> with an attribute and text, and values and elements in the holes: how to contact the author of the page or article.</summary>
    public Written address(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Address> text) => text.End();
    /// <summary><c>&lt;address&gt;</c> with attributes and text, and values and elements in the holes: how to contact the author of the page or article.</summary>
    public Written address(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Address> text) => text.End();
    /// <summary>Opens <c>&lt;address&gt;</c>, for a <c>using</c> block: how to contact the author of the page or article.</summary>
    public Tag address(params ReadOnlySpan<Attr> attrs) => Open("address", attrs);

    /// <summary><c>&lt;hgroup&gt;</c> with text: a heading together with its subtitle.</summary>
    public Written hgroup(string? text) => Element("hgroup", default, text);
    /// <summary><c>&lt;hgroup&gt;</c> with an attribute and text: a heading together with its subtitle.</summary>
    public Written hgroup(Attr attr, string? text) => Element("hgroup", new(in attr), text);
    /// <summary><c>&lt;hgroup&gt;</c> with attributes and text: a heading together with its subtitle.</summary>
    public Written hgroup(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("hgroup", attrs, text);
    /// <summary><c>&lt;hgroup&gt;</c> with text, and values and elements in the holes: a heading together with its subtitle.</summary>
    public Written hgroup([InterpolatedStringHandlerArgument("")] Content<Elements.Hgroup> text) => text.End();
    /// <summary><c>&lt;hgroup&gt;</c> with an attribute and text, and values and elements in the holes: a heading together with its subtitle.</summary>
    public Written hgroup(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Hgroup> text) => text.End();
    /// <summary><c>&lt;hgroup&gt;</c> with attributes and text, and values and elements in the holes: a heading together with its subtitle.</summary>
    public Written hgroup(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Hgroup> text) => text.End();
    /// <summary>Opens <c>&lt;hgroup&gt;</c>, for a <c>using</c> block: a heading together with its subtitle.</summary>
    public Tag hgroup(params ReadOnlySpan<Attr> attrs) => Open("hgroup", attrs);

    /// <summary><c>&lt;search&gt;</c> with text: a search or filter form.</summary>
    public Written search(string? text) => Element("search", default, text);
    /// <summary><c>&lt;search&gt;</c> with an attribute and text: a search or filter form.</summary>
    public Written search(Attr attr, string? text) => Element("search", new(in attr), text);
    /// <summary><c>&lt;search&gt;</c> with attributes and text: a search or filter form.</summary>
    public Written search(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("search", attrs, text);
    /// <summary><c>&lt;search&gt;</c> with text, and values and elements in the holes: a search or filter form.</summary>
    public Written search([InterpolatedStringHandlerArgument("")] Content<Elements.Search> text) => text.End();
    /// <summary><c>&lt;search&gt;</c> with an attribute and text, and values and elements in the holes: a search or filter form.</summary>
    public Written search(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Search> text) => text.End();
    /// <summary><c>&lt;search&gt;</c> with attributes and text, and values and elements in the holes: a search or filter form.</summary>
    public Written search(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Search> text) => text.End();
    /// <summary>Opens <c>&lt;search&gt;</c>, for a <c>using</c> block: a search or filter form.</summary>
    public Tag search(params ReadOnlySpan<Attr> attrs) => Open("search", attrs);

    /// <summary><c>&lt;h1&gt;</c> with text: the page's heading.</summary>
    public Written h1(string? text) => Element("h1", default, text);
    /// <summary><c>&lt;h1&gt;</c> with an attribute and text: the page's heading.</summary>
    public Written h1(Attr attr, string? text) => Element("h1", new(in attr), text);
    /// <summary><c>&lt;h1&gt;</c> with attributes and text: the page's heading.</summary>
    public Written h1(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("h1", attrs, text);
    /// <summary><c>&lt;h1&gt;</c> with text, and values and elements in the holes: the page's heading.</summary>
    public Written h1([InterpolatedStringHandlerArgument("")] Content<Elements.H1> text) => text.End();
    /// <summary><c>&lt;h1&gt;</c> with an attribute and text, and values and elements in the holes: the page's heading.</summary>
    public Written h1(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.H1> text) => text.End();
    /// <summary><c>&lt;h1&gt;</c> with attributes and text, and values and elements in the holes: the page's heading.</summary>
    public Written h1(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.H1> text) => text.End();
    /// <summary>Opens <c>&lt;h1&gt;</c>, for a <c>using</c> block: the page's heading.</summary>
    public Tag h1(params ReadOnlySpan<Attr> attrs) => Open("h1", attrs);

    /// <summary><c>&lt;h2&gt;</c> with text: a heading, level 2.</summary>
    public Written h2(string? text) => Element("h2", default, text);
    /// <summary><c>&lt;h2&gt;</c> with an attribute and text: a heading, level 2.</summary>
    public Written h2(Attr attr, string? text) => Element("h2", new(in attr), text);
    /// <summary><c>&lt;h2&gt;</c> with attributes and text: a heading, level 2.</summary>
    public Written h2(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("h2", attrs, text);
    /// <summary><c>&lt;h2&gt;</c> with text, and values and elements in the holes: a heading, level 2.</summary>
    public Written h2([InterpolatedStringHandlerArgument("")] Content<Elements.H2> text) => text.End();
    /// <summary><c>&lt;h2&gt;</c> with an attribute and text, and values and elements in the holes: a heading, level 2.</summary>
    public Written h2(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.H2> text) => text.End();
    /// <summary><c>&lt;h2&gt;</c> with attributes and text, and values and elements in the holes: a heading, level 2.</summary>
    public Written h2(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.H2> text) => text.End();
    /// <summary>Opens <c>&lt;h2&gt;</c>, for a <c>using</c> block: a heading, level 2.</summary>
    public Tag h2(params ReadOnlySpan<Attr> attrs) => Open("h2", attrs);

    /// <summary><c>&lt;h3&gt;</c> with text: a heading, level 3.</summary>
    public Written h3(string? text) => Element("h3", default, text);
    /// <summary><c>&lt;h3&gt;</c> with an attribute and text: a heading, level 3.</summary>
    public Written h3(Attr attr, string? text) => Element("h3", new(in attr), text);
    /// <summary><c>&lt;h3&gt;</c> with attributes and text: a heading, level 3.</summary>
    public Written h3(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("h3", attrs, text);
    /// <summary><c>&lt;h3&gt;</c> with text, and values and elements in the holes: a heading, level 3.</summary>
    public Written h3([InterpolatedStringHandlerArgument("")] Content<Elements.H3> text) => text.End();
    /// <summary><c>&lt;h3&gt;</c> with an attribute and text, and values and elements in the holes: a heading, level 3.</summary>
    public Written h3(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.H3> text) => text.End();
    /// <summary><c>&lt;h3&gt;</c> with attributes and text, and values and elements in the holes: a heading, level 3.</summary>
    public Written h3(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.H3> text) => text.End();
    /// <summary>Opens <c>&lt;h3&gt;</c>, for a <c>using</c> block: a heading, level 3.</summary>
    public Tag h3(params ReadOnlySpan<Attr> attrs) => Open("h3", attrs);

    /// <summary><c>&lt;h4&gt;</c> with text: a heading, level 4.</summary>
    public Written h4(string? text) => Element("h4", default, text);
    /// <summary><c>&lt;h4&gt;</c> with an attribute and text: a heading, level 4.</summary>
    public Written h4(Attr attr, string? text) => Element("h4", new(in attr), text);
    /// <summary><c>&lt;h4&gt;</c> with attributes and text: a heading, level 4.</summary>
    public Written h4(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("h4", attrs, text);
    /// <summary><c>&lt;h4&gt;</c> with text, and values and elements in the holes: a heading, level 4.</summary>
    public Written h4([InterpolatedStringHandlerArgument("")] Content<Elements.H4> text) => text.End();
    /// <summary><c>&lt;h4&gt;</c> with an attribute and text, and values and elements in the holes: a heading, level 4.</summary>
    public Written h4(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.H4> text) => text.End();
    /// <summary><c>&lt;h4&gt;</c> with attributes and text, and values and elements in the holes: a heading, level 4.</summary>
    public Written h4(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.H4> text) => text.End();
    /// <summary>Opens <c>&lt;h4&gt;</c>, for a <c>using</c> block: a heading, level 4.</summary>
    public Tag h4(params ReadOnlySpan<Attr> attrs) => Open("h4", attrs);

    /// <summary><c>&lt;h5&gt;</c> with text: a heading, level 5.</summary>
    public Written h5(string? text) => Element("h5", default, text);
    /// <summary><c>&lt;h5&gt;</c> with an attribute and text: a heading, level 5.</summary>
    public Written h5(Attr attr, string? text) => Element("h5", new(in attr), text);
    /// <summary><c>&lt;h5&gt;</c> with attributes and text: a heading, level 5.</summary>
    public Written h5(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("h5", attrs, text);
    /// <summary><c>&lt;h5&gt;</c> with text, and values and elements in the holes: a heading, level 5.</summary>
    public Written h5([InterpolatedStringHandlerArgument("")] Content<Elements.H5> text) => text.End();
    /// <summary><c>&lt;h5&gt;</c> with an attribute and text, and values and elements in the holes: a heading, level 5.</summary>
    public Written h5(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.H5> text) => text.End();
    /// <summary><c>&lt;h5&gt;</c> with attributes and text, and values and elements in the holes: a heading, level 5.</summary>
    public Written h5(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.H5> text) => text.End();
    /// <summary>Opens <c>&lt;h5&gt;</c>, for a <c>using</c> block: a heading, level 5.</summary>
    public Tag h5(params ReadOnlySpan<Attr> attrs) => Open("h5", attrs);

    /// <summary><c>&lt;h6&gt;</c> with text: a heading, level 6.</summary>
    public Written h6(string? text) => Element("h6", default, text);
    /// <summary><c>&lt;h6&gt;</c> with an attribute and text: a heading, level 6.</summary>
    public Written h6(Attr attr, string? text) => Element("h6", new(in attr), text);
    /// <summary><c>&lt;h6&gt;</c> with attributes and text: a heading, level 6.</summary>
    public Written h6(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("h6", attrs, text);
    /// <summary><c>&lt;h6&gt;</c> with text, and values and elements in the holes: a heading, level 6.</summary>
    public Written h6([InterpolatedStringHandlerArgument("")] Content<Elements.H6> text) => text.End();
    /// <summary><c>&lt;h6&gt;</c> with an attribute and text, and values and elements in the holes: a heading, level 6.</summary>
    public Written h6(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.H6> text) => text.End();
    /// <summary><c>&lt;h6&gt;</c> with attributes and text, and values and elements in the holes: a heading, level 6.</summary>
    public Written h6(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.H6> text) => text.End();
    /// <summary>Opens <c>&lt;h6&gt;</c>, for a <c>using</c> block: a heading, level 6.</summary>
    public Tag h6(params ReadOnlySpan<Attr> attrs) => Open("h6", attrs);

    // Blocks

    /// <summary><c>&lt;div&gt;</c> with text: a box with no meaning of its own.</summary>
    public Written div(string? text) => Element("div", default, text);
    /// <summary><c>&lt;div&gt;</c> with an attribute and text: a box with no meaning of its own.</summary>
    public Written div(Attr attr, string? text) => Element("div", new(in attr), text);
    /// <summary><c>&lt;div&gt;</c> with attributes and text: a box with no meaning of its own.</summary>
    public Written div(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("div", attrs, text);
    /// <summary><c>&lt;div&gt;</c> with text, and values and elements in the holes: a box with no meaning of its own.</summary>
    public Written div([InterpolatedStringHandlerArgument("")] Content<Elements.Div> text) => text.End();
    /// <summary><c>&lt;div&gt;</c> with an attribute and text, and values and elements in the holes: a box with no meaning of its own.</summary>
    public Written div(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Div> text) => text.End();
    /// <summary><c>&lt;div&gt;</c> with attributes and text, and values and elements in the holes: a box with no meaning of its own.</summary>
    public Written div(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Div> text) => text.End();
    /// <summary>Opens <c>&lt;div&gt;</c>, for a <c>using</c> block: a box with no meaning of its own.</summary>
    public Tag div(params ReadOnlySpan<Attr> attrs) => Open("div", attrs);

    /// <summary><c>&lt;p&gt;</c> with text: a paragraph.</summary>
    public Written p(string? text) => Element("p", default, text);
    /// <summary><c>&lt;p&gt;</c> with an attribute and text: a paragraph.</summary>
    public Written p(Attr attr, string? text) => Element("p", new(in attr), text);
    /// <summary><c>&lt;p&gt;</c> with attributes and text: a paragraph.</summary>
    public Written p(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("p", attrs, text);
    /// <summary><c>&lt;p&gt;</c> with text, and values and elements in the holes: a paragraph.</summary>
    public Written p([InterpolatedStringHandlerArgument("")] Content<Elements.P> text) => text.End();
    /// <summary><c>&lt;p&gt;</c> with an attribute and text, and values and elements in the holes: a paragraph.</summary>
    public Written p(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.P> text) => text.End();
    /// <summary><c>&lt;p&gt;</c> with attributes and text, and values and elements in the holes: a paragraph.</summary>
    public Written p(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.P> text) => text.End();
    /// <summary>Opens <c>&lt;p&gt;</c>, for a <c>using</c> block: a paragraph.</summary>
    public Tag p(params ReadOnlySpan<Attr> attrs) => Open("p", attrs);

    /// <summary><c>&lt;hr&gt;</c>: a line between two topics.</summary>
    public Written hr(params ReadOnlySpan<Attr> attrs) => Void("hr", attrs);

    /// <summary><c>&lt;pre&gt;</c> with text: text that keeps its spaces and line breaks.</summary>
    public Written pre(string? text) => Verbatim("pre", default, text);
    /// <summary><c>&lt;pre&gt;</c> with an attribute and text: text that keeps its spaces and line breaks.</summary>
    public Written pre(Attr attr, string? text) => Verbatim("pre", new(in attr), text);
    /// <summary><c>&lt;pre&gt;</c> with attributes and text: text that keeps its spaces and line breaks.</summary>
    public Written pre(scoped ReadOnlySpan<Attr> attrs, string? text) => Verbatim("pre", attrs, text);
    /// <summary><c>&lt;pre&gt;</c> with text, and values and elements in the holes: text that keeps its spaces and line breaks.</summary>
    public Written pre([InterpolatedStringHandlerArgument("")] Content<Elements.Pre> text) => text.End();
    /// <summary><c>&lt;pre&gt;</c> with an attribute and text, and values and elements in the holes: text that keeps its spaces and line breaks.</summary>
    public Written pre(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Pre> text) => text.End();
    /// <summary><c>&lt;pre&gt;</c> with attributes and text, and values and elements in the holes: text that keeps its spaces and line breaks.</summary>
    public Written pre(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Pre> text) => text.End();
    /// <summary>Opens <c>&lt;pre&gt;</c>, for a <c>using</c> block: text that keeps its spaces and line breaks.</summary>
    public Tag pre(params ReadOnlySpan<Attr> attrs) => OpenVerbatim("pre", attrs);

    /// <summary><c>&lt;blockquote&gt;</c> with text: a longer quotation.</summary>
    public Written blockquote(string? text) => Element("blockquote", default, text);
    /// <summary><c>&lt;blockquote&gt;</c> with an attribute and text: a longer quotation.</summary>
    public Written blockquote(Attr attr, string? text) => Element("blockquote", new(in attr), text);
    /// <summary><c>&lt;blockquote&gt;</c> with attributes and text: a longer quotation.</summary>
    public Written blockquote(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("blockquote", attrs, text);
    /// <summary><c>&lt;blockquote&gt;</c> with text, and values and elements in the holes: a longer quotation.</summary>
    public Written blockquote([InterpolatedStringHandlerArgument("")] Content<Elements.Blockquote> text) => text.End();
    /// <summary><c>&lt;blockquote&gt;</c> with an attribute and text, and values and elements in the holes: a longer quotation.</summary>
    public Written blockquote(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Blockquote> text) => text.End();
    /// <summary><c>&lt;blockquote&gt;</c> with attributes and text, and values and elements in the holes: a longer quotation.</summary>
    public Written blockquote(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Blockquote> text) => text.End();
    /// <summary>Opens <c>&lt;blockquote&gt;</c>, for a <c>using</c> block: a longer quotation.</summary>
    public Tag blockquote(params ReadOnlySpan<Attr> attrs) => Open("blockquote", attrs);

    /// <summary><c>&lt;figure&gt;</c> with text: a picture, table or code sample with a caption.</summary>
    public Written figure(string? text) => Element("figure", default, text);
    /// <summary><c>&lt;figure&gt;</c> with an attribute and text: a picture, table or code sample with a caption.</summary>
    public Written figure(Attr attr, string? text) => Element("figure", new(in attr), text);
    /// <summary><c>&lt;figure&gt;</c> with attributes and text: a picture, table or code sample with a caption.</summary>
    public Written figure(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("figure", attrs, text);
    /// <summary><c>&lt;figure&gt;</c> with text, and values and elements in the holes: a picture, table or code sample with a caption.</summary>
    public Written figure([InterpolatedStringHandlerArgument("")] Content<Elements.Figure> text) => text.End();
    /// <summary><c>&lt;figure&gt;</c> with an attribute and text, and values and elements in the holes: a picture, table or code sample with a caption.</summary>
    public Written figure(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Figure> text) => text.End();
    /// <summary><c>&lt;figure&gt;</c> with attributes and text, and values and elements in the holes: a picture, table or code sample with a caption.</summary>
    public Written figure(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Figure> text) => text.End();
    /// <summary>Opens <c>&lt;figure&gt;</c>, for a <c>using</c> block: a picture, table or code sample with a caption.</summary>
    public Tag figure(params ReadOnlySpan<Attr> attrs) => Open("figure", attrs);

    /// <summary><c>&lt;figcaption&gt;</c> with text: the caption of a figure.</summary>
    public Written figcaption(string? text) => Element("figcaption", default, text);
    /// <summary><c>&lt;figcaption&gt;</c> with an attribute and text: the caption of a figure.</summary>
    public Written figcaption(Attr attr, string? text) => Element("figcaption", new(in attr), text);
    /// <summary><c>&lt;figcaption&gt;</c> with attributes and text: the caption of a figure.</summary>
    public Written figcaption(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("figcaption", attrs, text);
    /// <summary><c>&lt;figcaption&gt;</c> with text, and values and elements in the holes: the caption of a figure.</summary>
    public Written figcaption([InterpolatedStringHandlerArgument("")] Content<Elements.Figcaption> text) => text.End();
    /// <summary><c>&lt;figcaption&gt;</c> with an attribute and text, and values and elements in the holes: the caption of a figure.</summary>
    public Written figcaption(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Figcaption> text) => text.End();
    /// <summary><c>&lt;figcaption&gt;</c> with attributes and text, and values and elements in the holes: the caption of a figure.</summary>
    public Written figcaption(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Figcaption> text) => text.End();
    /// <summary>Opens <c>&lt;figcaption&gt;</c>, for a <c>using</c> block: the caption of a figure.</summary>
    public Tag figcaption(params ReadOnlySpan<Attr> attrs) => Open("figcaption", attrs);

    /// <summary><c>&lt;ul&gt;</c> with text: a list with bullets.</summary>
    public Written ul(string? text) => Element("ul", default, text);
    /// <summary><c>&lt;ul&gt;</c> with an attribute and text: a list with bullets.</summary>
    public Written ul(Attr attr, string? text) => Element("ul", new(in attr), text);
    /// <summary><c>&lt;ul&gt;</c> with attributes and text: a list with bullets.</summary>
    public Written ul(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("ul", attrs, text);
    /// <summary><c>&lt;ul&gt;</c> with text, and values and elements in the holes: a list with bullets.</summary>
    public Written ul([InterpolatedStringHandlerArgument("")] Content<Elements.Ul> text) => text.End();
    /// <summary><c>&lt;ul&gt;</c> with an attribute and text, and values and elements in the holes: a list with bullets.</summary>
    public Written ul(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Ul> text) => text.End();
    /// <summary><c>&lt;ul&gt;</c> with attributes and text, and values and elements in the holes: a list with bullets.</summary>
    public Written ul(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Ul> text) => text.End();
    /// <summary>Opens <c>&lt;ul&gt;</c>, for a <c>using</c> block: a list with bullets.</summary>
    public Tag ul(params ReadOnlySpan<Attr> attrs) => Open("ul", attrs);

    /// <summary><c>&lt;ol&gt;</c> with text: a numbered list.</summary>
    public Written ol(string? text) => Element("ol", default, text);
    /// <summary><c>&lt;ol&gt;</c> with an attribute and text: a numbered list.</summary>
    public Written ol(Attr attr, string? text) => Element("ol", new(in attr), text);
    /// <summary><c>&lt;ol&gt;</c> with attributes and text: a numbered list.</summary>
    public Written ol(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("ol", attrs, text);
    /// <summary><c>&lt;ol&gt;</c> with text, and values and elements in the holes: a numbered list.</summary>
    public Written ol([InterpolatedStringHandlerArgument("")] Content<Elements.Ol> text) => text.End();
    /// <summary><c>&lt;ol&gt;</c> with an attribute and text, and values and elements in the holes: a numbered list.</summary>
    public Written ol(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Ol> text) => text.End();
    /// <summary><c>&lt;ol&gt;</c> with attributes and text, and values and elements in the holes: a numbered list.</summary>
    public Written ol(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Ol> text) => text.End();
    /// <summary>Opens <c>&lt;ol&gt;</c>, for a <c>using</c> block: a numbered list.</summary>
    public Tag ol(params ReadOnlySpan<Attr> attrs) => Open("ol", attrs);

    /// <summary><c>&lt;li&gt;</c> with text: an item in a list.</summary>
    public Written li(string? text) => Element("li", default, text);
    /// <summary><c>&lt;li&gt;</c> with an attribute and text: an item in a list.</summary>
    public Written li(Attr attr, string? text) => Element("li", new(in attr), text);
    /// <summary><c>&lt;li&gt;</c> with attributes and text: an item in a list.</summary>
    public Written li(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("li", attrs, text);
    /// <summary><c>&lt;li&gt;</c> with text, and values and elements in the holes: an item in a list.</summary>
    public Written li([InterpolatedStringHandlerArgument("")] Content<Elements.Li> text) => text.End();
    /// <summary><c>&lt;li&gt;</c> with an attribute and text, and values and elements in the holes: an item in a list.</summary>
    public Written li(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Li> text) => text.End();
    /// <summary><c>&lt;li&gt;</c> with attributes and text, and values and elements in the holes: an item in a list.</summary>
    public Written li(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Li> text) => text.End();
    /// <summary>Opens <c>&lt;li&gt;</c>, for a <c>using</c> block: an item in a list.</summary>
    public Tag li(params ReadOnlySpan<Attr> attrs) => Open("li", attrs);

    /// <summary><c>&lt;menu&gt;</c> with text: a list of commands, such as a toolbar.</summary>
    public Written menu(string? text) => Element("menu", default, text);
    /// <summary><c>&lt;menu&gt;</c> with an attribute and text: a list of commands, such as a toolbar.</summary>
    public Written menu(Attr attr, string? text) => Element("menu", new(in attr), text);
    /// <summary><c>&lt;menu&gt;</c> with attributes and text: a list of commands, such as a toolbar.</summary>
    public Written menu(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("menu", attrs, text);
    /// <summary><c>&lt;menu&gt;</c> with text, and values and elements in the holes: a list of commands, such as a toolbar.</summary>
    public Written menu([InterpolatedStringHandlerArgument("")] Content<Elements.Menu> text) => text.End();
    /// <summary><c>&lt;menu&gt;</c> with an attribute and text, and values and elements in the holes: a list of commands, such as a toolbar.</summary>
    public Written menu(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Menu> text) => text.End();
    /// <summary><c>&lt;menu&gt;</c> with attributes and text, and values and elements in the holes: a list of commands, such as a toolbar.</summary>
    public Written menu(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Menu> text) => text.End();
    /// <summary>Opens <c>&lt;menu&gt;</c>, for a <c>using</c> block: a list of commands, such as a toolbar.</summary>
    public Tag menu(params ReadOnlySpan<Attr> attrs) => Open("menu", attrs);

    /// <summary><c>&lt;dl&gt;</c> with text: a list of names and values.</summary>
    public Written dl(string? text) => Element("dl", default, text);
    /// <summary><c>&lt;dl&gt;</c> with an attribute and text: a list of names and values.</summary>
    public Written dl(Attr attr, string? text) => Element("dl", new(in attr), text);
    /// <summary><c>&lt;dl&gt;</c> with attributes and text: a list of names and values.</summary>
    public Written dl(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("dl", attrs, text);
    /// <summary><c>&lt;dl&gt;</c> with text, and values and elements in the holes: a list of names and values.</summary>
    public Written dl([InterpolatedStringHandlerArgument("")] Content<Elements.Dl> text) => text.End();
    /// <summary><c>&lt;dl&gt;</c> with an attribute and text, and values and elements in the holes: a list of names and values.</summary>
    public Written dl(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Dl> text) => text.End();
    /// <summary><c>&lt;dl&gt;</c> with attributes and text, and values and elements in the holes: a list of names and values.</summary>
    public Written dl(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Dl> text) => text.End();
    /// <summary>Opens <c>&lt;dl&gt;</c>, for a <c>using</c> block: a list of names and values.</summary>
    public Tag dl(params ReadOnlySpan<Attr> attrs) => Open("dl", attrs);

    /// <summary><c>&lt;dt&gt;</c> with text: a name in a dl.</summary>
    public Written dt(string? text) => Element("dt", default, text);
    /// <summary><c>&lt;dt&gt;</c> with an attribute and text: a name in a dl.</summary>
    public Written dt(Attr attr, string? text) => Element("dt", new(in attr), text);
    /// <summary><c>&lt;dt&gt;</c> with attributes and text: a name in a dl.</summary>
    public Written dt(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("dt", attrs, text);
    /// <summary><c>&lt;dt&gt;</c> with text, and values and elements in the holes: a name in a dl.</summary>
    public Written dt([InterpolatedStringHandlerArgument("")] Content<Elements.Dt> text) => text.End();
    /// <summary><c>&lt;dt&gt;</c> with an attribute and text, and values and elements in the holes: a name in a dl.</summary>
    public Written dt(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Dt> text) => text.End();
    /// <summary><c>&lt;dt&gt;</c> with attributes and text, and values and elements in the holes: a name in a dl.</summary>
    public Written dt(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Dt> text) => text.End();
    /// <summary>Opens <c>&lt;dt&gt;</c>, for a <c>using</c> block: a name in a dl.</summary>
    public Tag dt(params ReadOnlySpan<Attr> attrs) => Open("dt", attrs);

    /// <summary><c>&lt;dd&gt;</c> with text: a value in a dl.</summary>
    public Written dd(string? text) => Element("dd", default, text);
    /// <summary><c>&lt;dd&gt;</c> with an attribute and text: a value in a dl.</summary>
    public Written dd(Attr attr, string? text) => Element("dd", new(in attr), text);
    /// <summary><c>&lt;dd&gt;</c> with attributes and text: a value in a dl.</summary>
    public Written dd(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("dd", attrs, text);
    /// <summary><c>&lt;dd&gt;</c> with text, and values and elements in the holes: a value in a dl.</summary>
    public Written dd([InterpolatedStringHandlerArgument("")] Content<Elements.Dd> text) => text.End();
    /// <summary><c>&lt;dd&gt;</c> with an attribute and text, and values and elements in the holes: a value in a dl.</summary>
    public Written dd(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Dd> text) => text.End();
    /// <summary><c>&lt;dd&gt;</c> with attributes and text, and values and elements in the holes: a value in a dl.</summary>
    public Written dd(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Dd> text) => text.End();
    /// <summary>Opens <c>&lt;dd&gt;</c>, for a <c>using</c> block: a value in a dl.</summary>
    public Tag dd(params ReadOnlySpan<Attr> attrs) => Open("dd", attrs);

    /// <summary><c>&lt;details&gt;</c> with text: a part that opens and closes.</summary>
    public Written details(string? text) => Element("details", default, text);
    /// <summary><c>&lt;details&gt;</c> with an attribute and text: a part that opens and closes.</summary>
    public Written details(Attr attr, string? text) => Element("details", new(in attr), text);
    /// <summary><c>&lt;details&gt;</c> with attributes and text: a part that opens and closes.</summary>
    public Written details(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("details", attrs, text);
    /// <summary><c>&lt;details&gt;</c> with text, and values and elements in the holes: a part that opens and closes.</summary>
    public Written details([InterpolatedStringHandlerArgument("")] Content<Elements.Details> text) => text.End();
    /// <summary><c>&lt;details&gt;</c> with an attribute and text, and values and elements in the holes: a part that opens and closes.</summary>
    public Written details(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Details> text) => text.End();
    /// <summary><c>&lt;details&gt;</c> with attributes and text, and values and elements in the holes: a part that opens and closes.</summary>
    public Written details(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Details> text) => text.End();
    /// <summary>Opens <c>&lt;details&gt;</c>, for a <c>using</c> block: a part that opens and closes.</summary>
    public Tag details(params ReadOnlySpan<Attr> attrs) => Open("details", attrs);

    /// <summary><c>&lt;summary&gt;</c> with text: the line you click to open a details.</summary>
    public Written summary(string? text) => Element("summary", default, text);
    /// <summary><c>&lt;summary&gt;</c> with an attribute and text: the line you click to open a details.</summary>
    public Written summary(Attr attr, string? text) => Element("summary", new(in attr), text);
    /// <summary><c>&lt;summary&gt;</c> with attributes and text: the line you click to open a details.</summary>
    public Written summary(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("summary", attrs, text);
    /// <summary><c>&lt;summary&gt;</c> with text, and values and elements in the holes: the line you click to open a details.</summary>
    public Written summary([InterpolatedStringHandlerArgument("")] Content<Elements.Summary> text) => text.End();
    /// <summary><c>&lt;summary&gt;</c> with an attribute and text, and values and elements in the holes: the line you click to open a details.</summary>
    public Written summary(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Summary> text) => text.End();
    /// <summary><c>&lt;summary&gt;</c> with attributes and text, and values and elements in the holes: the line you click to open a details.</summary>
    public Written summary(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Summary> text) => text.End();
    /// <summary>Opens <c>&lt;summary&gt;</c>, for a <c>using</c> block: the line you click to open a details.</summary>
    public Tag summary(params ReadOnlySpan<Attr> attrs) => Open("summary", attrs);

    /// <summary><c>&lt;dialog&gt;</c> with text: a dialog box.</summary>
    public Written dialog(string? text) => Element("dialog", default, text);
    /// <summary><c>&lt;dialog&gt;</c> with an attribute and text: a dialog box.</summary>
    public Written dialog(Attr attr, string? text) => Element("dialog", new(in attr), text);
    /// <summary><c>&lt;dialog&gt;</c> with attributes and text: a dialog box.</summary>
    public Written dialog(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("dialog", attrs, text);
    /// <summary><c>&lt;dialog&gt;</c> with text, and values and elements in the holes: a dialog box.</summary>
    public Written dialog([InterpolatedStringHandlerArgument("")] Content<Elements.Dialog> text) => text.End();
    /// <summary><c>&lt;dialog&gt;</c> with an attribute and text, and values and elements in the holes: a dialog box.</summary>
    public Written dialog(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Dialog> text) => text.End();
    /// <summary><c>&lt;dialog&gt;</c> with attributes and text, and values and elements in the holes: a dialog box.</summary>
    public Written dialog(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Dialog> text) => text.End();
    /// <summary>Opens <c>&lt;dialog&gt;</c>, for a <c>using</c> block: a dialog box.</summary>
    public Tag dialog(params ReadOnlySpan<Attr> attrs) => Open("dialog", attrs);

    // Text

    /// <summary><c>&lt;a&gt;</c> with text: a link.</summary>
    public Written a(string? text) => Element("a", default, text);
    /// <summary><c>&lt;a&gt;</c> with an attribute and text: a link.</summary>
    public Written a(Attr attr, string? text) => Element("a", new(in attr), text);
    /// <summary><c>&lt;a&gt;</c> with attributes and text: a link.</summary>
    public Written a(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("a", attrs, text);
    /// <summary><c>&lt;a&gt;</c> with text, and values and elements in the holes: a link.</summary>
    public Written a([InterpolatedStringHandlerArgument("")] Content<Elements.A> text) => text.End();
    /// <summary><c>&lt;a&gt;</c> with an attribute and text, and values and elements in the holes: a link.</summary>
    public Written a(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.A> text) => text.End();
    /// <summary><c>&lt;a&gt;</c> with attributes and text, and values and elements in the holes: a link.</summary>
    public Written a(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.A> text) => text.End();
    /// <summary>Opens <c>&lt;a&gt;</c>, for a <c>using</c> block: a link.</summary>
    public Tag a(params ReadOnlySpan<Attr> attrs) => Open("a", attrs);

    /// <summary><c>&lt;span&gt;</c> with text: a piece of text with no meaning of its own.</summary>
    public Written span(string? text) => Element("span", default, text);
    /// <summary><c>&lt;span&gt;</c> with an attribute and text: a piece of text with no meaning of its own.</summary>
    public Written span(Attr attr, string? text) => Element("span", new(in attr), text);
    /// <summary><c>&lt;span&gt;</c> with attributes and text: a piece of text with no meaning of its own.</summary>
    public Written span(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("span", attrs, text);
    /// <summary><c>&lt;span&gt;</c> with text, and values and elements in the holes: a piece of text with no meaning of its own.</summary>
    public Written span([InterpolatedStringHandlerArgument("")] Content<Elements.Span> text) => text.End();
    /// <summary><c>&lt;span&gt;</c> with an attribute and text, and values and elements in the holes: a piece of text with no meaning of its own.</summary>
    public Written span(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Span> text) => text.End();
    /// <summary><c>&lt;span&gt;</c> with attributes and text, and values and elements in the holes: a piece of text with no meaning of its own.</summary>
    public Written span(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Span> text) => text.End();
    /// <summary>Opens <c>&lt;span&gt;</c>, for a <c>using</c> block: a piece of text with no meaning of its own.</summary>
    public Tag span(params ReadOnlySpan<Attr> attrs) => Open("span", attrs);

    /// <summary><c>&lt;strong&gt;</c> with text: important text, usually bold.</summary>
    public Written strong(string? text) => Element("strong", default, text);
    /// <summary><c>&lt;strong&gt;</c> with an attribute and text: important text, usually bold.</summary>
    public Written strong(Attr attr, string? text) => Element("strong", new(in attr), text);
    /// <summary><c>&lt;strong&gt;</c> with attributes and text: important text, usually bold.</summary>
    public Written strong(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("strong", attrs, text);
    /// <summary><c>&lt;strong&gt;</c> with text, and values and elements in the holes: important text, usually bold.</summary>
    public Written strong([InterpolatedStringHandlerArgument("")] Content<Elements.Strong> text) => text.End();
    /// <summary><c>&lt;strong&gt;</c> with an attribute and text, and values and elements in the holes: important text, usually bold.</summary>
    public Written strong(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Strong> text) => text.End();
    /// <summary><c>&lt;strong&gt;</c> with attributes and text, and values and elements in the holes: important text, usually bold.</summary>
    public Written strong(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Strong> text) => text.End();
    /// <summary>Opens <c>&lt;strong&gt;</c>, for a <c>using</c> block: important text, usually bold.</summary>
    public Tag strong(params ReadOnlySpan<Attr> attrs) => Open("strong", attrs);

    /// <summary><c>&lt;em&gt;</c> with text: stressed text, usually italic.</summary>
    public Written em(string? text) => Element("em", default, text);
    /// <summary><c>&lt;em&gt;</c> with an attribute and text: stressed text, usually italic.</summary>
    public Written em(Attr attr, string? text) => Element("em", new(in attr), text);
    /// <summary><c>&lt;em&gt;</c> with attributes and text: stressed text, usually italic.</summary>
    public Written em(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("em", attrs, text);
    /// <summary><c>&lt;em&gt;</c> with text, and values and elements in the holes: stressed text, usually italic.</summary>
    public Written em([InterpolatedStringHandlerArgument("")] Content<Elements.Em> text) => text.End();
    /// <summary><c>&lt;em&gt;</c> with an attribute and text, and values and elements in the holes: stressed text, usually italic.</summary>
    public Written em(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Em> text) => text.End();
    /// <summary><c>&lt;em&gt;</c> with attributes and text, and values and elements in the holes: stressed text, usually italic.</summary>
    public Written em(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Em> text) => text.End();
    /// <summary>Opens <c>&lt;em&gt;</c>, for a <c>using</c> block: stressed text, usually italic.</summary>
    public Tag em(params ReadOnlySpan<Attr> attrs) => Open("em", attrs);

    /// <summary><c>&lt;b&gt;</c> with text: bold, without extra importance.</summary>
    public Written b(string? text) => Element("b", default, text);
    /// <summary><c>&lt;b&gt;</c> with an attribute and text: bold, without extra importance.</summary>
    public Written b(Attr attr, string? text) => Element("b", new(in attr), text);
    /// <summary><c>&lt;b&gt;</c> with attributes and text: bold, without extra importance.</summary>
    public Written b(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("b", attrs, text);
    /// <summary><c>&lt;b&gt;</c> with text, and values and elements in the holes: bold, without extra importance.</summary>
    public Written b([InterpolatedStringHandlerArgument("")] Content<Elements.B> text) => text.End();
    /// <summary><c>&lt;b&gt;</c> with an attribute and text, and values and elements in the holes: bold, without extra importance.</summary>
    public Written b(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.B> text) => text.End();
    /// <summary><c>&lt;b&gt;</c> with attributes and text, and values and elements in the holes: bold, without extra importance.</summary>
    public Written b(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.B> text) => text.End();
    /// <summary>Opens <c>&lt;b&gt;</c>, for a <c>using</c> block: bold, without extra importance.</summary>
    public Tag b(params ReadOnlySpan<Attr> attrs) => Open("b", attrs);

    /// <summary><c>&lt;i&gt;</c> with text: italic, such as a term or an icon.</summary>
    public Written i(string? text) => Element("i", default, text);
    /// <summary><c>&lt;i&gt;</c> with an attribute and text: italic, such as a term or an icon.</summary>
    public Written i(Attr attr, string? text) => Element("i", new(in attr), text);
    /// <summary><c>&lt;i&gt;</c> with attributes and text: italic, such as a term or an icon.</summary>
    public Written i(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("i", attrs, text);
    /// <summary><c>&lt;i&gt;</c> with text, and values and elements in the holes: italic, such as a term or an icon.</summary>
    public Written i([InterpolatedStringHandlerArgument("")] Content<Elements.I> text) => text.End();
    /// <summary><c>&lt;i&gt;</c> with an attribute and text, and values and elements in the holes: italic, such as a term or an icon.</summary>
    public Written i(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.I> text) => text.End();
    /// <summary><c>&lt;i&gt;</c> with attributes and text, and values and elements in the holes: italic, such as a term or an icon.</summary>
    public Written i(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.I> text) => text.End();
    /// <summary>Opens <c>&lt;i&gt;</c>, for a <c>using</c> block: italic, such as a term or an icon.</summary>
    public Tag i(params ReadOnlySpan<Attr> attrs) => Open("i", attrs);

    /// <summary><c>&lt;u&gt;</c> with text: underlined.</summary>
    public Written u(string? text) => Element("u", default, text);
    /// <summary><c>&lt;u&gt;</c> with an attribute and text: underlined.</summary>
    public Written u(Attr attr, string? text) => Element("u", new(in attr), text);
    /// <summary><c>&lt;u&gt;</c> with attributes and text: underlined.</summary>
    public Written u(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("u", attrs, text);
    /// <summary><c>&lt;u&gt;</c> with text, and values and elements in the holes: underlined.</summary>
    public Written u([InterpolatedStringHandlerArgument("")] Content<Elements.U> text) => text.End();
    /// <summary><c>&lt;u&gt;</c> with an attribute and text, and values and elements in the holes: underlined.</summary>
    public Written u(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.U> text) => text.End();
    /// <summary><c>&lt;u&gt;</c> with attributes and text, and values and elements in the holes: underlined.</summary>
    public Written u(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.U> text) => text.End();
    /// <summary>Opens <c>&lt;u&gt;</c>, for a <c>using</c> block: underlined.</summary>
    public Tag u(params ReadOnlySpan<Attr> attrs) => Open("u", attrs);

    /// <summary><c>&lt;s&gt;</c> with text: no longer right, such as an old price.</summary>
    public Written s(string? text) => Element("s", default, text);
    /// <summary><c>&lt;s&gt;</c> with an attribute and text: no longer right, such as an old price.</summary>
    public Written s(Attr attr, string? text) => Element("s", new(in attr), text);
    /// <summary><c>&lt;s&gt;</c> with attributes and text: no longer right, such as an old price.</summary>
    public Written s(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("s", attrs, text);
    /// <summary><c>&lt;s&gt;</c> with text, and values and elements in the holes: no longer right, such as an old price.</summary>
    public Written s([InterpolatedStringHandlerArgument("")] Content<Elements.S> text) => text.End();
    /// <summary><c>&lt;s&gt;</c> with an attribute and text, and values and elements in the holes: no longer right, such as an old price.</summary>
    public Written s(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.S> text) => text.End();
    /// <summary><c>&lt;s&gt;</c> with attributes and text, and values and elements in the holes: no longer right, such as an old price.</summary>
    public Written s(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.S> text) => text.End();
    /// <summary>Opens <c>&lt;s&gt;</c>, for a <c>using</c> block: no longer right, such as an old price.</summary>
    public Tag s(params ReadOnlySpan<Attr> attrs) => Open("s", attrs);

    /// <summary><c>&lt;small&gt;</c> with text: small print.</summary>
    public Written small(string? text) => Element("small", default, text);
    /// <summary><c>&lt;small&gt;</c> with an attribute and text: small print.</summary>
    public Written small(Attr attr, string? text) => Element("small", new(in attr), text);
    /// <summary><c>&lt;small&gt;</c> with attributes and text: small print.</summary>
    public Written small(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("small", attrs, text);
    /// <summary><c>&lt;small&gt;</c> with text, and values and elements in the holes: small print.</summary>
    public Written small([InterpolatedStringHandlerArgument("")] Content<Elements.Small> text) => text.End();
    /// <summary><c>&lt;small&gt;</c> with an attribute and text, and values and elements in the holes: small print.</summary>
    public Written small(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Small> text) => text.End();
    /// <summary><c>&lt;small&gt;</c> with attributes and text, and values and elements in the holes: small print.</summary>
    public Written small(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Small> text) => text.End();
    /// <summary>Opens <c>&lt;small&gt;</c>, for a <c>using</c> block: small print.</summary>
    public Tag small(params ReadOnlySpan<Attr> attrs) => Open("small", attrs);

    /// <summary><c>&lt;mark&gt;</c> with text: highlighted.</summary>
    public Written mark(string? text) => Element("mark", default, text);
    /// <summary><c>&lt;mark&gt;</c> with an attribute and text: highlighted.</summary>
    public Written mark(Attr attr, string? text) => Element("mark", new(in attr), text);
    /// <summary><c>&lt;mark&gt;</c> with attributes and text: highlighted.</summary>
    public Written mark(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("mark", attrs, text);
    /// <summary><c>&lt;mark&gt;</c> with text, and values and elements in the holes: highlighted.</summary>
    public Written mark([InterpolatedStringHandlerArgument("")] Content<Elements.Mark> text) => text.End();
    /// <summary><c>&lt;mark&gt;</c> with an attribute and text, and values and elements in the holes: highlighted.</summary>
    public Written mark(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Mark> text) => text.End();
    /// <summary><c>&lt;mark&gt;</c> with attributes and text, and values and elements in the holes: highlighted.</summary>
    public Written mark(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Mark> text) => text.End();
    /// <summary>Opens <c>&lt;mark&gt;</c>, for a <c>using</c> block: highlighted.</summary>
    public Tag mark(params ReadOnlySpan<Attr> attrs) => Open("mark", attrs);

    /// <summary><c>&lt;abbr&gt;</c> with text: an abbreviation. Its title says what it stands for.</summary>
    public Written abbr(string? text) => Element("abbr", default, text);
    /// <summary><c>&lt;abbr&gt;</c> with an attribute and text: an abbreviation. Its title says what it stands for.</summary>
    public Written abbr(Attr attr, string? text) => Element("abbr", new(in attr), text);
    /// <summary><c>&lt;abbr&gt;</c> with attributes and text: an abbreviation. Its title says what it stands for.</summary>
    public Written abbr(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("abbr", attrs, text);
    /// <summary><c>&lt;abbr&gt;</c> with text, and values and elements in the holes: an abbreviation. Its title says what it stands for.</summary>
    public Written abbr([InterpolatedStringHandlerArgument("")] Content<Elements.Abbr> text) => text.End();
    /// <summary><c>&lt;abbr&gt;</c> with an attribute and text, and values and elements in the holes: an abbreviation. Its title says what it stands for.</summary>
    public Written abbr(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Abbr> text) => text.End();
    /// <summary><c>&lt;abbr&gt;</c> with attributes and text, and values and elements in the holes: an abbreviation. Its title says what it stands for.</summary>
    public Written abbr(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Abbr> text) => text.End();
    /// <summary>Opens <c>&lt;abbr&gt;</c>, for a <c>using</c> block: an abbreviation. Its title says what it stands for.</summary>
    public Tag abbr(params ReadOnlySpan<Attr> attrs) => Open("abbr", attrs);

    /// <summary><c>&lt;cite&gt;</c> with text: the title of a book, film or other work.</summary>
    public Written cite(string? text) => Element("cite", default, text);
    /// <summary><c>&lt;cite&gt;</c> with an attribute and text: the title of a book, film or other work.</summary>
    public Written cite(Attr attr, string? text) => Element("cite", new(in attr), text);
    /// <summary><c>&lt;cite&gt;</c> with attributes and text: the title of a book, film or other work.</summary>
    public Written cite(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("cite", attrs, text);
    /// <summary><c>&lt;cite&gt;</c> with text, and values and elements in the holes: the title of a book, film or other work.</summary>
    public Written cite([InterpolatedStringHandlerArgument("")] Content<Elements.Cite> text) => text.End();
    /// <summary><c>&lt;cite&gt;</c> with an attribute and text, and values and elements in the holes: the title of a book, film or other work.</summary>
    public Written cite(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Cite> text) => text.End();
    /// <summary><c>&lt;cite&gt;</c> with attributes and text, and values and elements in the holes: the title of a book, film or other work.</summary>
    public Written cite(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Cite> text) => text.End();
    /// <summary>Opens <c>&lt;cite&gt;</c>, for a <c>using</c> block: the title of a book, film or other work.</summary>
    public Tag cite(params ReadOnlySpan<Attr> attrs) => Open("cite", attrs);

    /// <summary><c>&lt;q&gt;</c> with text: a short quotation. The browser adds the quotation marks.</summary>
    public Written q(string? text) => Element("q", default, text);
    /// <summary><c>&lt;q&gt;</c> with an attribute and text: a short quotation. The browser adds the quotation marks.</summary>
    public Written q(Attr attr, string? text) => Element("q", new(in attr), text);
    /// <summary><c>&lt;q&gt;</c> with attributes and text: a short quotation. The browser adds the quotation marks.</summary>
    public Written q(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("q", attrs, text);
    /// <summary><c>&lt;q&gt;</c> with text, and values and elements in the holes: a short quotation. The browser adds the quotation marks.</summary>
    public Written q([InterpolatedStringHandlerArgument("")] Content<Elements.Q> text) => text.End();
    /// <summary><c>&lt;q&gt;</c> with an attribute and text, and values and elements in the holes: a short quotation. The browser adds the quotation marks.</summary>
    public Written q(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Q> text) => text.End();
    /// <summary><c>&lt;q&gt;</c> with attributes and text, and values and elements in the holes: a short quotation. The browser adds the quotation marks.</summary>
    public Written q(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Q> text) => text.End();
    /// <summary>Opens <c>&lt;q&gt;</c>, for a <c>using</c> block: a short quotation. The browser adds the quotation marks.</summary>
    public Tag q(params ReadOnlySpan<Attr> attrs) => Open("q", attrs);

    /// <summary><c>&lt;dfn&gt;</c> with text: a term where it's defined.</summary>
    public Written dfn(string? text) => Element("dfn", default, text);
    /// <summary><c>&lt;dfn&gt;</c> with an attribute and text: a term where it's defined.</summary>
    public Written dfn(Attr attr, string? text) => Element("dfn", new(in attr), text);
    /// <summary><c>&lt;dfn&gt;</c> with attributes and text: a term where it's defined.</summary>
    public Written dfn(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("dfn", attrs, text);
    /// <summary><c>&lt;dfn&gt;</c> with text, and values and elements in the holes: a term where it's defined.</summary>
    public Written dfn([InterpolatedStringHandlerArgument("")] Content<Elements.Dfn> text) => text.End();
    /// <summary><c>&lt;dfn&gt;</c> with an attribute and text, and values and elements in the holes: a term where it's defined.</summary>
    public Written dfn(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Dfn> text) => text.End();
    /// <summary><c>&lt;dfn&gt;</c> with attributes and text, and values and elements in the holes: a term where it's defined.</summary>
    public Written dfn(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Dfn> text) => text.End();
    /// <summary>Opens <c>&lt;dfn&gt;</c>, for a <c>using</c> block: a term where it's defined.</summary>
    public Tag dfn(params ReadOnlySpan<Attr> attrs) => Open("dfn", attrs);

    /// <summary><c>&lt;code&gt;</c> with text: code.</summary>
    public Written code(string? text) => Element("code", default, text);
    /// <summary><c>&lt;code&gt;</c> with an attribute and text: code.</summary>
    public Written code(Attr attr, string? text) => Element("code", new(in attr), text);
    /// <summary><c>&lt;code&gt;</c> with attributes and text: code.</summary>
    public Written code(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("code", attrs, text);
    /// <summary><c>&lt;code&gt;</c> with text, and values and elements in the holes: code.</summary>
    public Written code([InterpolatedStringHandlerArgument("")] Content<Elements.Code> text) => text.End();
    /// <summary><c>&lt;code&gt;</c> with an attribute and text, and values and elements in the holes: code.</summary>
    public Written code(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Code> text) => text.End();
    /// <summary><c>&lt;code&gt;</c> with attributes and text, and values and elements in the holes: code.</summary>
    public Written code(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Code> text) => text.End();
    /// <summary>Opens <c>&lt;code&gt;</c>, for a <c>using</c> block: code.</summary>
    public Tag code(params ReadOnlySpan<Attr> attrs) => Open("code", attrs);

    /// <summary><c>&lt;kbd&gt;</c> with text: a key to press.</summary>
    public Written kbd(string? text) => Element("kbd", default, text);
    /// <summary><c>&lt;kbd&gt;</c> with an attribute and text: a key to press.</summary>
    public Written kbd(Attr attr, string? text) => Element("kbd", new(in attr), text);
    /// <summary><c>&lt;kbd&gt;</c> with attributes and text: a key to press.</summary>
    public Written kbd(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("kbd", attrs, text);
    /// <summary><c>&lt;kbd&gt;</c> with text, and values and elements in the holes: a key to press.</summary>
    public Written kbd([InterpolatedStringHandlerArgument("")] Content<Elements.Kbd> text) => text.End();
    /// <summary><c>&lt;kbd&gt;</c> with an attribute and text, and values and elements in the holes: a key to press.</summary>
    public Written kbd(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Kbd> text) => text.End();
    /// <summary><c>&lt;kbd&gt;</c> with attributes and text, and values and elements in the holes: a key to press.</summary>
    public Written kbd(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Kbd> text) => text.End();
    /// <summary>Opens <c>&lt;kbd&gt;</c>, for a <c>using</c> block: a key to press.</summary>
    public Tag kbd(params ReadOnlySpan<Attr> attrs) => Open("kbd", attrs);

    /// <summary><c>&lt;samp&gt;</c> with text: a program's output.</summary>
    public Written samp(string? text) => Element("samp", default, text);
    /// <summary><c>&lt;samp&gt;</c> with an attribute and text: a program's output.</summary>
    public Written samp(Attr attr, string? text) => Element("samp", new(in attr), text);
    /// <summary><c>&lt;samp&gt;</c> with attributes and text: a program's output.</summary>
    public Written samp(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("samp", attrs, text);
    /// <summary><c>&lt;samp&gt;</c> with text, and values and elements in the holes: a program's output.</summary>
    public Written samp([InterpolatedStringHandlerArgument("")] Content<Elements.Samp> text) => text.End();
    /// <summary><c>&lt;samp&gt;</c> with an attribute and text, and values and elements in the holes: a program's output.</summary>
    public Written samp(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Samp> text) => text.End();
    /// <summary><c>&lt;samp&gt;</c> with attributes and text, and values and elements in the holes: a program's output.</summary>
    public Written samp(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Samp> text) => text.End();
    /// <summary>Opens <c>&lt;samp&gt;</c>, for a <c>using</c> block: a program's output.</summary>
    public Tag samp(params ReadOnlySpan<Attr> attrs) => Open("samp", attrs);

    /// <summary><c>&lt;var&gt;</c> with text: a variable.</summary>
    public Written @var(string? text) => Element("var", default, text);
    /// <summary><c>&lt;var&gt;</c> with an attribute and text: a variable.</summary>
    public Written @var(Attr attr, string? text) => Element("var", new(in attr), text);
    /// <summary><c>&lt;var&gt;</c> with attributes and text: a variable.</summary>
    public Written @var(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("var", attrs, text);
    /// <summary><c>&lt;var&gt;</c> with text, and values and elements in the holes: a variable.</summary>
    public Written @var([InterpolatedStringHandlerArgument("")] Content<Elements.Var> text) => text.End();
    /// <summary><c>&lt;var&gt;</c> with an attribute and text, and values and elements in the holes: a variable.</summary>
    public Written @var(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Var> text) => text.End();
    /// <summary><c>&lt;var&gt;</c> with attributes and text, and values and elements in the holes: a variable.</summary>
    public Written @var(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Var> text) => text.End();
    /// <summary>Opens <c>&lt;var&gt;</c>, for a <c>using</c> block: a variable.</summary>
    public Tag @var(params ReadOnlySpan<Attr> attrs) => Open("var", attrs);

    /// <summary><c>&lt;sub&gt;</c> with text: lowered text, as in H2O.</summary>
    public Written sub(string? text) => Element("sub", default, text);
    /// <summary><c>&lt;sub&gt;</c> with an attribute and text: lowered text, as in H2O.</summary>
    public Written sub(Attr attr, string? text) => Element("sub", new(in attr), text);
    /// <summary><c>&lt;sub&gt;</c> with attributes and text: lowered text, as in H2O.</summary>
    public Written sub(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("sub", attrs, text);
    /// <summary><c>&lt;sub&gt;</c> with text, and values and elements in the holes: lowered text, as in H2O.</summary>
    public Written sub([InterpolatedStringHandlerArgument("")] Content<Elements.Sub> text) => text.End();
    /// <summary><c>&lt;sub&gt;</c> with an attribute and text, and values and elements in the holes: lowered text, as in H2O.</summary>
    public Written sub(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Sub> text) => text.End();
    /// <summary><c>&lt;sub&gt;</c> with attributes and text, and values and elements in the holes: lowered text, as in H2O.</summary>
    public Written sub(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Sub> text) => text.End();
    /// <summary>Opens <c>&lt;sub&gt;</c>, for a <c>using</c> block: lowered text, as in H2O.</summary>
    public Tag sub(params ReadOnlySpan<Attr> attrs) => Open("sub", attrs);

    /// <summary><c>&lt;sup&gt;</c> with text: raised text, as in x2.</summary>
    public Written sup(string? text) => Element("sup", default, text);
    /// <summary><c>&lt;sup&gt;</c> with an attribute and text: raised text, as in x2.</summary>
    public Written sup(Attr attr, string? text) => Element("sup", new(in attr), text);
    /// <summary><c>&lt;sup&gt;</c> with attributes and text: raised text, as in x2.</summary>
    public Written sup(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("sup", attrs, text);
    /// <summary><c>&lt;sup&gt;</c> with text, and values and elements in the holes: raised text, as in x2.</summary>
    public Written sup([InterpolatedStringHandlerArgument("")] Content<Elements.Sup> text) => text.End();
    /// <summary><c>&lt;sup&gt;</c> with an attribute and text, and values and elements in the holes: raised text, as in x2.</summary>
    public Written sup(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Sup> text) => text.End();
    /// <summary><c>&lt;sup&gt;</c> with attributes and text, and values and elements in the holes: raised text, as in x2.</summary>
    public Written sup(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Sup> text) => text.End();
    /// <summary>Opens <c>&lt;sup&gt;</c>, for a <c>using</c> block: raised text, as in x2.</summary>
    public Tag sup(params ReadOnlySpan<Attr> attrs) => Open("sup", attrs);

    /// <summary><c>&lt;time&gt;</c> with text: a date or time. _datetime gives it in a form programs can read.</summary>
    public Written time(string? text) => Element("time", default, text);
    /// <summary><c>&lt;time&gt;</c> with an attribute and text: a date or time. _datetime gives it in a form programs can read.</summary>
    public Written time(Attr attr, string? text) => Element("time", new(in attr), text);
    /// <summary><c>&lt;time&gt;</c> with attributes and text: a date or time. _datetime gives it in a form programs can read.</summary>
    public Written time(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("time", attrs, text);
    /// <summary><c>&lt;time&gt;</c> with text, and values and elements in the holes: a date or time. _datetime gives it in a form programs can read.</summary>
    public Written time([InterpolatedStringHandlerArgument("")] Content<Elements.Time> text) => text.End();
    /// <summary><c>&lt;time&gt;</c> with an attribute and text, and values and elements in the holes: a date or time. _datetime gives it in a form programs can read.</summary>
    public Written time(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Time> text) => text.End();
    /// <summary><c>&lt;time&gt;</c> with attributes and text, and values and elements in the holes: a date or time. _datetime gives it in a form programs can read.</summary>
    public Written time(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Time> text) => text.End();
    /// <summary>Opens <c>&lt;time&gt;</c>, for a <c>using</c> block: a date or time. _datetime gives it in a form programs can read.</summary>
    public Tag time(params ReadOnlySpan<Attr> attrs) => Open("time", attrs);

    /// <summary><c>&lt;data&gt;</c> with text: text with a value that programs can read.</summary>
    public Written data(string? text) => Element("data", default, text);
    /// <summary><c>&lt;data&gt;</c> with an attribute and text: text with a value that programs can read.</summary>
    public Written data(Attr attr, string? text) => Element("data", new(in attr), text);
    /// <summary><c>&lt;data&gt;</c> with attributes and text: text with a value that programs can read.</summary>
    public Written data(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("data", attrs, text);
    /// <summary><c>&lt;data&gt;</c> with text, and values and elements in the holes: text with a value that programs can read.</summary>
    public Written data([InterpolatedStringHandlerArgument("")] Content<Elements.Data> text) => text.End();
    /// <summary><c>&lt;data&gt;</c> with an attribute and text, and values and elements in the holes: text with a value that programs can read.</summary>
    public Written data(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Data> text) => text.End();
    /// <summary><c>&lt;data&gt;</c> with attributes and text, and values and elements in the holes: text with a value that programs can read.</summary>
    public Written data(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Data> text) => text.End();
    /// <summary>Opens <c>&lt;data&gt;</c>, for a <c>using</c> block: text with a value that programs can read.</summary>
    public Tag data(params ReadOnlySpan<Attr> attrs) => Open("data", attrs);

    /// <summary><c>&lt;del&gt;</c> with text: deleted text.</summary>
    public Written del(string? text) => Element("del", default, text);
    /// <summary><c>&lt;del&gt;</c> with an attribute and text: deleted text.</summary>
    public Written del(Attr attr, string? text) => Element("del", new(in attr), text);
    /// <summary><c>&lt;del&gt;</c> with attributes and text: deleted text.</summary>
    public Written del(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("del", attrs, text);
    /// <summary><c>&lt;del&gt;</c> with text, and values and elements in the holes: deleted text.</summary>
    public Written del([InterpolatedStringHandlerArgument("")] Content<Elements.Del> text) => text.End();
    /// <summary><c>&lt;del&gt;</c> with an attribute and text, and values and elements in the holes: deleted text.</summary>
    public Written del(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Del> text) => text.End();
    /// <summary><c>&lt;del&gt;</c> with attributes and text, and values and elements in the holes: deleted text.</summary>
    public Written del(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Del> text) => text.End();
    /// <summary>Opens <c>&lt;del&gt;</c>, for a <c>using</c> block: deleted text.</summary>
    public Tag del(params ReadOnlySpan<Attr> attrs) => Open("del", attrs);

    /// <summary><c>&lt;ins&gt;</c> with text: inserted text.</summary>
    public Written ins(string? text) => Element("ins", default, text);
    /// <summary><c>&lt;ins&gt;</c> with an attribute and text: inserted text.</summary>
    public Written ins(Attr attr, string? text) => Element("ins", new(in attr), text);
    /// <summary><c>&lt;ins&gt;</c> with attributes and text: inserted text.</summary>
    public Written ins(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("ins", attrs, text);
    /// <summary><c>&lt;ins&gt;</c> with text, and values and elements in the holes: inserted text.</summary>
    public Written ins([InterpolatedStringHandlerArgument("")] Content<Elements.Ins> text) => text.End();
    /// <summary><c>&lt;ins&gt;</c> with an attribute and text, and values and elements in the holes: inserted text.</summary>
    public Written ins(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Ins> text) => text.End();
    /// <summary><c>&lt;ins&gt;</c> with attributes and text, and values and elements in the holes: inserted text.</summary>
    public Written ins(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Ins> text) => text.End();
    /// <summary>Opens <c>&lt;ins&gt;</c>, for a <c>using</c> block: inserted text.</summary>
    public Tag ins(params ReadOnlySpan<Attr> attrs) => Open("ins", attrs);

    /// <summary><c>&lt;bdi&gt;</c> with text: text whose direction is worked out on its own, such as a user name.</summary>
    public Written bdi(string? text) => Element("bdi", default, text);
    /// <summary><c>&lt;bdi&gt;</c> with an attribute and text: text whose direction is worked out on its own, such as a user name.</summary>
    public Written bdi(Attr attr, string? text) => Element("bdi", new(in attr), text);
    /// <summary><c>&lt;bdi&gt;</c> with attributes and text: text whose direction is worked out on its own, such as a user name.</summary>
    public Written bdi(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("bdi", attrs, text);
    /// <summary><c>&lt;bdi&gt;</c> with text, and values and elements in the holes: text whose direction is worked out on its own, such as a user name.</summary>
    public Written bdi([InterpolatedStringHandlerArgument("")] Content<Elements.Bdi> text) => text.End();
    /// <summary><c>&lt;bdi&gt;</c> with an attribute and text, and values and elements in the holes: text whose direction is worked out on its own, such as a user name.</summary>
    public Written bdi(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Bdi> text) => text.End();
    /// <summary><c>&lt;bdi&gt;</c> with attributes and text, and values and elements in the holes: text whose direction is worked out on its own, such as a user name.</summary>
    public Written bdi(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Bdi> text) => text.End();
    /// <summary>Opens <c>&lt;bdi&gt;</c>, for a <c>using</c> block: text whose direction is worked out on its own, such as a user name.</summary>
    public Tag bdi(params ReadOnlySpan<Attr> attrs) => Open("bdi", attrs);

    /// <summary><c>&lt;bdo&gt;</c> with text: text in the direction you give.</summary>
    public Written bdo(string? text) => Element("bdo", default, text);
    /// <summary><c>&lt;bdo&gt;</c> with an attribute and text: text in the direction you give.</summary>
    public Written bdo(Attr attr, string? text) => Element("bdo", new(in attr), text);
    /// <summary><c>&lt;bdo&gt;</c> with attributes and text: text in the direction you give.</summary>
    public Written bdo(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("bdo", attrs, text);
    /// <summary><c>&lt;bdo&gt;</c> with text, and values and elements in the holes: text in the direction you give.</summary>
    public Written bdo([InterpolatedStringHandlerArgument("")] Content<Elements.Bdo> text) => text.End();
    /// <summary><c>&lt;bdo&gt;</c> with an attribute and text, and values and elements in the holes: text in the direction you give.</summary>
    public Written bdo(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Bdo> text) => text.End();
    /// <summary><c>&lt;bdo&gt;</c> with attributes and text, and values and elements in the holes: text in the direction you give.</summary>
    public Written bdo(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Bdo> text) => text.End();
    /// <summary>Opens <c>&lt;bdo&gt;</c>, for a <c>using</c> block: text in the direction you give.</summary>
    public Tag bdo(params ReadOnlySpan<Attr> attrs) => Open("bdo", attrs);

    /// <summary><c>&lt;ruby&gt;</c> with text: text with its pronunciation above it.</summary>
    public Written ruby(string? text) => Element("ruby", default, text);
    /// <summary><c>&lt;ruby&gt;</c> with an attribute and text: text with its pronunciation above it.</summary>
    public Written ruby(Attr attr, string? text) => Element("ruby", new(in attr), text);
    /// <summary><c>&lt;ruby&gt;</c> with attributes and text: text with its pronunciation above it.</summary>
    public Written ruby(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("ruby", attrs, text);
    /// <summary><c>&lt;ruby&gt;</c> with text, and values and elements in the holes: text with its pronunciation above it.</summary>
    public Written ruby([InterpolatedStringHandlerArgument("")] Content<Elements.Ruby> text) => text.End();
    /// <summary><c>&lt;ruby&gt;</c> with an attribute and text, and values and elements in the holes: text with its pronunciation above it.</summary>
    public Written ruby(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Ruby> text) => text.End();
    /// <summary><c>&lt;ruby&gt;</c> with attributes and text, and values and elements in the holes: text with its pronunciation above it.</summary>
    public Written ruby(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Ruby> text) => text.End();
    /// <summary>Opens <c>&lt;ruby&gt;</c>, for a <c>using</c> block: text with its pronunciation above it.</summary>
    public Tag ruby(params ReadOnlySpan<Attr> attrs) => Open("ruby", attrs);

    /// <summary><c>&lt;rt&gt;</c> with text: the pronunciation in a ruby.</summary>
    public Written rt(string? text) => Element("rt", default, text);
    /// <summary><c>&lt;rt&gt;</c> with an attribute and text: the pronunciation in a ruby.</summary>
    public Written rt(Attr attr, string? text) => Element("rt", new(in attr), text);
    /// <summary><c>&lt;rt&gt;</c> with attributes and text: the pronunciation in a ruby.</summary>
    public Written rt(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("rt", attrs, text);
    /// <summary><c>&lt;rt&gt;</c> with text, and values and elements in the holes: the pronunciation in a ruby.</summary>
    public Written rt([InterpolatedStringHandlerArgument("")] Content<Elements.Rt> text) => text.End();
    /// <summary><c>&lt;rt&gt;</c> with an attribute and text, and values and elements in the holes: the pronunciation in a ruby.</summary>
    public Written rt(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Rt> text) => text.End();
    /// <summary><c>&lt;rt&gt;</c> with attributes and text, and values and elements in the holes: the pronunciation in a ruby.</summary>
    public Written rt(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Rt> text) => text.End();
    /// <summary>Opens <c>&lt;rt&gt;</c>, for a <c>using</c> block: the pronunciation in a ruby.</summary>
    public Tag rt(params ReadOnlySpan<Attr> attrs) => Open("rt", attrs);

    /// <summary><c>&lt;rp&gt;</c> with text: a bracket around an rt, for browsers without ruby.</summary>
    public Written rp(string? text) => Element("rp", default, text);
    /// <summary><c>&lt;rp&gt;</c> with an attribute and text: a bracket around an rt, for browsers without ruby.</summary>
    public Written rp(Attr attr, string? text) => Element("rp", new(in attr), text);
    /// <summary><c>&lt;rp&gt;</c> with attributes and text: a bracket around an rt, for browsers without ruby.</summary>
    public Written rp(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("rp", attrs, text);
    /// <summary><c>&lt;rp&gt;</c> with text, and values and elements in the holes: a bracket around an rt, for browsers without ruby.</summary>
    public Written rp([InterpolatedStringHandlerArgument("")] Content<Elements.Rp> text) => text.End();
    /// <summary><c>&lt;rp&gt;</c> with an attribute and text, and values and elements in the holes: a bracket around an rt, for browsers without ruby.</summary>
    public Written rp(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Rp> text) => text.End();
    /// <summary><c>&lt;rp&gt;</c> with attributes and text, and values and elements in the holes: a bracket around an rt, for browsers without ruby.</summary>
    public Written rp(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Rp> text) => text.End();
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
    public Written picture(string? text) => Element("picture", default, text);
    /// <summary><c>&lt;picture&gt;</c> with an attribute and text: a picture with several sources.</summary>
    public Written picture(Attr attr, string? text) => Element("picture", new(in attr), text);
    /// <summary><c>&lt;picture&gt;</c> with attributes and text: a picture with several sources.</summary>
    public Written picture(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("picture", attrs, text);
    /// <summary><c>&lt;picture&gt;</c> with text, and values and elements in the holes: a picture with several sources.</summary>
    public Written picture([InterpolatedStringHandlerArgument("")] Content<Elements.Picture> text) => text.End();
    /// <summary><c>&lt;picture&gt;</c> with an attribute and text, and values and elements in the holes: a picture with several sources.</summary>
    public Written picture(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Picture> text) => text.End();
    /// <summary><c>&lt;picture&gt;</c> with attributes and text, and values and elements in the holes: a picture with several sources.</summary>
    public Written picture(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Picture> text) => text.End();
    /// <summary>Opens <c>&lt;picture&gt;</c>, for a <c>using</c> block: a picture with several sources.</summary>
    public Tag picture(params ReadOnlySpan<Attr> attrs) => Open("picture", attrs);

    /// <summary><c>&lt;source&gt;</c>: one source of a picture, audio or video.</summary>
    public Written source(params ReadOnlySpan<Attr> attrs) => Void("source", attrs);

    /// <summary><c>&lt;audio&gt;</c> with text: a sound player.</summary>
    public Written audio(string? text) => Element("audio", default, text);
    /// <summary><c>&lt;audio&gt;</c> with an attribute and text: a sound player.</summary>
    public Written audio(Attr attr, string? text) => Element("audio", new(in attr), text);
    /// <summary><c>&lt;audio&gt;</c> with attributes and text: a sound player.</summary>
    public Written audio(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("audio", attrs, text);
    /// <summary><c>&lt;audio&gt;</c> with text, and values and elements in the holes: a sound player.</summary>
    public Written audio([InterpolatedStringHandlerArgument("")] Content<Elements.Audio> text) => text.End();
    /// <summary><c>&lt;audio&gt;</c> with an attribute and text, and values and elements in the holes: a sound player.</summary>
    public Written audio(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Audio> text) => text.End();
    /// <summary><c>&lt;audio&gt;</c> with attributes and text, and values and elements in the holes: a sound player.</summary>
    public Written audio(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Audio> text) => text.End();
    /// <summary>Opens <c>&lt;audio&gt;</c>, for a <c>using</c> block: a sound player.</summary>
    public Tag audio(params ReadOnlySpan<Attr> attrs) => Open("audio", attrs);

    /// <summary><c>&lt;video&gt;</c> with text: a video player.</summary>
    public Written video(string? text) => Element("video", default, text);
    /// <summary><c>&lt;video&gt;</c> with an attribute and text: a video player.</summary>
    public Written video(Attr attr, string? text) => Element("video", new(in attr), text);
    /// <summary><c>&lt;video&gt;</c> with attributes and text: a video player.</summary>
    public Written video(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("video", attrs, text);
    /// <summary><c>&lt;video&gt;</c> with text, and values and elements in the holes: a video player.</summary>
    public Written video([InterpolatedStringHandlerArgument("")] Content<Elements.Video> text) => text.End();
    /// <summary><c>&lt;video&gt;</c> with an attribute and text, and values and elements in the holes: a video player.</summary>
    public Written video(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Video> text) => text.End();
    /// <summary><c>&lt;video&gt;</c> with attributes and text, and values and elements in the holes: a video player.</summary>
    public Written video(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Video> text) => text.End();
    /// <summary>Opens <c>&lt;video&gt;</c>, for a <c>using</c> block: a video player.</summary>
    public Tag video(params ReadOnlySpan<Attr> attrs) => Open("video", attrs);

    /// <summary><c>&lt;track&gt;</c>: subtitles for a video.</summary>
    public Written track(params ReadOnlySpan<Attr> attrs) => Void("track", attrs);

    /// <summary><c>&lt;canvas&gt;</c> with text: an area that JavaScript draws on.</summary>
    public Written canvas(string? text) => Element("canvas", default, text);
    /// <summary><c>&lt;canvas&gt;</c> with an attribute and text: an area that JavaScript draws on.</summary>
    public Written canvas(Attr attr, string? text) => Element("canvas", new(in attr), text);
    /// <summary><c>&lt;canvas&gt;</c> with attributes and text: an area that JavaScript draws on.</summary>
    public Written canvas(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("canvas", attrs, text);
    /// <summary><c>&lt;canvas&gt;</c> with text, and values and elements in the holes: an area that JavaScript draws on.</summary>
    public Written canvas([InterpolatedStringHandlerArgument("")] Content<Elements.Canvas> text) => text.End();
    /// <summary><c>&lt;canvas&gt;</c> with an attribute and text, and values and elements in the holes: an area that JavaScript draws on.</summary>
    public Written canvas(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Canvas> text) => text.End();
    /// <summary><c>&lt;canvas&gt;</c> with attributes and text, and values and elements in the holes: an area that JavaScript draws on.</summary>
    public Written canvas(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Canvas> text) => text.End();
    /// <summary>Opens <c>&lt;canvas&gt;</c>, for a <c>using</c> block: an area that JavaScript draws on.</summary>
    public Tag canvas(params ReadOnlySpan<Attr> attrs) => Open("canvas", attrs);

    /// <summary><c>&lt;svg&gt;</c> with text: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Written svg(string? text) => Element("svg", default, text);
    /// <summary><c>&lt;svg&gt;</c> with an attribute and text: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Written svg(Attr attr, string? text) => Element("svg", new(in attr), text);
    /// <summary><c>&lt;svg&gt;</c> with attributes and text: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Written svg(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("svg", attrs, text);
    /// <summary><c>&lt;svg&gt;</c> with text, and values and elements in the holes: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Written svg([InterpolatedStringHandlerArgument("")] Content<Elements.Svg> text) => text.End();
    /// <summary><c>&lt;svg&gt;</c> with an attribute and text, and values and elements in the holes: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Written svg(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Svg> text) => text.End();
    /// <summary><c>&lt;svg&gt;</c> with attributes and text, and values and elements in the holes: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Written svg(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Svg> text) => text.End();
    /// <summary>Opens <c>&lt;svg&gt;</c>, for a <c>using</c> block: a drawing. Its shapes are h.tag("path", "", _attr("d", ...)), or h.raw(...) for a whole icon.</summary>
    public Tag svg(params ReadOnlySpan<Attr> attrs) => Open("svg", attrs);

    /// <summary><c>&lt;math&gt;</c> with text: a formula, in MathML.</summary>
    public Written math(string? text) => Element("math", default, text);
    /// <summary><c>&lt;math&gt;</c> with an attribute and text: a formula, in MathML.</summary>
    public Written math(Attr attr, string? text) => Element("math", new(in attr), text);
    /// <summary><c>&lt;math&gt;</c> with attributes and text: a formula, in MathML.</summary>
    public Written math(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("math", attrs, text);
    /// <summary><c>&lt;math&gt;</c> with text, and values and elements in the holes: a formula, in MathML.</summary>
    public Written math([InterpolatedStringHandlerArgument("")] Content<Elements.Math> text) => text.End();
    /// <summary><c>&lt;math&gt;</c> with an attribute and text, and values and elements in the holes: a formula, in MathML.</summary>
    public Written math(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Math> text) => text.End();
    /// <summary><c>&lt;math&gt;</c> with attributes and text, and values and elements in the holes: a formula, in MathML.</summary>
    public Written math(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Math> text) => text.End();
    /// <summary>Opens <c>&lt;math&gt;</c>, for a <c>using</c> block: a formula, in MathML.</summary>
    public Tag math(params ReadOnlySpan<Attr> attrs) => Open("math", attrs);

    /// <summary><c>&lt;map&gt;</c> with text: clickable areas on a picture.</summary>
    public Written map(string? text) => Element("map", default, text);
    /// <summary><c>&lt;map&gt;</c> with an attribute and text: clickable areas on a picture.</summary>
    public Written map(Attr attr, string? text) => Element("map", new(in attr), text);
    /// <summary><c>&lt;map&gt;</c> with attributes and text: clickable areas on a picture.</summary>
    public Written map(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("map", attrs, text);
    /// <summary><c>&lt;map&gt;</c> with text, and values and elements in the holes: clickable areas on a picture.</summary>
    public Written map([InterpolatedStringHandlerArgument("")] Content<Elements.Map> text) => text.End();
    /// <summary><c>&lt;map&gt;</c> with an attribute and text, and values and elements in the holes: clickable areas on a picture.</summary>
    public Written map(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Map> text) => text.End();
    /// <summary><c>&lt;map&gt;</c> with attributes and text, and values and elements in the holes: clickable areas on a picture.</summary>
    public Written map(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Map> text) => text.End();
    /// <summary>Opens <c>&lt;map&gt;</c>, for a <c>using</c> block: clickable areas on a picture.</summary>
    public Tag map(params ReadOnlySpan<Attr> attrs) => Open("map", attrs);

    /// <summary><c>&lt;area&gt;</c>: one area in a map.</summary>
    public Written area(params ReadOnlySpan<Attr> attrs) => Void("area", attrs);

    /// <summary><c>&lt;iframe&gt;</c>: another page inside this one.</summary>
    public Written iframe(params ReadOnlySpan<Attr> attrs) => Element("iframe", attrs, null);

    /// <summary><c>&lt;embed&gt;</c>: content shown by a plug-in.</summary>
    public Written embed(params ReadOnlySpan<Attr> attrs) => Void("embed", attrs);

    /// <summary><c>&lt;object&gt;</c> with text: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Written @object(string? text) => Element("object", default, text);
    /// <summary><c>&lt;object&gt;</c> with an attribute and text: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Written @object(Attr attr, string? text) => Element("object", new(in attr), text);
    /// <summary><c>&lt;object&gt;</c> with attributes and text: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Written @object(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("object", attrs, text);
    /// <summary><c>&lt;object&gt;</c> with text, and values and elements in the holes: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Written @object([InterpolatedStringHandlerArgument("")] Content<Elements.Object> text) => text.End();
    /// <summary><c>&lt;object&gt;</c> with an attribute and text, and values and elements in the holes: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Written @object(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Object> text) => text.End();
    /// <summary><c>&lt;object&gt;</c> with attributes and text, and values and elements in the holes: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Written @object(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Object> text) => text.End();
    /// <summary>Opens <c>&lt;object&gt;</c>, for a <c>using</c> block: an embedded file, such as a PDF. Its URL is _attr("data", url).</summary>
    public Tag @object(params ReadOnlySpan<Attr> attrs) => Open("object", attrs);

    // Tables

    /// <summary><c>&lt;table&gt;</c> with text: a table.</summary>
    public Written table(string? text) => Element("table", default, text);
    /// <summary><c>&lt;table&gt;</c> with an attribute and text: a table.</summary>
    public Written table(Attr attr, string? text) => Element("table", new(in attr), text);
    /// <summary><c>&lt;table&gt;</c> with attributes and text: a table.</summary>
    public Written table(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("table", attrs, text);
    /// <summary><c>&lt;table&gt;</c> with text, and values and elements in the holes: a table.</summary>
    public Written table([InterpolatedStringHandlerArgument("")] Content<Elements.Table> text) => text.End();
    /// <summary><c>&lt;table&gt;</c> with an attribute and text, and values and elements in the holes: a table.</summary>
    public Written table(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Table> text) => text.End();
    /// <summary><c>&lt;table&gt;</c> with attributes and text, and values and elements in the holes: a table.</summary>
    public Written table(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Table> text) => text.End();
    /// <summary>Opens <c>&lt;table&gt;</c>, for a <c>using</c> block: a table.</summary>
    public Tag table(params ReadOnlySpan<Attr> attrs) => Open("table", attrs);

    /// <summary><c>&lt;caption&gt;</c> with text: the table's title.</summary>
    public Written caption(string? text) => Element("caption", default, text);
    /// <summary><c>&lt;caption&gt;</c> with an attribute and text: the table's title.</summary>
    public Written caption(Attr attr, string? text) => Element("caption", new(in attr), text);
    /// <summary><c>&lt;caption&gt;</c> with attributes and text: the table's title.</summary>
    public Written caption(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("caption", attrs, text);
    /// <summary><c>&lt;caption&gt;</c> with text, and values and elements in the holes: the table's title.</summary>
    public Written caption([InterpolatedStringHandlerArgument("")] Content<Elements.Caption> text) => text.End();
    /// <summary><c>&lt;caption&gt;</c> with an attribute and text, and values and elements in the holes: the table's title.</summary>
    public Written caption(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Caption> text) => text.End();
    /// <summary><c>&lt;caption&gt;</c> with attributes and text, and values and elements in the holes: the table's title.</summary>
    public Written caption(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Caption> text) => text.End();
    /// <summary>Opens <c>&lt;caption&gt;</c>, for a <c>using</c> block: the table's title.</summary>
    public Tag caption(params ReadOnlySpan<Attr> attrs) => Open("caption", attrs);

    /// <summary><c>&lt;colgroup&gt;</c> with text: a group of columns.</summary>
    public Written colgroup(string? text) => Element("colgroup", default, text);
    /// <summary><c>&lt;colgroup&gt;</c> with an attribute and text: a group of columns.</summary>
    public Written colgroup(Attr attr, string? text) => Element("colgroup", new(in attr), text);
    /// <summary><c>&lt;colgroup&gt;</c> with attributes and text: a group of columns.</summary>
    public Written colgroup(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("colgroup", attrs, text);
    /// <summary><c>&lt;colgroup&gt;</c> with text, and values and elements in the holes: a group of columns.</summary>
    public Written colgroup([InterpolatedStringHandlerArgument("")] Content<Elements.Colgroup> text) => text.End();
    /// <summary><c>&lt;colgroup&gt;</c> with an attribute and text, and values and elements in the holes: a group of columns.</summary>
    public Written colgroup(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Colgroup> text) => text.End();
    /// <summary><c>&lt;colgroup&gt;</c> with attributes and text, and values and elements in the holes: a group of columns.</summary>
    public Written colgroup(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Colgroup> text) => text.End();
    /// <summary>Opens <c>&lt;colgroup&gt;</c>, for a <c>using</c> block: a group of columns.</summary>
    public Tag colgroup(params ReadOnlySpan<Attr> attrs) => Open("colgroup", attrs);

    /// <summary><c>&lt;col&gt;</c>: one or more columns in a colgroup.</summary>
    public Written col(params ReadOnlySpan<Attr> attrs) => Void("col", attrs);

    /// <summary><c>&lt;thead&gt;</c> with text: the heading rows.</summary>
    public Written thead(string? text) => Element("thead", default, text);
    /// <summary><c>&lt;thead&gt;</c> with an attribute and text: the heading rows.</summary>
    public Written thead(Attr attr, string? text) => Element("thead", new(in attr), text);
    /// <summary><c>&lt;thead&gt;</c> with attributes and text: the heading rows.</summary>
    public Written thead(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("thead", attrs, text);
    /// <summary><c>&lt;thead&gt;</c> with text, and values and elements in the holes: the heading rows.</summary>
    public Written thead([InterpolatedStringHandlerArgument("")] Content<Elements.Thead> text) => text.End();
    /// <summary><c>&lt;thead&gt;</c> with an attribute and text, and values and elements in the holes: the heading rows.</summary>
    public Written thead(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Thead> text) => text.End();
    /// <summary><c>&lt;thead&gt;</c> with attributes and text, and values and elements in the holes: the heading rows.</summary>
    public Written thead(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Thead> text) => text.End();
    /// <summary>Opens <c>&lt;thead&gt;</c>, for a <c>using</c> block: the heading rows.</summary>
    public Tag thead(params ReadOnlySpan<Attr> attrs) => Open("thead", attrs);

    /// <summary><c>&lt;tbody&gt;</c> with text: the rows.</summary>
    public Written tbody(string? text) => Element("tbody", default, text);
    /// <summary><c>&lt;tbody&gt;</c> with an attribute and text: the rows.</summary>
    public Written tbody(Attr attr, string? text) => Element("tbody", new(in attr), text);
    /// <summary><c>&lt;tbody&gt;</c> with attributes and text: the rows.</summary>
    public Written tbody(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("tbody", attrs, text);
    /// <summary><c>&lt;tbody&gt;</c> with text, and values and elements in the holes: the rows.</summary>
    public Written tbody([InterpolatedStringHandlerArgument("")] Content<Elements.Tbody> text) => text.End();
    /// <summary><c>&lt;tbody&gt;</c> with an attribute and text, and values and elements in the holes: the rows.</summary>
    public Written tbody(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Tbody> text) => text.End();
    /// <summary><c>&lt;tbody&gt;</c> with attributes and text, and values and elements in the holes: the rows.</summary>
    public Written tbody(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Tbody> text) => text.End();
    /// <summary>Opens <c>&lt;tbody&gt;</c>, for a <c>using</c> block: the rows.</summary>
    public Tag tbody(params ReadOnlySpan<Attr> attrs) => Open("tbody", attrs);

    /// <summary><c>&lt;tfoot&gt;</c> with text: the closing rows, such as totals.</summary>
    public Written tfoot(string? text) => Element("tfoot", default, text);
    /// <summary><c>&lt;tfoot&gt;</c> with an attribute and text: the closing rows, such as totals.</summary>
    public Written tfoot(Attr attr, string? text) => Element("tfoot", new(in attr), text);
    /// <summary><c>&lt;tfoot&gt;</c> with attributes and text: the closing rows, such as totals.</summary>
    public Written tfoot(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("tfoot", attrs, text);
    /// <summary><c>&lt;tfoot&gt;</c> with text, and values and elements in the holes: the closing rows, such as totals.</summary>
    public Written tfoot([InterpolatedStringHandlerArgument("")] Content<Elements.Tfoot> text) => text.End();
    /// <summary><c>&lt;tfoot&gt;</c> with an attribute and text, and values and elements in the holes: the closing rows, such as totals.</summary>
    public Written tfoot(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Tfoot> text) => text.End();
    /// <summary><c>&lt;tfoot&gt;</c> with attributes and text, and values and elements in the holes: the closing rows, such as totals.</summary>
    public Written tfoot(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Tfoot> text) => text.End();
    /// <summary>Opens <c>&lt;tfoot&gt;</c>, for a <c>using</c> block: the closing rows, such as totals.</summary>
    public Tag tfoot(params ReadOnlySpan<Attr> attrs) => Open("tfoot", attrs);

    /// <summary><c>&lt;tr&gt;</c> with text: a row.</summary>
    public Written tr(string? text) => Element("tr", default, text);
    /// <summary><c>&lt;tr&gt;</c> with an attribute and text: a row.</summary>
    public Written tr(Attr attr, string? text) => Element("tr", new(in attr), text);
    /// <summary><c>&lt;tr&gt;</c> with attributes and text: a row.</summary>
    public Written tr(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("tr", attrs, text);
    /// <summary><c>&lt;tr&gt;</c> with text, and values and elements in the holes: a row.</summary>
    public Written tr([InterpolatedStringHandlerArgument("")] Content<Elements.Tr> text) => text.End();
    /// <summary><c>&lt;tr&gt;</c> with an attribute and text, and values and elements in the holes: a row.</summary>
    public Written tr(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Tr> text) => text.End();
    /// <summary><c>&lt;tr&gt;</c> with attributes and text, and values and elements in the holes: a row.</summary>
    public Written tr(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Tr> text) => text.End();
    /// <summary>Opens <c>&lt;tr&gt;</c>, for a <c>using</c> block: a row.</summary>
    public Tag tr(params ReadOnlySpan<Attr> attrs) => Open("tr", attrs);

    /// <summary><c>&lt;th&gt;</c> with text: a heading cell.</summary>
    public Written th(string? text) => Element("th", default, text);
    /// <summary><c>&lt;th&gt;</c> with an attribute and text: a heading cell.</summary>
    public Written th(Attr attr, string? text) => Element("th", new(in attr), text);
    /// <summary><c>&lt;th&gt;</c> with attributes and text: a heading cell.</summary>
    public Written th(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("th", attrs, text);
    /// <summary><c>&lt;th&gt;</c> with text, and values and elements in the holes: a heading cell.</summary>
    public Written th([InterpolatedStringHandlerArgument("")] Content<Elements.Th> text) => text.End();
    /// <summary><c>&lt;th&gt;</c> with an attribute and text, and values and elements in the holes: a heading cell.</summary>
    public Written th(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Th> text) => text.End();
    /// <summary><c>&lt;th&gt;</c> with attributes and text, and values and elements in the holes: a heading cell.</summary>
    public Written th(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Th> text) => text.End();
    /// <summary>Opens <c>&lt;th&gt;</c>, for a <c>using</c> block: a heading cell.</summary>
    public Tag th(params ReadOnlySpan<Attr> attrs) => Open("th", attrs);

    /// <summary><c>&lt;td&gt;</c> with text: a cell.</summary>
    public Written td(string? text) => Element("td", default, text);
    /// <summary><c>&lt;td&gt;</c> with an attribute and text: a cell.</summary>
    public Written td(Attr attr, string? text) => Element("td", new(in attr), text);
    /// <summary><c>&lt;td&gt;</c> with attributes and text: a cell.</summary>
    public Written td(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("td", attrs, text);
    /// <summary><c>&lt;td&gt;</c> with text, and values and elements in the holes: a cell.</summary>
    public Written td([InterpolatedStringHandlerArgument("")] Content<Elements.Td> text) => text.End();
    /// <summary><c>&lt;td&gt;</c> with an attribute and text, and values and elements in the holes: a cell.</summary>
    public Written td(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Td> text) => text.End();
    /// <summary><c>&lt;td&gt;</c> with attributes and text, and values and elements in the holes: a cell.</summary>
    public Written td(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Td> text) => text.End();
    /// <summary>Opens <c>&lt;td&gt;</c>, for a <c>using</c> block: a cell.</summary>
    public Tag td(params ReadOnlySpan<Attr> attrs) => Open("td", attrs);

    // Forms

    /// <summary><c>&lt;form&gt;</c> with text: a form.</summary>
    public Written form(string? text) => Element("form", default, text);
    /// <summary><c>&lt;form&gt;</c> with an attribute and text: a form.</summary>
    public Written form(Attr attr, string? text) => Element("form", new(in attr), text);
    /// <summary><c>&lt;form&gt;</c> with attributes and text: a form.</summary>
    public Written form(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("form", attrs, text);
    /// <summary><c>&lt;form&gt;</c> with text, and values and elements in the holes: a form.</summary>
    public Written form([InterpolatedStringHandlerArgument("")] Content<Elements.Form> text) => text.End();
    /// <summary><c>&lt;form&gt;</c> with an attribute and text, and values and elements in the holes: a form.</summary>
    public Written form(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Form> text) => text.End();
    /// <summary><c>&lt;form&gt;</c> with attributes and text, and values and elements in the holes: a form.</summary>
    public Written form(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Form> text) => text.End();
    /// <summary>Opens <c>&lt;form&gt;</c>, for a <c>using</c> block: a form.</summary>
    public Tag form(params ReadOnlySpan<Attr> attrs) => Open("form", attrs);

    /// <summary><c>&lt;label&gt;</c> with text: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Written label(string? text) => Element("label", default, text);
    /// <summary><c>&lt;label&gt;</c> with an attribute and text: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Written label(Attr attr, string? text) => Element("label", new(in attr), text);
    /// <summary><c>&lt;label&gt;</c> with attributes and text: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Written label(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("label", attrs, text);
    /// <summary><c>&lt;label&gt;</c> with text, and values and elements in the holes: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Written label([InterpolatedStringHandlerArgument("")] Content<Elements.Label> text) => text.End();
    /// <summary><c>&lt;label&gt;</c> with an attribute and text, and values and elements in the holes: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Written label(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Label> text) => text.End();
    /// <summary><c>&lt;label&gt;</c> with attributes and text, and values and elements in the holes: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Written label(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Label> text) => text.End();
    /// <summary>Opens <c>&lt;label&gt;</c>, for a <c>using</c> block: the name of a field. _for is the field's id, or put the field inside.</summary>
    public Tag label(params ReadOnlySpan<Attr> attrs) => Open("label", attrs);

    /// <summary><c>&lt;input&gt;</c>: a field. _type says which kind.</summary>
    public Written input(params ReadOnlySpan<Attr> attrs) => Void("input", attrs);

    /// <summary><c>&lt;button&gt;</c> with text: a button. Inside a form it submits, unless _type("button").</summary>
    public Written button(string? text) => Element("button", default, text);
    /// <summary><c>&lt;button&gt;</c> with an attribute and text: a button. Inside a form it submits, unless _type("button").</summary>
    public Written button(Attr attr, string? text) => Element("button", new(in attr), text);
    /// <summary><c>&lt;button&gt;</c> with attributes and text: a button. Inside a form it submits, unless _type("button").</summary>
    public Written button(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("button", attrs, text);
    /// <summary><c>&lt;button&gt;</c> with text, and values and elements in the holes: a button. Inside a form it submits, unless _type("button").</summary>
    public Written button([InterpolatedStringHandlerArgument("")] Content<Elements.Button> text) => text.End();
    /// <summary><c>&lt;button&gt;</c> with an attribute and text, and values and elements in the holes: a button. Inside a form it submits, unless _type("button").</summary>
    public Written button(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Button> text) => text.End();
    /// <summary><c>&lt;button&gt;</c> with attributes and text, and values and elements in the holes: a button. Inside a form it submits, unless _type("button").</summary>
    public Written button(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Button> text) => text.End();
    /// <summary>Opens <c>&lt;button&gt;</c>, for a <c>using</c> block: a button. Inside a form it submits, unless _type("button").</summary>
    public Tag button(params ReadOnlySpan<Attr> attrs) => Open("button", attrs);

    /// <summary><c>&lt;textarea&gt;</c> with text: a field for several lines. The text is its value.</summary>
    public Written textarea(string? text) => Verbatim("textarea", default, text);
    /// <summary><c>&lt;textarea&gt;</c> with an attribute and text: a field for several lines. The text is its value.</summary>
    public Written textarea(Attr attr, string? text) => Verbatim("textarea", new(in attr), text);
    /// <summary><c>&lt;textarea&gt;</c> with attributes and text: a field for several lines. The text is its value.</summary>
    public Written textarea(scoped ReadOnlySpan<Attr> attrs, string? text) => Verbatim("textarea", attrs, text);
    /// <summary><c>&lt;textarea&gt;</c> with text, and values in the holes: a field for several lines. The text is its value.</summary>
    public Written textarea([InterpolatedStringHandlerArgument("")] Content<Elements.Textarea> text) => text.End();
    /// <summary><c>&lt;textarea&gt;</c> with an attribute and text, and values in the holes: a field for several lines. The text is its value.</summary>
    public Written textarea(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Textarea> text) => text.End();
    /// <summary><c>&lt;textarea&gt;</c> with attributes and text, and values in the holes: a field for several lines. The text is its value.</summary>
    public Written textarea(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Textarea> text) => text.End();
    /// <summary><c>&lt;textarea&gt;</c>, empty: a field for several lines. The text is its value.</summary>
    public Written textarea(params ReadOnlySpan<Attr> attrs) => Verbatim("textarea", attrs, null);

    /// <summary><c>&lt;select&gt;</c> with text: a list to choose from.</summary>
    public Written select(string? text) => Element("select", default, text);
    /// <summary><c>&lt;select&gt;</c> with an attribute and text: a list to choose from.</summary>
    public Written select(Attr attr, string? text) => Element("select", new(in attr), text);
    /// <summary><c>&lt;select&gt;</c> with attributes and text: a list to choose from.</summary>
    public Written select(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("select", attrs, text);
    /// <summary><c>&lt;select&gt;</c> with text, and values and elements in the holes: a list to choose from.</summary>
    public Written select([InterpolatedStringHandlerArgument("")] Content<Elements.Select> text) => text.End();
    /// <summary><c>&lt;select&gt;</c> with an attribute and text, and values and elements in the holes: a list to choose from.</summary>
    public Written select(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Select> text) => text.End();
    /// <summary><c>&lt;select&gt;</c> with attributes and text, and values and elements in the holes: a list to choose from.</summary>
    public Written select(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Select> text) => text.End();
    /// <summary>Opens <c>&lt;select&gt;</c>, for a <c>using</c> block: a list to choose from.</summary>
    public Tag select(params ReadOnlySpan<Attr> attrs) => Open("select", attrs);

    /// <summary><c>&lt;option&gt;</c> with text: a choice in a select.</summary>
    public Written option(string? text) => Element("option", default, text);
    /// <summary><c>&lt;option&gt;</c> with an attribute and text: a choice in a select.</summary>
    public Written option(Attr attr, string? text) => Element("option", new(in attr), text);
    /// <summary><c>&lt;option&gt;</c> with attributes and text: a choice in a select.</summary>
    public Written option(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("option", attrs, text);
    /// <summary><c>&lt;option&gt;</c> with text, and values and elements in the holes: a choice in a select.</summary>
    public Written option([InterpolatedStringHandlerArgument("")] Content<Elements.Option> text) => text.End();
    /// <summary><c>&lt;option&gt;</c> with an attribute and text, and values and elements in the holes: a choice in a select.</summary>
    public Written option(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Option> text) => text.End();
    /// <summary><c>&lt;option&gt;</c> with attributes and text, and values and elements in the holes: a choice in a select.</summary>
    public Written option(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Option> text) => text.End();
    /// <summary>Opens <c>&lt;option&gt;</c>, for a <c>using</c> block: a choice in a select.</summary>
    public Tag option(params ReadOnlySpan<Attr> attrs) => Open("option", attrs);

    /// <summary><c>&lt;optgroup&gt;</c> with text: a group of choices in a select.</summary>
    public Written optgroup(string? text) => Element("optgroup", default, text);
    /// <summary><c>&lt;optgroup&gt;</c> with an attribute and text: a group of choices in a select.</summary>
    public Written optgroup(Attr attr, string? text) => Element("optgroup", new(in attr), text);
    /// <summary><c>&lt;optgroup&gt;</c> with attributes and text: a group of choices in a select.</summary>
    public Written optgroup(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("optgroup", attrs, text);
    /// <summary><c>&lt;optgroup&gt;</c> with text, and values and elements in the holes: a group of choices in a select.</summary>
    public Written optgroup([InterpolatedStringHandlerArgument("")] Content<Elements.Optgroup> text) => text.End();
    /// <summary><c>&lt;optgroup&gt;</c> with an attribute and text, and values and elements in the holes: a group of choices in a select.</summary>
    public Written optgroup(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Optgroup> text) => text.End();
    /// <summary><c>&lt;optgroup&gt;</c> with attributes and text, and values and elements in the holes: a group of choices in a select.</summary>
    public Written optgroup(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Optgroup> text) => text.End();
    /// <summary>Opens <c>&lt;optgroup&gt;</c>, for a <c>using</c> block: a group of choices in a select.</summary>
    public Tag optgroup(params ReadOnlySpan<Attr> attrs) => Open("optgroup", attrs);

    /// <summary><c>&lt;selectedcontent&gt;</c>: in a customized select, a copy of the chosen option.</summary>
    public Written selectedcontent(params ReadOnlySpan<Attr> attrs) => Element("selectedcontent", attrs, null);

    /// <summary><c>&lt;datalist&gt;</c> with text: suggestions for an input. _list on the input is this element's id.</summary>
    public Written datalist(string? text) => Element("datalist", default, text);
    /// <summary><c>&lt;datalist&gt;</c> with an attribute and text: suggestions for an input. _list on the input is this element's id.</summary>
    public Written datalist(Attr attr, string? text) => Element("datalist", new(in attr), text);
    /// <summary><c>&lt;datalist&gt;</c> with attributes and text: suggestions for an input. _list on the input is this element's id.</summary>
    public Written datalist(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("datalist", attrs, text);
    /// <summary><c>&lt;datalist&gt;</c> with text, and values and elements in the holes: suggestions for an input. _list on the input is this element's id.</summary>
    public Written datalist([InterpolatedStringHandlerArgument("")] Content<Elements.Datalist> text) => text.End();
    /// <summary><c>&lt;datalist&gt;</c> with an attribute and text, and values and elements in the holes: suggestions for an input. _list on the input is this element's id.</summary>
    public Written datalist(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Datalist> text) => text.End();
    /// <summary><c>&lt;datalist&gt;</c> with attributes and text, and values and elements in the holes: suggestions for an input. _list on the input is this element's id.</summary>
    public Written datalist(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Datalist> text) => text.End();
    /// <summary>Opens <c>&lt;datalist&gt;</c>, for a <c>using</c> block: suggestions for an input. _list on the input is this element's id.</summary>
    public Tag datalist(params ReadOnlySpan<Attr> attrs) => Open("datalist", attrs);

    /// <summary><c>&lt;fieldset&gt;</c> with text: a group of fields.</summary>
    public Written fieldset(string? text) => Element("fieldset", default, text);
    /// <summary><c>&lt;fieldset&gt;</c> with an attribute and text: a group of fields.</summary>
    public Written fieldset(Attr attr, string? text) => Element("fieldset", new(in attr), text);
    /// <summary><c>&lt;fieldset&gt;</c> with attributes and text: a group of fields.</summary>
    public Written fieldset(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("fieldset", attrs, text);
    /// <summary><c>&lt;fieldset&gt;</c> with text, and values and elements in the holes: a group of fields.</summary>
    public Written fieldset([InterpolatedStringHandlerArgument("")] Content<Elements.Fieldset> text) => text.End();
    /// <summary><c>&lt;fieldset&gt;</c> with an attribute and text, and values and elements in the holes: a group of fields.</summary>
    public Written fieldset(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Fieldset> text) => text.End();
    /// <summary><c>&lt;fieldset&gt;</c> with attributes and text, and values and elements in the holes: a group of fields.</summary>
    public Written fieldset(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Fieldset> text) => text.End();
    /// <summary>Opens <c>&lt;fieldset&gt;</c>, for a <c>using</c> block: a group of fields.</summary>
    public Tag fieldset(params ReadOnlySpan<Attr> attrs) => Open("fieldset", attrs);

    /// <summary><c>&lt;legend&gt;</c> with text: the title of a fieldset.</summary>
    public Written legend(string? text) => Element("legend", default, text);
    /// <summary><c>&lt;legend&gt;</c> with an attribute and text: the title of a fieldset.</summary>
    public Written legend(Attr attr, string? text) => Element("legend", new(in attr), text);
    /// <summary><c>&lt;legend&gt;</c> with attributes and text: the title of a fieldset.</summary>
    public Written legend(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("legend", attrs, text);
    /// <summary><c>&lt;legend&gt;</c> with text, and values and elements in the holes: the title of a fieldset.</summary>
    public Written legend([InterpolatedStringHandlerArgument("")] Content<Elements.Legend> text) => text.End();
    /// <summary><c>&lt;legend&gt;</c> with an attribute and text, and values and elements in the holes: the title of a fieldset.</summary>
    public Written legend(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Legend> text) => text.End();
    /// <summary><c>&lt;legend&gt;</c> with attributes and text, and values and elements in the holes: the title of a fieldset.</summary>
    public Written legend(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Legend> text) => text.End();
    /// <summary>Opens <c>&lt;legend&gt;</c>, for a <c>using</c> block: the title of a fieldset.</summary>
    public Tag legend(params ReadOnlySpan<Attr> attrs) => Open("legend", attrs);

    /// <summary><c>&lt;output&gt;</c> with text: the result of a calculation.</summary>
    public Written output(string? text) => Element("output", default, text);
    /// <summary><c>&lt;output&gt;</c> with an attribute and text: the result of a calculation.</summary>
    public Written output(Attr attr, string? text) => Element("output", new(in attr), text);
    /// <summary><c>&lt;output&gt;</c> with attributes and text: the result of a calculation.</summary>
    public Written output(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("output", attrs, text);
    /// <summary><c>&lt;output&gt;</c> with text, and values and elements in the holes: the result of a calculation.</summary>
    public Written output([InterpolatedStringHandlerArgument("")] Content<Elements.Output> text) => text.End();
    /// <summary><c>&lt;output&gt;</c> with an attribute and text, and values and elements in the holes: the result of a calculation.</summary>
    public Written output(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Output> text) => text.End();
    /// <summary><c>&lt;output&gt;</c> with attributes and text, and values and elements in the holes: the result of a calculation.</summary>
    public Written output(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Output> text) => text.End();
    /// <summary>Opens <c>&lt;output&gt;</c>, for a <c>using</c> block: the result of a calculation.</summary>
    public Tag output(params ReadOnlySpan<Attr> attrs) => Open("output", attrs);

    /// <summary><c>&lt;progress&gt;</c> with text: how far a task has come.</summary>
    public Written progress(string? text) => Element("progress", default, text);
    /// <summary><c>&lt;progress&gt;</c> with an attribute and text: how far a task has come.</summary>
    public Written progress(Attr attr, string? text) => Element("progress", new(in attr), text);
    /// <summary><c>&lt;progress&gt;</c> with attributes and text: how far a task has come.</summary>
    public Written progress(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("progress", attrs, text);
    /// <summary><c>&lt;progress&gt;</c> with text, and values and elements in the holes: how far a task has come.</summary>
    public Written progress([InterpolatedStringHandlerArgument("")] Content<Elements.Progress> text) => text.End();
    /// <summary><c>&lt;progress&gt;</c> with an attribute and text, and values and elements in the holes: how far a task has come.</summary>
    public Written progress(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Progress> text) => text.End();
    /// <summary><c>&lt;progress&gt;</c> with attributes and text, and values and elements in the holes: how far a task has come.</summary>
    public Written progress(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Progress> text) => text.End();
    /// <summary>Opens <c>&lt;progress&gt;</c>, for a <c>using</c> block: how far a task has come.</summary>
    public Tag progress(params ReadOnlySpan<Attr> attrs) => Open("progress", attrs);

    /// <summary><c>&lt;meter&gt;</c> with text: a measurement within a range, such as disk space.</summary>
    public Written meter(string? text) => Element("meter", default, text);
    /// <summary><c>&lt;meter&gt;</c> with an attribute and text: a measurement within a range, such as disk space.</summary>
    public Written meter(Attr attr, string? text) => Element("meter", new(in attr), text);
    /// <summary><c>&lt;meter&gt;</c> with attributes and text: a measurement within a range, such as disk space.</summary>
    public Written meter(scoped ReadOnlySpan<Attr> attrs, string? text) => Element("meter", attrs, text);
    /// <summary><c>&lt;meter&gt;</c> with text, and values and elements in the holes: a measurement within a range, such as disk space.</summary>
    public Written meter([InterpolatedStringHandlerArgument("")] Content<Elements.Meter> text) => text.End();
    /// <summary><c>&lt;meter&gt;</c> with an attribute and text, and values and elements in the holes: a measurement within a range, such as disk space.</summary>
    public Written meter(Attr attr, [InterpolatedStringHandlerArgument("", "attr")] Content<Elements.Meter> text) => text.End();
    /// <summary><c>&lt;meter&gt;</c> with attributes and text, and values and elements in the holes: a measurement within a range, such as disk space.</summary>
    public Written meter(scoped ReadOnlySpan<Attr> attrs, [InterpolatedStringHandlerArgument("", "attrs")] Content<Elements.Meter> text) => text.End();
    /// <summary>Opens <c>&lt;meter&gt;</c>, for a <c>using</c> block: a measurement within a range, such as disk space.</summary>
    public Tag meter(params ReadOnlySpan<Attr> attrs) => Open("meter", attrs);

    // The names as types, so that a $"..." can write its start tag. See Content.

    /// <summary>The names of the elements as types, for <see cref="Content{TElement}"/>. You never need one.</summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static class Elements
    {
#pragma warning disable CS1591   // nothing to say about a name
        public readonly struct Title : IElement { public static string Name => "title"; }
        public readonly struct Noscript : IElement { public static string Name => "noscript"; }
        public readonly struct Template : IElement { public static string Name => "template"; }
        public readonly struct Slot : IElement { public static string Name => "slot"; }
        public readonly struct Body : IElement { public static string Name => "body"; }
        public readonly struct Header : IElement { public static string Name => "header"; }
        public readonly struct Nav : IElement { public static string Name => "nav"; }
        public readonly struct Main : IElement { public static string Name => "main"; }
        public readonly struct Section : IElement { public static string Name => "section"; }
        public readonly struct Article : IElement { public static string Name => "article"; }
        public readonly struct Aside : IElement { public static string Name => "aside"; }
        public readonly struct Footer : IElement { public static string Name => "footer"; }
        public readonly struct Address : IElement { public static string Name => "address"; }
        public readonly struct Hgroup : IElement { public static string Name => "hgroup"; }
        public readonly struct Search : IElement { public static string Name => "search"; }
        public readonly struct H1 : IElement { public static string Name => "h1"; }
        public readonly struct H2 : IElement { public static string Name => "h2"; }
        public readonly struct H3 : IElement { public static string Name => "h3"; }
        public readonly struct H4 : IElement { public static string Name => "h4"; }
        public readonly struct H5 : IElement { public static string Name => "h5"; }
        public readonly struct H6 : IElement { public static string Name => "h6"; }
        public readonly struct Div : IElement { public static string Name => "div"; }
        public readonly struct P : IElement { public static string Name => "p"; }
        public readonly struct Pre : IElement { public static string Name => "pre"; public static bool IsVerbatim => true; }
        public readonly struct Blockquote : IElement { public static string Name => "blockquote"; }
        public readonly struct Figure : IElement { public static string Name => "figure"; }
        public readonly struct Figcaption : IElement { public static string Name => "figcaption"; }
        public readonly struct Ul : IElement { public static string Name => "ul"; }
        public readonly struct Ol : IElement { public static string Name => "ol"; }
        public readonly struct Li : IElement { public static string Name => "li"; }
        public readonly struct Menu : IElement { public static string Name => "menu"; }
        public readonly struct Dl : IElement { public static string Name => "dl"; }
        public readonly struct Dt : IElement { public static string Name => "dt"; }
        public readonly struct Dd : IElement { public static string Name => "dd"; }
        public readonly struct Details : IElement { public static string Name => "details"; }
        public readonly struct Summary : IElement { public static string Name => "summary"; }
        public readonly struct Dialog : IElement { public static string Name => "dialog"; }
        public readonly struct A : IElement { public static string Name => "a"; }
        public readonly struct Span : IElement { public static string Name => "span"; }
        public readonly struct Strong : IElement { public static string Name => "strong"; }
        public readonly struct Em : IElement { public static string Name => "em"; }
        public readonly struct B : IElement { public static string Name => "b"; }
        public readonly struct I : IElement { public static string Name => "i"; }
        public readonly struct U : IElement { public static string Name => "u"; }
        public readonly struct S : IElement { public static string Name => "s"; }
        public readonly struct Small : IElement { public static string Name => "small"; }
        public readonly struct Mark : IElement { public static string Name => "mark"; }
        public readonly struct Abbr : IElement { public static string Name => "abbr"; }
        public readonly struct Cite : IElement { public static string Name => "cite"; }
        public readonly struct Q : IElement { public static string Name => "q"; }
        public readonly struct Dfn : IElement { public static string Name => "dfn"; }
        public readonly struct Code : IElement { public static string Name => "code"; }
        public readonly struct Kbd : IElement { public static string Name => "kbd"; }
        public readonly struct Samp : IElement { public static string Name => "samp"; }
        public readonly struct Var : IElement { public static string Name => "var"; }
        public readonly struct Sub : IElement { public static string Name => "sub"; }
        public readonly struct Sup : IElement { public static string Name => "sup"; }
        public readonly struct Time : IElement { public static string Name => "time"; }
        public readonly struct Data : IElement { public static string Name => "data"; }
        public readonly struct Del : IElement { public static string Name => "del"; }
        public readonly struct Ins : IElement { public static string Name => "ins"; }
        public readonly struct Bdi : IElement { public static string Name => "bdi"; }
        public readonly struct Bdo : IElement { public static string Name => "bdo"; }
        public readonly struct Ruby : IElement { public static string Name => "ruby"; }
        public readonly struct Rt : IElement { public static string Name => "rt"; }
        public readonly struct Rp : IElement { public static string Name => "rp"; }
        public readonly struct Picture : IElement { public static string Name => "picture"; }
        public readonly struct Audio : IElement { public static string Name => "audio"; }
        public readonly struct Video : IElement { public static string Name => "video"; }
        public readonly struct Canvas : IElement { public static string Name => "canvas"; }
        public readonly struct Svg : IElement { public static string Name => "svg"; }
        public readonly struct Math : IElement { public static string Name => "math"; }
        public readonly struct Map : IElement { public static string Name => "map"; }
        public readonly struct Object : IElement { public static string Name => "object"; }
        public readonly struct Table : IElement { public static string Name => "table"; }
        public readonly struct Caption : IElement { public static string Name => "caption"; }
        public readonly struct Colgroup : IElement { public static string Name => "colgroup"; }
        public readonly struct Thead : IElement { public static string Name => "thead"; }
        public readonly struct Tbody : IElement { public static string Name => "tbody"; }
        public readonly struct Tfoot : IElement { public static string Name => "tfoot"; }
        public readonly struct Tr : IElement { public static string Name => "tr"; }
        public readonly struct Th : IElement { public static string Name => "th"; }
        public readonly struct Td : IElement { public static string Name => "td"; }
        public readonly struct Form : IElement { public static string Name => "form"; }
        public readonly struct Label : IElement { public static string Name => "label"; }
        public readonly struct Button : IElement { public static string Name => "button"; }
        public readonly struct Textarea : IElement { public static string Name => "textarea"; public static bool IsVerbatim => true; }
        public readonly struct Select : IElement { public static string Name => "select"; }
        public readonly struct Option : IElement { public static string Name => "option"; }
        public readonly struct Optgroup : IElement { public static string Name => "optgroup"; }
        public readonly struct Datalist : IElement { public static string Name => "datalist"; }
        public readonly struct Fieldset : IElement { public static string Name => "fieldset"; }
        public readonly struct Legend : IElement { public static string Name => "legend"; }
        public readonly struct Output : IElement { public static string Name => "output"; }
        public readonly struct Progress : IElement { public static string Name => "progress"; }
        public readonly struct Meter : IElement { public static string Name => "meter"; }
#pragma warning restore CS1591
    }
}
