using System.Globalization;
using System.Runtime.CompilerServices;

namespace Codezerg.DirectHtml;

/// <summary>
/// Every attribute, for <c>using static Codezerg.DirectHtml.Attrs;</c>.
/// An attribute is its HTML name with <c>_</c> in front, and <c>_</c> for each dash: <c>_class</c>, <c>_http_equiv</c>, <c>_hx_post</c>.
/// A null value, or false for a flag, leaves the attribute out. Values are encoded.
/// </summary>
public static partial class Attrs
{
    // Any attribute

    /// <summary>CSS classes. Several <c>_class</c> on one element add up.</summary>
    public static Attr _class(string? value) => Text("class", value);
    /// <summary>A CSS class, only when <paramref name="on"/> is true: <c>_class("active", isCurrent)</c>.</summary>
    public static Attr _class(string? value, bool on) => on ? Text("class", value) : default;

    /// <summary>Any attribute by name: <c>_attr("x-data", "{ open: false }")</c>. A null value leaves it out.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _attr(string name, string? value) => Text(Attr.CheckName(name), value);
    /// <summary>Any attribute by name, with a number.</summary>
    public static Attr _attr(string name, long? value) => Text(Attr.CheckName(name), Number(value));
    /// <summary>Any attribute by name, with a number.</summary>
    public static Attr _attr(string name, decimal? value) => Text(Attr.CheckName(name), Number(value));
    /// <summary>Any attribute by name, with a number.</summary>
    public static Attr _attr(string name, double? value) => Text(Attr.CheckName(name), Number(value));
    /// <summary>Any attribute by name, with a number.</summary>
    public static Attr _attr(string name, float? value) => Text(Attr.CheckName(name), Number(value));
    /// <summary>Any attribute by name, with a character.</summary>
    public static Attr _attr(string name, char? value) => Text(Attr.CheckName(name), value?.ToString());
    /// <summary>A bare attribute by name, <c>_attr("pill")</c>, or only when <paramref name="on"/> is true.</summary>
    public static Attr _attr(string name, bool on = true) => Flag(Attr.CheckName(name), on);

    /// <summary>A data attribute: <c>_data("user-id", "42")</c> gives <c>data-user-id="42"</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _data(string name, string? value) => Prefixed("data-", name, value);
    /// <summary>A data attribute with a number: <c>_data("user-id", user.Id)</c>.</summary>
    public static Attr _data(string name, long? value) => Prefixed("data-", name, Number(value));
    /// <summary>A data attribute with a number: <c>_data("user-id", user.Id)</c>.</summary>
    public static Attr _data(string name, decimal? value) => Prefixed("data-", name, Number(value));
    /// <summary>A data attribute with a number: <c>_data("user-id", user.Id)</c>.</summary>
    public static Attr _data(string name, double? value) => Prefixed("data-", name, Number(value));
    /// <summary>A data attribute with a number: <c>_data("user-id", user.Id)</c>.</summary>
    public static Attr _data(string name, float? value) => Prefixed("data-", name, Number(value));
    /// <summary>A data attribute with a character.</summary>
    public static Attr _data(string name, char? value) => Prefixed("data-", name, value?.ToString());

    /// <summary>An ARIA attribute: <c>_aria("label", "Close")</c> gives <c>aria-label="Close"</c>.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _aria(string name, string? value) => Prefixed("aria-", name, value);
    /// <summary>An ARIA attribute that is true or false: <c>_aria("expanded", isOpen)</c> gives <c>aria-expanded="false"</c> when it isn't.</summary>
    public static Attr _aria(string name, bool? value) => Prefixed("aria-", name, value == null ? null : TrueFalse(value.Value));
    /// <summary>An ARIA attribute with a number: <c>_aria("valuenow", 40)</c>.</summary>
    public static Attr _aria(string name, long? value) => Prefixed("aria-", name, Number(value));
    /// <summary>An ARIA attribute with a number: <c>_aria("valuenow", 40)</c>.</summary>
    public static Attr _aria(string name, decimal? value) => Prefixed("aria-", name, Number(value));
    /// <summary>An ARIA attribute with a number: <c>_aria("valuenow", 40)</c>.</summary>
    public static Attr _aria(string name, double? value) => Prefixed("aria-", name, Number(value));
    /// <summary>An ARIA attribute with a number: <c>_aria("valuenow", 40)</c>.</summary>
    public static Attr _aria(string name, float? value) => Prefixed("aria-", name, Number(value));
    /// <summary>An ARIA attribute with a character.</summary>
    public static Attr _aria(string name, char? value) => Prefixed("aria-", name, value?.ToString());

    // On every element

    /// <summary><c>id</c>: a name for the element, unique on the page.</summary>
    public static Attr _id(string? value) => Text("id", value);

    /// <summary><c>style</c>: CSS for this element.</summary>
    public static Attr _style(string? value) => Text("style", value);

    /// <summary><c>title</c>: a tooltip. On abbr, what it stands for.</summary>
    public static Attr _title(string? value) => Text("title", value);

    /// <summary><c>lang</c>: the language of the text, such as "en".</summary>
    public static Attr _lang(string? value) => Text("lang", value);

    /// <summary><c>dir</c>: the direction of the text: ltr, rtl or auto.</summary>
    public static Attr _dir(string? value) => Text("dir", value);

    /// <summary><c>role</c>: what the element is, for screen readers.</summary>
    public static Attr _role(string? value) => Text("role", value);

    /// <summary><c>hidden</c>: hides the element. "until-found" still lets the browser's search find it.</summary>
    public static Attr _hidden(bool on = true) => Flag("hidden", on);
    /// <summary><c>hidden</c>: hides the element. "until-found" still lets the browser's search find it.</summary>
    public static Attr _hidden(string? value) => Text("hidden", value);

    /// <summary><c>inert</c>: the element can't be clicked, focused or read out.</summary>
    public static Attr _inert(bool on = true) => Flag("inert", on);

    /// <summary><c>tabindex</c>: 0 puts the element in the Tab order; -1 leaves it out.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _tabindex(string? value) => Text("tabindex", value);
    /// <summary><c>tabindex</c>: 0 puts the element in the Tab order; -1 leaves it out.</summary>
    public static Attr _tabindex(long? value) => Text("tabindex", Number(value));

    /// <summary><c>autofocus</c>: the element has the focus when the page or dialog opens.</summary>
    public static Attr _autofocus(bool on = true) => Flag("autofocus", on);

    /// <summary><c>accesskey</c>: a keyboard shortcut.</summary>
    public static Attr _accesskey(string? value) => Text("accesskey", value);

    /// <summary><c>contenteditable</c>: the user can edit the element. "plaintext-only" without formatting.</summary>
    public static Attr _contenteditable(bool value = true) => Text("contenteditable", TrueFalse(value));
    /// <summary><c>contenteditable</c>: the user can edit the element. "plaintext-only" without formatting.</summary>
    public static Attr _contenteditable(string? value) => Text("contenteditable", value);

    /// <summary><c>draggable</c>: the user can drag the element.</summary>
    public static Attr _draggable(bool value = true) => Text("draggable", TrueFalse(value));

    /// <summary><c>spellcheck</c>: the browser checks the spelling.</summary>
    public static Attr _spellcheck(bool value = true) => Text("spellcheck", TrueFalse(value));

    /// <summary><c>translate</c>: "no" keeps the text out of translations.</summary>
    public static Attr _translate(string? value) => Text("translate", value);

    /// <summary><c>autocapitalize</c>: which letters a phone's keyboard capitalizes: none, sentences, words, characters.</summary>
    public static Attr _autocapitalize(string? value) => Text("autocapitalize", value);

    /// <summary><c>autocorrect</c>: "off" stops a phone from correcting the text.</summary>
    public static Attr _autocorrect(string? value) => Text("autocorrect", value);

    /// <summary><c>writingsuggestions</c>: the browser suggests text while the user writes.</summary>
    public static Attr _writingsuggestions(bool value = true) => Text("writingsuggestions", TrueFalse(value));

    /// <summary><c>inputmode</c>: which keyboard a phone shows: numeric, decimal, email, tel, url, search, none.</summary>
    public static Attr _inputmode(string? value) => Text("inputmode", value);

    /// <summary><c>enterkeyhint</c>: what the Enter key says: enter, done, go, next, previous, search, send.</summary>
    public static Attr _enterkeyhint(string? value) => Text("enterkeyhint", value);

    /// <summary><c>popover</c>: the element is a popover, opened by a button's _popovertarget. "manual" keeps it open.</summary>
    public static Attr _popover(bool on = true) => Flag("popover", on);
    /// <summary><c>popover</c>: the element is a popover, opened by a button's _popovertarget. "manual" keeps it open.</summary>
    public static Attr _popover(string? value) => Text("popover", value);

    /// <summary><c>slot</c>: which slot of a web component this goes in.</summary>
    public static Attr _slot(string? value) => Text("slot", value);

    /// <summary><c>part</c>: a name that CSS outside a web component can style.</summary>
    public static Attr _part(string? value) => Text("part", value);

    /// <summary><c>exportparts</c>: passes the parts of an inner web component on to the page's CSS.</summary>
    public static Attr _exportparts(string? value) => Text("exportparts", value);

    /// <summary><c>is</c>: the element is a customized built-in element.</summary>
    public static Attr _is(string? value) => Text("is", value);

    /// <summary><c>nonce</c>: lets this script or style run under a Content-Security-Policy.</summary>
    public static Attr _nonce(string? value) => Text("nonce", value);

    /// <summary><c>headingoffset</c>: how many levels the headings inside move down.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _headingoffset(string? value) => Text("headingoffset", value);
    /// <summary><c>headingoffset</c>: how many levels the headings inside move down.</summary>
    public static Attr _headingoffset(long? value) => Text("headingoffset", Number(value));

    /// <summary><c>headingreset</c>: headings inside start again at their own level.</summary>
    public static Attr _headingreset(bool on = true) => Flag("headingreset", on);

    /// <summary><c>customelementregistry</c>: the element gets its custom elements from a registry of its own, set later.</summary>
    public static Attr _customelementregistry(bool on = true) => Flag("customelementregistry", on);

    /// <summary><c>itemscope</c>: starts an item of structured data.</summary>
    public static Attr _itemscope(bool on = true) => Flag("itemscope", on);

    /// <summary><c>itemtype</c>: what the item is, such as "https://schema.org/Product".</summary>
    public static Attr _itemtype(string? value) => Text("itemtype", value);

    /// <summary><c>itemprop</c>: which property of the item this is.</summary>
    public static Attr _itemprop(string? value) => Text("itemprop", value);

    /// <summary><c>itemid</c>: the item's own URL.</summary>
    public static Attr _itemid(string? value) => Text("itemid", value);

    /// <summary><c>itemref</c>: ids of elements elsewhere that belong to the item.</summary>
    public static Attr _itemref(string? value) => Text("itemref", value);

    // Links and related files

    /// <summary><c>href</c>: where the link goes, or the file to load.</summary>
    public static Attr _href(string? value) => Text("href", value);

    /// <summary><c>target</c>: where the link opens. "_blank" is a new tab.</summary>
    public static Attr _target(string? value) => Text("target", value);

    /// <summary><c>rel</c>: what the linked page or file is: stylesheet, icon, nofollow.</summary>
    public static Attr _rel(string? value) => Text("rel", value);

    /// <summary><c>download</c>: saves the file instead of opening it. A text is the file's name.</summary>
    public static Attr _download(bool on = true) => Flag("download", on);
    /// <summary><c>download</c>: saves the file instead of opening it. A text is the file's name.</summary>
    public static Attr _download(string? value) => Text("download", value);

    /// <summary><c>hreflang</c>: the language of the linked page.</summary>
    public static Attr _hreflang(string? value) => Text("hreflang", value);

    /// <summary><c>ping</c>: URLs told about the click.</summary>
    public static Attr _ping(string? value) => Text("ping", value);

    /// <summary><c>referrerpolicy</c>: how much of this page's URL the other site gets.</summary>
    public static Attr _referrerpolicy(string? value) => Text("referrerpolicy", value);

    /// <summary><c>media</c>: the screens this is for, such as "(max-width: 600px)".</summary>
    public static Attr _media(string? value) => Text("media", value);

    /// <summary><c>as</c>: for rel="preload": what the file is.</summary>
    public static Attr _as(string? value) => Text("as", value);

    /// <summary><c>integrity</c>: a hash the file has to match.</summary>
    public static Attr _integrity(string? value) => Text("integrity", value);

    /// <summary><c>crossorigin</c>: loads the file without the user's cookies. "use-credentials" sends them.</summary>
    public static Attr _crossorigin(bool on = true) => Flag("crossorigin", on);
    /// <summary><c>crossorigin</c>: loads the file without the user's cookies. "use-credentials" sends them.</summary>
    public static Attr _crossorigin(string? value) => Text("crossorigin", value);

    /// <summary><c>fetchpriority</c>: high, low or auto.</summary>
    public static Attr _fetchpriority(string? value) => Text("fetchpriority", value);

    /// <summary><c>blocking</c>: "render" holds the page back until the file is loaded.</summary>
    public static Attr _blocking(string? value) => Text("blocking", value);

    /// <summary><c>color</c>: the color of a mask icon.</summary>
    public static Attr _color(string? value) => Text("color", value);

    /// <summary><c>imagesrcset</c>: for a preloaded picture: its sizes.</summary>
    public static Attr _imagesrcset(string? value) => Text("imagesrcset", value);

    /// <summary><c>imagesizes</c>: for a preloaded picture: how wide it's shown.</summary>
    public static Attr _imagesizes(string? value) => Text("imagesizes", value);

    // Meta and scripts

    /// <summary><c>charset</c>: the page's encoding: "utf-8".</summary>
    public static Attr _charset(string? value) => Text("charset", value);

    /// <summary><c>content</c>: the value of a meta.</summary>
    public static Attr _content(string? value) => Text("content", value);

    /// <summary><c>http-equiv</c>: a meta that works as a response header.</summary>
    public static Attr _http_equiv(string? value) => Text("http-equiv", value);

    /// <summary><c>property</c>: the name of an Open Graph meta, such as "og:title".</summary>
    public static Attr _property(string? value) => Text("property", value);

    /// <summary><c>async</c>: runs the script as soon as it's loaded.</summary>
    public static Attr _async(bool on = true) => Flag("async", on);

    /// <summary><c>defer</c>: runs the script once the page is read.</summary>
    public static Attr _defer(bool on = true) => Flag("defer", on);

    /// <summary><c>nomodule</c>: only for browsers without JavaScript modules.</summary>
    public static Attr _nomodule(bool on = true) => Flag("nomodule", on);

    // Pictures, sound and embedded pages

    /// <summary><c>src</c>: the URL of the picture, script or other file.</summary>
    public static Attr _src(string? value) => Text("src", value);

    /// <summary><c>srcset</c>: the same picture in several sizes.</summary>
    public static Attr _srcset(string? value) => Text("srcset", value);

    /// <summary><c>sizes</c>: how wide the picture is shown. On an icon link, its sizes.</summary>
    public static Attr _sizes(string? value) => Text("sizes", value);

    /// <summary><c>alt</c>: what the picture shows, for people who can't see it. "" for decoration.</summary>
    public static Attr _alt(string? value) => Text("alt", value);

    /// <summary><c>width</c>: in pixels.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _width(string? value) => Text("width", value);
    /// <summary><c>width</c>: in pixels.</summary>
    public static Attr _width(long? value) => Text("width", Number(value));

    /// <summary><c>height</c>: in pixels.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _height(string? value) => Text("height", value);
    /// <summary><c>height</c>: in pixels.</summary>
    public static Attr _height(long? value) => Text("height", Number(value));

    /// <summary><c>loading</c>: "lazy" loads it when it's about to be seen.</summary>
    public static Attr _loading(string? value) => Text("loading", value);

    /// <summary><c>decoding</c>: async, sync or auto.</summary>
    public static Attr _decoding(string? value) => Text("decoding", value);

    /// <summary><c>usemap</c>: the map with this picture's clickable areas, as "#name".</summary>
    public static Attr _usemap(string? value) => Text("usemap", value);

    /// <summary><c>ismap</c>: sends the place that was clicked to the server.</summary>
    public static Attr _ismap(bool on = true) => Flag("ismap", on);

    /// <summary><c>shape</c>: the shape of an area: rect, circle, poly or default.</summary>
    public static Attr _shape(string? value) => Text("shape", value);

    /// <summary><c>coords</c>: the corners of an area.</summary>
    public static Attr _coords(string? value) => Text("coords", value);

    /// <summary><c>controls</c>: shows the play button and the rest.</summary>
    public static Attr _controls(bool on = true) => Flag("controls", on);

    /// <summary><c>autoplay</c>: starts by itself. Browsers want it muted.</summary>
    public static Attr _autoplay(bool on = true) => Flag("autoplay", on);

    /// <summary><c>loop</c>: starts again at the end.</summary>
    public static Attr _loop(bool on = true) => Flag("loop", on);

    /// <summary><c>muted</c>: starts without sound.</summary>
    public static Attr _muted(bool on = true) => Flag("muted", on);

    /// <summary><c>playsinline</c>: plays in the page instead of full screen on a phone.</summary>
    public static Attr _playsinline(bool on = true) => Flag("playsinline", on);

    /// <summary><c>poster</c>: the picture shown before a video plays.</summary>
    public static Attr _poster(string? value) => Text("poster", value);

    /// <summary><c>preload</c>: none, metadata or auto.</summary>
    public static Attr _preload(string? value) => Text("preload", value);

    /// <summary><c>kind</c>: what a track is: subtitles, captions, descriptions, chapters, metadata.</summary>
    public static Attr _kind(string? value) => Text("kind", value);

    /// <summary><c>srclang</c>: the language of a track.</summary>
    public static Attr _srclang(string? value) => Text("srclang", value);

    /// <summary><c>default</c>: the track that's on unless the user chooses another.</summary>
    public static Attr _default(bool on = true) => Flag("default", on);

    /// <summary><c>controlslist</c>: leaves out player buttons, such as "nodownload".</summary>
    public static Attr _controlslist(string? value) => Text("controlslist", value);

    /// <summary><c>disablepictureinpicture</c>: no picture-in-picture button.</summary>
    public static Attr _disablepictureinpicture(bool on = true) => Flag("disablepictureinpicture", on);

    /// <summary><c>disableremoteplayback</c>: no button for playing on a TV.</summary>
    public static Attr _disableremoteplayback(bool on = true) => Flag("disableremoteplayback", on);

    /// <summary><c>srcdoc</c>: the HTML of an iframe, instead of a URL.</summary>
    public static Attr _srcdoc(string? value) => Text("srcdoc", value);

    /// <summary><c>sandbox</c>: what an iframe may do. "" allows nothing.</summary>
    public static Attr _sandbox(string? value) => Text("sandbox", value);

    /// <summary><c>allow</c>: which features an iframe may use, such as "fullscreen".</summary>
    public static Attr _allow(string? value) => Text("allow", value);

    /// <summary><c>allowfullscreen</c>: an iframe may go full screen.</summary>
    public static Attr _allowfullscreen(bool on = true) => Flag("allowfullscreen", on);

    // Forms

    /// <summary><c>action</c>: where the form is sent.</summary>
    public static Attr _action(string? value) => Text("action", value);

    /// <summary><c>method</c>: get, post or dialog.</summary>
    public static Attr _method(string? value) => Text("method", value);

    /// <summary><c>enctype</c>: how the form is encoded. "multipart/form-data" for files.</summary>
    public static Attr _enctype(string? value) => Text("enctype", value);

    /// <summary><c>accept-charset</c>: the form's encoding: "utf-8".</summary>
    public static Attr _accept_charset(string? value) => Text("accept-charset", value);

    /// <summary><c>novalidate</c>: sends the form without checking the fields.</summary>
    public static Attr _novalidate(bool on = true) => Flag("novalidate", on);

    /// <summary><c>name</c>: the name the field is sent under.</summary>
    public static Attr _name(string? value) => Text("name", value);

    /// <summary><c>value</c>: the field's value.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _value(string? value) => Text("value", value);
    /// <summary><c>value</c>: the field's value.</summary>
    public static Attr _value(long? value) => Text("value", Number(value));
    /// <summary><c>value</c>: the field's value.</summary>
    public static Attr _value(decimal? value) => Text("value", Number(value));
    /// <summary><c>value</c>: the field's value.</summary>
    public static Attr _value(double? value) => Text("value", Number(value));
    /// <summary><c>value</c>: the field's value.</summary>
    public static Attr _value(float? value) => Text("value", Number(value));
    /// <summary><c>value</c>: the field's value.</summary>
    public static Attr _value(char? value) => Text("value", value?.ToString());

    /// <summary><c>type</c>: the kind of input, button, script or list.</summary>
    public static Attr _type(string? value) => Text("type", value);

    /// <summary><c>for</c>: the id of the field a label belongs to.</summary>
    public static Attr _for(string? value) => Text("for", value);

    /// <summary><c>form</c>: the id of the form a field belongs to, when it's outside the form.</summary>
    public static Attr _form(string? value) => Text("form", value);

    /// <summary><c>placeholder</c>: a hint shown in an empty field.</summary>
    public static Attr _placeholder(string? value) => Text("placeholder", value);

    /// <summary><c>required</c>: the field must be filled in.</summary>
    public static Attr _required(bool on = true) => Flag("required", on);

    /// <summary><c>disabled</c>: the field can't be used, and isn't sent.</summary>
    public static Attr _disabled(bool on = true) => Flag("disabled", on);

    /// <summary><c>readonly</c>: the field can't be changed, but is sent.</summary>
    public static Attr _readonly(bool on = true) => Flag("readonly", on);

    /// <summary><c>checked</c>: the box is checked.</summary>
    public static Attr _checked(bool on = true) => Flag("checked", on);

    /// <summary><c>selected</c>: the option is chosen.</summary>
    public static Attr _selected(bool on = true) => Flag("selected", on);

    /// <summary><c>multiple</c>: more than one value.</summary>
    public static Attr _multiple(bool on = true) => Flag("multiple", on);

    /// <summary><c>min</c>: the lowest value allowed.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _min(string? value) => Text("min", value);
    /// <summary><c>min</c>: the lowest value allowed.</summary>
    public static Attr _min(long? value) => Text("min", Number(value));
    /// <summary><c>min</c>: the lowest value allowed.</summary>
    public static Attr _min(decimal? value) => Text("min", Number(value));
    /// <summary><c>min</c>: the lowest value allowed.</summary>
    public static Attr _min(double? value) => Text("min", Number(value));
    /// <summary><c>min</c>: the lowest value allowed.</summary>
    public static Attr _min(float? value) => Text("min", Number(value));

    /// <summary><c>max</c>: the highest value allowed. On progress, the value that means done.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _max(string? value) => Text("max", value);
    /// <summary><c>max</c>: the highest value allowed. On progress, the value that means done.</summary>
    public static Attr _max(long? value) => Text("max", Number(value));
    /// <summary><c>max</c>: the highest value allowed. On progress, the value that means done.</summary>
    public static Attr _max(decimal? value) => Text("max", Number(value));
    /// <summary><c>max</c>: the highest value allowed. On progress, the value that means done.</summary>
    public static Attr _max(double? value) => Text("max", Number(value));
    /// <summary><c>max</c>: the highest value allowed. On progress, the value that means done.</summary>
    public static Attr _max(float? value) => Text("max", Number(value));

    /// <summary><c>step</c>: the step between values. "any" for no steps.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _step(string? value) => Text("step", value);
    /// <summary><c>step</c>: the step between values. "any" for no steps.</summary>
    public static Attr _step(long? value) => Text("step", Number(value));
    /// <summary><c>step</c>: the step between values. "any" for no steps.</summary>
    public static Attr _step(decimal? value) => Text("step", Number(value));
    /// <summary><c>step</c>: the step between values. "any" for no steps.</summary>
    public static Attr _step(double? value) => Text("step", Number(value));
    /// <summary><c>step</c>: the step between values. "any" for no steps.</summary>
    public static Attr _step(float? value) => Text("step", Number(value));

    /// <summary><c>minlength</c>: the shortest text allowed.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _minlength(string? value) => Text("minlength", value);
    /// <summary><c>minlength</c>: the shortest text allowed.</summary>
    public static Attr _minlength(long? value) => Text("minlength", Number(value));

    /// <summary><c>maxlength</c>: the longest text allowed.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _maxlength(string? value) => Text("maxlength", value);
    /// <summary><c>maxlength</c>: the longest text allowed.</summary>
    public static Attr _maxlength(long? value) => Text("maxlength", Number(value));

    /// <summary><c>pattern</c>: a regular expression the value has to match.</summary>
    public static Attr _pattern(string? value) => Text("pattern", value);

    /// <summary><c>size</c>: how many characters an input shows, or rows a select shows.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _size(string? value) => Text("size", value);
    /// <summary><c>size</c>: how many characters an input shows, or rows a select shows.</summary>
    public static Attr _size(long? value) => Text("size", Number(value));

    /// <summary><c>rows</c>: how many lines a textarea shows.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _rows(string? value) => Text("rows", value);
    /// <summary><c>rows</c>: how many lines a textarea shows.</summary>
    public static Attr _rows(long? value) => Text("rows", Number(value));

    /// <summary><c>cols</c>: how many characters fit on a line of a textarea.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _cols(string? value) => Text("cols", value);
    /// <summary><c>cols</c>: how many characters fit on a line of a textarea.</summary>
    public static Attr _cols(long? value) => Text("cols", Number(value));

    /// <summary><c>wrap</c>: "hard" sends a textarea's line breaks where the lines wrapped.</summary>
    public static Attr _wrap(string? value) => Text("wrap", value);

    /// <summary><c>autocomplete</c>: what the browser may fill in: "email", "current-password", "off".</summary>
    public static Attr _autocomplete(string? value) => Text("autocomplete", value);

    /// <summary><c>list</c>: the id of the datalist with suggestions.</summary>
    public static Attr _list(string? value) => Text("list", value);

    /// <summary><c>dirname</c>: sends the direction of the text under this name.</summary>
    public static Attr _dirname(string? value) => Text("dirname", value);

    /// <summary><c>accept</c>: the files the user can pick, such as ".pdf,image/*".</summary>
    public static Attr _accept(string? value) => Text("accept", value);

    /// <summary><c>capture</c>: opens the camera or microphone: "user" or "environment".</summary>
    public static Attr _capture(bool on = true) => Flag("capture", on);
    /// <summary><c>capture</c>: opens the camera or microphone: "user" or "environment".</summary>
    public static Attr _capture(string? value) => Text("capture", value);

    /// <summary><c>webkitdirectory</c>: the user picks a folder instead of files.</summary>
    public static Attr _webkitdirectory(bool on = true) => Flag("webkitdirectory", on);

    /// <summary><c>alpha</c>: a color input that also takes transparency.</summary>
    public static Attr _alpha(bool on = true) => Flag("alpha", on);

    /// <summary><c>colorspace</c>: the color space of a color input.</summary>
    public static Attr _colorspace(string? value) => Text("colorspace", value);

    /// <summary><c>switch</c>: a checkbox shown as a switch.</summary>
    public static Attr _switch(bool on = true) => Flag("switch", on);

    /// <summary><c>formaction</c>: a button that sends the form to another URL.</summary>
    public static Attr _formaction(string? value) => Text("formaction", value);

    /// <summary><c>formmethod</c>: a button that sends the form with another method.</summary>
    public static Attr _formmethod(string? value) => Text("formmethod", value);

    /// <summary><c>formenctype</c>: a button that sends the form in another encoding.</summary>
    public static Attr _formenctype(string? value) => Text("formenctype", value);

    /// <summary><c>formtarget</c>: a button that shows the answer elsewhere.</summary>
    public static Attr _formtarget(string? value) => Text("formtarget", value);

    /// <summary><c>formnovalidate</c>: a button that sends the form without checking it.</summary>
    public static Attr _formnovalidate(bool on = true) => Flag("formnovalidate", on);

    /// <summary><c>popovertarget</c>: the id of the popover this button opens.</summary>
    public static Attr _popovertarget(string? value) => Text("popovertarget", value);

    /// <summary><c>popovertargetaction</c>: toggle, show or hide.</summary>
    public static Attr _popovertargetaction(string? value) => Text("popovertargetaction", value);

    /// <summary><c>command</c>: what this button does to its _commandfor: "show-modal", "close", "toggle-popover".</summary>
    public static Attr _command(string? value) => Text("command", value);

    /// <summary><c>commandfor</c>: the id of the element a _command is for.</summary>
    public static Attr _commandfor(string? value) => Text("commandfor", value);

    /// <summary><c>label</c>: the name of an optgroup, option or track.</summary>
    public static Attr _label(string? value) => Text("label", value);

    /// <summary><c>low</c>: a meter's value below this is low.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _low(string? value) => Text("low", value);
    /// <summary><c>low</c>: a meter's value below this is low.</summary>
    public static Attr _low(long? value) => Text("low", Number(value));
    /// <summary><c>low</c>: a meter's value below this is low.</summary>
    public static Attr _low(decimal? value) => Text("low", Number(value));
    /// <summary><c>low</c>: a meter's value below this is low.</summary>
    public static Attr _low(double? value) => Text("low", Number(value));
    /// <summary><c>low</c>: a meter's value below this is low.</summary>
    public static Attr _low(float? value) => Text("low", Number(value));

    /// <summary><c>high</c>: a meter's value above this is high.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _high(string? value) => Text("high", value);
    /// <summary><c>high</c>: a meter's value above this is high.</summary>
    public static Attr _high(long? value) => Text("high", Number(value));
    /// <summary><c>high</c>: a meter's value above this is high.</summary>
    public static Attr _high(decimal? value) => Text("high", Number(value));
    /// <summary><c>high</c>: a meter's value above this is high.</summary>
    public static Attr _high(double? value) => Text("high", Number(value));
    /// <summary><c>high</c>: a meter's value above this is high.</summary>
    public static Attr _high(float? value) => Text("high", Number(value));

    /// <summary><c>optimum</c>: the best value of a meter.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _optimum(string? value) => Text("optimum", value);
    /// <summary><c>optimum</c>: the best value of a meter.</summary>
    public static Attr _optimum(long? value) => Text("optimum", Number(value));
    /// <summary><c>optimum</c>: the best value of a meter.</summary>
    public static Attr _optimum(decimal? value) => Text("optimum", Number(value));
    /// <summary><c>optimum</c>: the best value of a meter.</summary>
    public static Attr _optimum(double? value) => Text("optimum", Number(value));
    /// <summary><c>optimum</c>: the best value of a meter.</summary>
    public static Attr _optimum(float? value) => Text("optimum", Number(value));

    // Tables and lists

    /// <summary><c>colspan</c>: how many columns the cell covers.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _colspan(string? value) => Text("colspan", value);
    /// <summary><c>colspan</c>: how many columns the cell covers.</summary>
    public static Attr _colspan(long? value) => Text("colspan", Number(value));

    /// <summary><c>rowspan</c>: how many rows the cell covers.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _rowspan(string? value) => Text("rowspan", value);
    /// <summary><c>rowspan</c>: how many rows the cell covers.</summary>
    public static Attr _rowspan(long? value) => Text("rowspan", Number(value));

    /// <summary><c>headers</c>: the ids of the cell's heading cells.</summary>
    public static Attr _headers(string? value) => Text("headers", value);

    /// <summary><c>scope</c>: what a th is the heading of: col, row, colgroup, rowgroup.</summary>
    public static Attr _scope(string? value) => Text("scope", value);

    /// <summary><c>abbr</c>: a short form of a heading.</summary>
    public static Attr _abbr(string? value) => Text("abbr", value);

    /// <summary><c>span</c>: how many columns a col stands for.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _span(string? value) => Text("span", value);
    /// <summary><c>span</c>: how many columns a col stands for.</summary>
    public static Attr _span(long? value) => Text("span", Number(value));

    /// <summary><c>start</c>: the first number of an ol.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _start(string? value) => Text("start", value);
    /// <summary><c>start</c>: the first number of an ol.</summary>
    public static Attr _start(long? value) => Text("start", Number(value));

    /// <summary><c>reversed</c>: an ol that counts down.</summary>
    public static Attr _reversed(bool on = true) => Flag("reversed", on);

    // Dates, quotes, details and dialogs

    /// <summary><c>datetime</c>: the date in a form programs can read, such as "2026-12-31".</summary>
    public static Attr _datetime(string? value) => Text("datetime", value);

    /// <summary><c>cite</c>: the URL of the source of a quotation or change.</summary>
    public static Attr _cite(string? value) => Text("cite", value);

    /// <summary><c>open</c>: the details or dialog is open.</summary>
    public static Attr _open(bool on = true) => Flag("open", on);

    /// <summary><c>closedby</c>: how a dialog closes: any, closerequest or none.</summary>
    public static Attr _closedby(string? value) => Text("closedby", value);

    // Web components

    /// <summary><c>shadowrootmode</c>: the template becomes the component's shadow root: open or closed.</summary>
    public static Attr _shadowrootmode(string? value) => Text("shadowrootmode", value);

    /// <summary><c>shadowrootdelegatesfocus</c>: focus goes to the first field inside.</summary>
    public static Attr _shadowrootdelegatesfocus(bool on = true) => Flag("shadowrootdelegatesfocus", on);

    /// <summary><c>shadowrootclonable</c>: the shadow root is copied with the element.</summary>
    public static Attr _shadowrootclonable(bool on = true) => Flag("shadowrootclonable", on);

    /// <summary><c>shadowrootserializable</c>: the shadow root is included when JavaScript reads the HTML.</summary>
    public static Attr _shadowrootserializable(bool on = true) => Flag("shadowrootserializable", on);

    /// <summary><c>shadowrootslotassignment</c>: named or manual.</summary>
    public static Attr _shadowrootslotassignment(string? value) => Text("shadowrootslotassignment", value);

    /// <summary><c>shadowrootcustomelementregistry</c>: the shadow root gets its custom elements from a registry of its own, set later.</summary>
    public static Attr _shadowrootcustomelementregistry(bool on = true) => Flag("shadowrootcustomelementregistry", on);

    // Events: JavaScript that runs when they happen. With htmx, _hx_on covers these and htmx's own events.

    /// <summary>Runs JavaScript on <c>afterprint</c>.</summary>
    public static Attr _onafterprint(string? script) => Text("onafterprint", script);

    /// <summary>Runs JavaScript on <c>animationcancel</c>.</summary>
    public static Attr _onanimationcancel(string? script) => Text("onanimationcancel", script);

    /// <summary>Runs JavaScript on <c>animationend</c>.</summary>
    public static Attr _onanimationend(string? script) => Text("onanimationend", script);

    /// <summary>Runs JavaScript on <c>animationiteration</c>.</summary>
    public static Attr _onanimationiteration(string? script) => Text("onanimationiteration", script);

    /// <summary>Runs JavaScript on <c>animationstart</c>.</summary>
    public static Attr _onanimationstart(string? script) => Text("onanimationstart", script);

    /// <summary>Runs JavaScript on <c>auxclick</c>.</summary>
    public static Attr _onauxclick(string? script) => Text("onauxclick", script);

    /// <summary>Runs JavaScript on <c>beforeinput</c>.</summary>
    public static Attr _onbeforeinput(string? script) => Text("onbeforeinput", script);

    /// <summary>Runs JavaScript on <c>beforematch</c>.</summary>
    public static Attr _onbeforematch(string? script) => Text("onbeforematch", script);

    /// <summary>Runs JavaScript on <c>beforeprint</c>.</summary>
    public static Attr _onbeforeprint(string? script) => Text("onbeforeprint", script);

    /// <summary>Runs JavaScript on <c>beforetoggle</c>.</summary>
    public static Attr _onbeforetoggle(string? script) => Text("onbeforetoggle", script);

    /// <summary>Runs JavaScript on <c>beforeunload</c>.</summary>
    public static Attr _onbeforeunload(string? script) => Text("onbeforeunload", script);

    /// <summary>Runs JavaScript on <c>blur</c>.</summary>
    public static Attr _onblur(string? script) => Text("onblur", script);

    /// <summary>Runs JavaScript on <c>cancel</c>.</summary>
    public static Attr _oncancel(string? script) => Text("oncancel", script);

    /// <summary>Runs JavaScript on <c>canplay</c>.</summary>
    public static Attr _oncanplay(string? script) => Text("oncanplay", script);

    /// <summary>Runs JavaScript on <c>canplaythrough</c>.</summary>
    public static Attr _oncanplaythrough(string? script) => Text("oncanplaythrough", script);

    /// <summary>Runs JavaScript on <c>change</c>.</summary>
    public static Attr _onchange(string? script) => Text("onchange", script);

    /// <summary>Runs JavaScript on <c>click</c>.</summary>
    public static Attr _onclick(string? script) => Text("onclick", script);

    /// <summary>Runs JavaScript on <c>close</c>.</summary>
    public static Attr _onclose(string? script) => Text("onclose", script);

    /// <summary>Runs JavaScript on <c>command</c>.</summary>
    public static Attr _oncommand(string? script) => Text("oncommand", script);

    /// <summary>Runs JavaScript on <c>contextlost</c>.</summary>
    public static Attr _oncontextlost(string? script) => Text("oncontextlost", script);

    /// <summary>Runs JavaScript on <c>contextmenu</c>.</summary>
    public static Attr _oncontextmenu(string? script) => Text("oncontextmenu", script);

    /// <summary>Runs JavaScript on <c>contextrestored</c>.</summary>
    public static Attr _oncontextrestored(string? script) => Text("oncontextrestored", script);

    /// <summary>Runs JavaScript on <c>copy</c>.</summary>
    public static Attr _oncopy(string? script) => Text("oncopy", script);

    /// <summary>Runs JavaScript on <c>cuechange</c>.</summary>
    public static Attr _oncuechange(string? script) => Text("oncuechange", script);

    /// <summary>Runs JavaScript on <c>cut</c>.</summary>
    public static Attr _oncut(string? script) => Text("oncut", script);

    /// <summary>Runs JavaScript on <c>dblclick</c>.</summary>
    public static Attr _ondblclick(string? script) => Text("ondblclick", script);

    /// <summary>Runs JavaScript on <c>drag</c>.</summary>
    public static Attr _ondrag(string? script) => Text("ondrag", script);

    /// <summary>Runs JavaScript on <c>dragend</c>.</summary>
    public static Attr _ondragend(string? script) => Text("ondragend", script);

    /// <summary>Runs JavaScript on <c>dragenter</c>.</summary>
    public static Attr _ondragenter(string? script) => Text("ondragenter", script);

    /// <summary>Runs JavaScript on <c>dragleave</c>.</summary>
    public static Attr _ondragleave(string? script) => Text("ondragleave", script);

    /// <summary>Runs JavaScript on <c>dragover</c>.</summary>
    public static Attr _ondragover(string? script) => Text("ondragover", script);

    /// <summary>Runs JavaScript on <c>dragstart</c>.</summary>
    public static Attr _ondragstart(string? script) => Text("ondragstart", script);

    /// <summary>Runs JavaScript on <c>drop</c>.</summary>
    public static Attr _ondrop(string? script) => Text("ondrop", script);

    /// <summary>Runs JavaScript on <c>durationchange</c>.</summary>
    public static Attr _ondurationchange(string? script) => Text("ondurationchange", script);

    /// <summary>Runs JavaScript on <c>emptied</c>.</summary>
    public static Attr _onemptied(string? script) => Text("onemptied", script);

    /// <summary>Runs JavaScript on <c>ended</c>.</summary>
    public static Attr _onended(string? script) => Text("onended", script);

    /// <summary>Runs JavaScript on <c>error</c>.</summary>
    public static Attr _onerror(string? script) => Text("onerror", script);

    /// <summary>Runs JavaScript on <c>focus</c>.</summary>
    public static Attr _onfocus(string? script) => Text("onfocus", script);

    /// <summary>Runs JavaScript on <c>formdata</c>.</summary>
    public static Attr _onformdata(string? script) => Text("onformdata", script);

    /// <summary>Runs JavaScript on <c>fullscreenchange</c>.</summary>
    public static Attr _onfullscreenchange(string? script) => Text("onfullscreenchange", script);

    /// <summary>Runs JavaScript on <c>fullscreenerror</c>.</summary>
    public static Attr _onfullscreenerror(string? script) => Text("onfullscreenerror", script);

    /// <summary>Runs JavaScript on <c>gotpointercapture</c>.</summary>
    public static Attr _ongotpointercapture(string? script) => Text("ongotpointercapture", script);

    /// <summary>Runs JavaScript on <c>hashchange</c>.</summary>
    public static Attr _onhashchange(string? script) => Text("onhashchange", script);

    /// <summary>Runs JavaScript on <c>input</c>.</summary>
    public static Attr _oninput(string? script) => Text("oninput", script);

    /// <summary>Runs JavaScript on <c>invalid</c>.</summary>
    public static Attr _oninvalid(string? script) => Text("oninvalid", script);

    /// <summary>Runs JavaScript on <c>keydown</c>.</summary>
    public static Attr _onkeydown(string? script) => Text("onkeydown", script);

    /// <summary>Runs JavaScript on <c>keypress</c>.</summary>
    public static Attr _onkeypress(string? script) => Text("onkeypress", script);

    /// <summary>Runs JavaScript on <c>keyup</c>.</summary>
    public static Attr _onkeyup(string? script) => Text("onkeyup", script);

    /// <summary>Runs JavaScript on <c>languagechange</c>.</summary>
    public static Attr _onlanguagechange(string? script) => Text("onlanguagechange", script);

    /// <summary>Runs JavaScript on <c>load</c>.</summary>
    public static Attr _onload(string? script) => Text("onload", script);

    /// <summary>Runs JavaScript on <c>loadeddata</c>.</summary>
    public static Attr _onloadeddata(string? script) => Text("onloadeddata", script);

    /// <summary>Runs JavaScript on <c>loadedmetadata</c>.</summary>
    public static Attr _onloadedmetadata(string? script) => Text("onloadedmetadata", script);

    /// <summary>Runs JavaScript on <c>loadstart</c>.</summary>
    public static Attr _onloadstart(string? script) => Text("onloadstart", script);

    /// <summary>Runs JavaScript on <c>lostpointercapture</c>.</summary>
    public static Attr _onlostpointercapture(string? script) => Text("onlostpointercapture", script);

    /// <summary>Runs JavaScript on <c>message</c>.</summary>
    public static Attr _onmessage(string? script) => Text("onmessage", script);

    /// <summary>Runs JavaScript on <c>messageerror</c>.</summary>
    public static Attr _onmessageerror(string? script) => Text("onmessageerror", script);

    /// <summary>Runs JavaScript on <c>mousedown</c>.</summary>
    public static Attr _onmousedown(string? script) => Text("onmousedown", script);

    /// <summary>Runs JavaScript on <c>mouseenter</c>.</summary>
    public static Attr _onmouseenter(string? script) => Text("onmouseenter", script);

    /// <summary>Runs JavaScript on <c>mouseleave</c>.</summary>
    public static Attr _onmouseleave(string? script) => Text("onmouseleave", script);

    /// <summary>Runs JavaScript on <c>mousemove</c>.</summary>
    public static Attr _onmousemove(string? script) => Text("onmousemove", script);

    /// <summary>Runs JavaScript on <c>mouseout</c>.</summary>
    public static Attr _onmouseout(string? script) => Text("onmouseout", script);

    /// <summary>Runs JavaScript on <c>mouseover</c>.</summary>
    public static Attr _onmouseover(string? script) => Text("onmouseover", script);

    /// <summary>Runs JavaScript on <c>mouseup</c>.</summary>
    public static Attr _onmouseup(string? script) => Text("onmouseup", script);

    /// <summary>Runs JavaScript on <c>offline</c>.</summary>
    public static Attr _onoffline(string? script) => Text("onoffline", script);

    /// <summary>Runs JavaScript on <c>online</c>.</summary>
    public static Attr _ononline(string? script) => Text("ononline", script);

    /// <summary>Runs JavaScript on <c>pagehide</c>.</summary>
    public static Attr _onpagehide(string? script) => Text("onpagehide", script);

    /// <summary>Runs JavaScript on <c>pagereveal</c>.</summary>
    public static Attr _onpagereveal(string? script) => Text("onpagereveal", script);

    /// <summary>Runs JavaScript on <c>pageshow</c>.</summary>
    public static Attr _onpageshow(string? script) => Text("onpageshow", script);

    /// <summary>Runs JavaScript on <c>pageswap</c>.</summary>
    public static Attr _onpageswap(string? script) => Text("onpageswap", script);

    /// <summary>Runs JavaScript on <c>paste</c>.</summary>
    public static Attr _onpaste(string? script) => Text("onpaste", script);

    /// <summary>Runs JavaScript on <c>pause</c>.</summary>
    public static Attr _onpause(string? script) => Text("onpause", script);

    /// <summary>Runs JavaScript on <c>play</c>.</summary>
    public static Attr _onplay(string? script) => Text("onplay", script);

    /// <summary>Runs JavaScript on <c>playing</c>.</summary>
    public static Attr _onplaying(string? script) => Text("onplaying", script);

    /// <summary>Runs JavaScript on <c>pointercancel</c>.</summary>
    public static Attr _onpointercancel(string? script) => Text("onpointercancel", script);

    /// <summary>Runs JavaScript on <c>pointerdown</c>.</summary>
    public static Attr _onpointerdown(string? script) => Text("onpointerdown", script);

    /// <summary>Runs JavaScript on <c>pointerenter</c>.</summary>
    public static Attr _onpointerenter(string? script) => Text("onpointerenter", script);

    /// <summary>Runs JavaScript on <c>pointerleave</c>.</summary>
    public static Attr _onpointerleave(string? script) => Text("onpointerleave", script);

    /// <summary>Runs JavaScript on <c>pointermove</c>.</summary>
    public static Attr _onpointermove(string? script) => Text("onpointermove", script);

    /// <summary>Runs JavaScript on <c>pointerout</c>.</summary>
    public static Attr _onpointerout(string? script) => Text("onpointerout", script);

    /// <summary>Runs JavaScript on <c>pointerover</c>.</summary>
    public static Attr _onpointerover(string? script) => Text("onpointerover", script);

    /// <summary>Runs JavaScript on <c>pointerup</c>.</summary>
    public static Attr _onpointerup(string? script) => Text("onpointerup", script);

    /// <summary>Runs JavaScript on <c>popstate</c>.</summary>
    public static Attr _onpopstate(string? script) => Text("onpopstate", script);

    /// <summary>Runs JavaScript on <c>progress</c>.</summary>
    public static Attr _onprogress(string? script) => Text("onprogress", script);

    /// <summary>Runs JavaScript on <c>ratechange</c>.</summary>
    public static Attr _onratechange(string? script) => Text("onratechange", script);

    /// <summary>Runs JavaScript on <c>rejectionhandled</c>.</summary>
    public static Attr _onrejectionhandled(string? script) => Text("onrejectionhandled", script);

    /// <summary>Runs JavaScript on <c>reset</c>.</summary>
    public static Attr _onreset(string? script) => Text("onreset", script);

    /// <summary>Runs JavaScript on <c>resize</c>.</summary>
    public static Attr _onresize(string? script) => Text("onresize", script);

    /// <summary>Runs JavaScript on <c>scroll</c>.</summary>
    public static Attr _onscroll(string? script) => Text("onscroll", script);

    /// <summary>Runs JavaScript on <c>scrollend</c>.</summary>
    public static Attr _onscrollend(string? script) => Text("onscrollend", script);

    /// <summary>Runs JavaScript on <c>securitypolicyviolation</c>.</summary>
    public static Attr _onsecuritypolicyviolation(string? script) => Text("onsecuritypolicyviolation", script);

    /// <summary>Runs JavaScript on <c>seeked</c>.</summary>
    public static Attr _onseeked(string? script) => Text("onseeked", script);

    /// <summary>Runs JavaScript on <c>seeking</c>.</summary>
    public static Attr _onseeking(string? script) => Text("onseeking", script);

    /// <summary>Runs JavaScript on <c>select</c>.</summary>
    public static Attr _onselect(string? script) => Text("onselect", script);

    /// <summary>Runs JavaScript on <c>selectionchange</c>.</summary>
    public static Attr _onselectionchange(string? script) => Text("onselectionchange", script);

    /// <summary>Runs JavaScript on <c>selectstart</c>.</summary>
    public static Attr _onselectstart(string? script) => Text("onselectstart", script);

    /// <summary>Runs JavaScript on <c>slotchange</c>.</summary>
    public static Attr _onslotchange(string? script) => Text("onslotchange", script);

    /// <summary>Runs JavaScript on <c>stalled</c>.</summary>
    public static Attr _onstalled(string? script) => Text("onstalled", script);

    /// <summary>Runs JavaScript on <c>storage</c>.</summary>
    public static Attr _onstorage(string? script) => Text("onstorage", script);

    /// <summary>Runs JavaScript on <c>submit</c>.</summary>
    public static Attr _onsubmit(string? script) => Text("onsubmit", script);

    /// <summary>Runs JavaScript on <c>suspend</c>.</summary>
    public static Attr _onsuspend(string? script) => Text("onsuspend", script);

    /// <summary>Runs JavaScript on <c>timeupdate</c>.</summary>
    public static Attr _ontimeupdate(string? script) => Text("ontimeupdate", script);

    /// <summary>Runs JavaScript on <c>toggle</c>.</summary>
    public static Attr _ontoggle(string? script) => Text("ontoggle", script);

    /// <summary>Runs JavaScript on <c>touchcancel</c>.</summary>
    public static Attr _ontouchcancel(string? script) => Text("ontouchcancel", script);

    /// <summary>Runs JavaScript on <c>touchend</c>.</summary>
    public static Attr _ontouchend(string? script) => Text("ontouchend", script);

    /// <summary>Runs JavaScript on <c>touchmove</c>.</summary>
    public static Attr _ontouchmove(string? script) => Text("ontouchmove", script);

    /// <summary>Runs JavaScript on <c>touchstart</c>.</summary>
    public static Attr _ontouchstart(string? script) => Text("ontouchstart", script);

    /// <summary>Runs JavaScript on <c>transitioncancel</c>.</summary>
    public static Attr _ontransitioncancel(string? script) => Text("ontransitioncancel", script);

    /// <summary>Runs JavaScript on <c>transitionend</c>.</summary>
    public static Attr _ontransitionend(string? script) => Text("ontransitionend", script);

    /// <summary>Runs JavaScript on <c>transitionrun</c>.</summary>
    public static Attr _ontransitionrun(string? script) => Text("ontransitionrun", script);

    /// <summary>Runs JavaScript on <c>transitionstart</c>.</summary>
    public static Attr _ontransitionstart(string? script) => Text("ontransitionstart", script);

    /// <summary>Runs JavaScript on <c>unhandledrejection</c>.</summary>
    public static Attr _onunhandledrejection(string? script) => Text("onunhandledrejection", script);

    /// <summary>Runs JavaScript on <c>unload</c>.</summary>
    public static Attr _onunload(string? script) => Text("onunload", script);

    /// <summary>Runs JavaScript on <c>volumechange</c>.</summary>
    public static Attr _onvolumechange(string? script) => Text("onvolumechange", script);

    /// <summary>Runs JavaScript on <c>waiting</c>.</summary>
    public static Attr _onwaiting(string? script) => Text("onwaiting", script);

    /// <summary>Runs JavaScript on <c>wheel</c>.</summary>
    public static Attr _onwheel(string? script) => Text("onwheel", script);

    // Plumbing

    private static Attr Text(string name, string? value) => value == null ? default : new Attr(null, name, value);

    private static Attr Flag(string name, bool on) => on ? new Attr(null, name, null) : default;

    private static string TrueFalse(bool value) => value ? "true" : "false";

    // HTML numbers are written the same in every culture: 0.5, never 0,5.
    private static string? Number(long? value) => value?.ToString(CultureInfo.InvariantCulture);

    private static string? Number(decimal? value) => value?.ToString(CultureInfo.InvariantCulture);

    private static string? Number(double? value) => value?.ToString(CultureInfo.InvariantCulture);

    private static string? Number(float? value) => value?.ToString(CultureInfo.InvariantCulture);

    private static Attr Prefixed(string prefix, string name, string? value) => value == null ? default : new Attr(prefix, Attr.CheckName(name), value);
}
