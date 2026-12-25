using System.Runtime.CompilerServices;

namespace Codezerg.DirectHtml;

// The same attributes with their value as $"...": see AttrText. Each hands its text to the function that takes a string, in
// Attrs.cs or Attrs.Htmx.cs, which is where they are described. A test checks that none is missing.
public static partial class Attrs
{
    /// <summary><c>class</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _class(ref AttrText value) => _class(value.ToStringAndClear());

    /// <summary><c>class</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _class(ref AttrText value, bool on) => _class(value.ToStringAndClear(), on);

    /// <summary>Any attribute by name, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _attr(string name, ref AttrText value) => _attr(name, value.ToStringAndClear());

    /// <summary><c>data-*</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _data(string name, ref AttrText value) => _data(name, value.ToStringAndClear());

    /// <summary><c>aria-*</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _aria(string name, ref AttrText value) => _aria(name, value.ToStringAndClear());

    /// <summary><c>id</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _id(ref AttrText value) => _id(value.ToStringAndClear());

    /// <summary><c>style</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _style(ref AttrText value) => _style(value.ToStringAndClear());

    /// <summary><c>title</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _title(ref AttrText value) => _title(value.ToStringAndClear());

    /// <summary><c>lang</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _lang(ref AttrText value) => _lang(value.ToStringAndClear());

    /// <summary><c>dir</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _dir(ref AttrText value) => _dir(value.ToStringAndClear());

    /// <summary><c>role</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _role(ref AttrText value) => _role(value.ToStringAndClear());

    /// <summary><c>hidden</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hidden(ref AttrText value) => _hidden(value.ToStringAndClear());

    /// <summary><c>tabindex</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _tabindex(ref AttrText value) => _tabindex(value.ToStringAndClear());

    /// <summary><c>accesskey</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _accesskey(ref AttrText value) => _accesskey(value.ToStringAndClear());

    /// <summary><c>contenteditable</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _contenteditable(ref AttrText value) => _contenteditable(value.ToStringAndClear());

    /// <summary><c>translate</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _translate(ref AttrText value) => _translate(value.ToStringAndClear());

    /// <summary><c>autocapitalize</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _autocapitalize(ref AttrText value) => _autocapitalize(value.ToStringAndClear());

    /// <summary><c>autocorrect</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _autocorrect(ref AttrText value) => _autocorrect(value.ToStringAndClear());

    /// <summary><c>inputmode</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _inputmode(ref AttrText value) => _inputmode(value.ToStringAndClear());

    /// <summary><c>enterkeyhint</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _enterkeyhint(ref AttrText value) => _enterkeyhint(value.ToStringAndClear());

    /// <summary><c>popover</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _popover(ref AttrText value) => _popover(value.ToStringAndClear());

    /// <summary><c>slot</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _slot(ref AttrText value) => _slot(value.ToStringAndClear());

    /// <summary><c>part</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _part(ref AttrText value) => _part(value.ToStringAndClear());

    /// <summary><c>exportparts</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _exportparts(ref AttrText value) => _exportparts(value.ToStringAndClear());

    /// <summary><c>is</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _is(ref AttrText value) => _is(value.ToStringAndClear());

    /// <summary><c>nonce</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _nonce(ref AttrText value) => _nonce(value.ToStringAndClear());

    /// <summary><c>headingoffset</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _headingoffset(ref AttrText value) => _headingoffset(value.ToStringAndClear());

    /// <summary><c>itemtype</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _itemtype(ref AttrText value) => _itemtype(value.ToStringAndClear());

    /// <summary><c>itemprop</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _itemprop(ref AttrText value) => _itemprop(value.ToStringAndClear());

    /// <summary><c>itemid</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _itemid(ref AttrText value) => _itemid(value.ToStringAndClear());

    /// <summary><c>itemref</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _itemref(ref AttrText value) => _itemref(value.ToStringAndClear());

    /// <summary><c>href</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _href(ref AttrText value) => _href(value.ToStringAndClear());

    /// <summary><c>target</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _target(ref AttrText value) => _target(value.ToStringAndClear());

    /// <summary><c>rel</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _rel(ref AttrText value) => _rel(value.ToStringAndClear());

    /// <summary><c>download</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _download(ref AttrText value) => _download(value.ToStringAndClear());

    /// <summary><c>hreflang</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hreflang(ref AttrText value) => _hreflang(value.ToStringAndClear());

    /// <summary><c>ping</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ping(ref AttrText value) => _ping(value.ToStringAndClear());

    /// <summary><c>referrerpolicy</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _referrerpolicy(ref AttrText value) => _referrerpolicy(value.ToStringAndClear());

    /// <summary><c>media</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _media(ref AttrText value) => _media(value.ToStringAndClear());

    /// <summary><c>as</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _as(ref AttrText value) => _as(value.ToStringAndClear());

    /// <summary><c>integrity</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _integrity(ref AttrText value) => _integrity(value.ToStringAndClear());

    /// <summary><c>crossorigin</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _crossorigin(ref AttrText value) => _crossorigin(value.ToStringAndClear());

    /// <summary><c>fetchpriority</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _fetchpriority(ref AttrText value) => _fetchpriority(value.ToStringAndClear());

    /// <summary><c>blocking</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _blocking(ref AttrText value) => _blocking(value.ToStringAndClear());

    /// <summary><c>color</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _color(ref AttrText value) => _color(value.ToStringAndClear());

    /// <summary><c>imagesrcset</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _imagesrcset(ref AttrText value) => _imagesrcset(value.ToStringAndClear());

    /// <summary><c>imagesizes</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _imagesizes(ref AttrText value) => _imagesizes(value.ToStringAndClear());

    /// <summary><c>charset</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _charset(ref AttrText value) => _charset(value.ToStringAndClear());

    /// <summary><c>content</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _content(ref AttrText value) => _content(value.ToStringAndClear());

    /// <summary><c>http-equiv</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _http_equiv(ref AttrText value) => _http_equiv(value.ToStringAndClear());

    /// <summary><c>property</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _property(ref AttrText value) => _property(value.ToStringAndClear());

    /// <summary><c>src</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _src(ref AttrText value) => _src(value.ToStringAndClear());

    /// <summary><c>srcset</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _srcset(ref AttrText value) => _srcset(value.ToStringAndClear());

    /// <summary><c>sizes</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _sizes(ref AttrText value) => _sizes(value.ToStringAndClear());

    /// <summary><c>alt</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _alt(ref AttrText value) => _alt(value.ToStringAndClear());

    /// <summary><c>width</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _width(ref AttrText value) => _width(value.ToStringAndClear());

    /// <summary><c>height</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _height(ref AttrText value) => _height(value.ToStringAndClear());

    /// <summary><c>loading</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _loading(ref AttrText value) => _loading(value.ToStringAndClear());

    /// <summary><c>decoding</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _decoding(ref AttrText value) => _decoding(value.ToStringAndClear());

    /// <summary><c>usemap</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _usemap(ref AttrText value) => _usemap(value.ToStringAndClear());

    /// <summary><c>shape</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _shape(ref AttrText value) => _shape(value.ToStringAndClear());

    /// <summary><c>coords</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _coords(ref AttrText value) => _coords(value.ToStringAndClear());

    /// <summary><c>poster</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _poster(ref AttrText value) => _poster(value.ToStringAndClear());

    /// <summary><c>preload</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _preload(ref AttrText value) => _preload(value.ToStringAndClear());

    /// <summary><c>kind</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _kind(ref AttrText value) => _kind(value.ToStringAndClear());

    /// <summary><c>srclang</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _srclang(ref AttrText value) => _srclang(value.ToStringAndClear());

    /// <summary><c>controlslist</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _controlslist(ref AttrText value) => _controlslist(value.ToStringAndClear());

    /// <summary><c>srcdoc</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _srcdoc(ref AttrText value) => _srcdoc(value.ToStringAndClear());

    /// <summary><c>sandbox</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _sandbox(ref AttrText value) => _sandbox(value.ToStringAndClear());

    /// <summary><c>allow</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _allow(ref AttrText value) => _allow(value.ToStringAndClear());

    /// <summary><c>action</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _action(ref AttrText value) => _action(value.ToStringAndClear());

    /// <summary><c>method</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _method(ref AttrText value) => _method(value.ToStringAndClear());

    /// <summary><c>enctype</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _enctype(ref AttrText value) => _enctype(value.ToStringAndClear());

    /// <summary><c>accept-charset</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _accept_charset(ref AttrText value) => _accept_charset(value.ToStringAndClear());

    /// <summary><c>name</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _name(ref AttrText value) => _name(value.ToStringAndClear());

    /// <summary><c>value</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _value(ref AttrText value) => _value(value.ToStringAndClear());

    /// <summary><c>type</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _type(ref AttrText value) => _type(value.ToStringAndClear());

    /// <summary><c>for</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _for(ref AttrText value) => _for(value.ToStringAndClear());

    /// <summary><c>form</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _form(ref AttrText value) => _form(value.ToStringAndClear());

    /// <summary><c>placeholder</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _placeholder(ref AttrText value) => _placeholder(value.ToStringAndClear());

    /// <summary><c>min</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _min(ref AttrText value) => _min(value.ToStringAndClear());

    /// <summary><c>max</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _max(ref AttrText value) => _max(value.ToStringAndClear());

    /// <summary><c>step</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _step(ref AttrText value) => _step(value.ToStringAndClear());

    /// <summary><c>minlength</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _minlength(ref AttrText value) => _minlength(value.ToStringAndClear());

    /// <summary><c>maxlength</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _maxlength(ref AttrText value) => _maxlength(value.ToStringAndClear());

    /// <summary><c>pattern</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _pattern(ref AttrText value) => _pattern(value.ToStringAndClear());

    /// <summary><c>size</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _size(ref AttrText value) => _size(value.ToStringAndClear());

    /// <summary><c>rows</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _rows(ref AttrText value) => _rows(value.ToStringAndClear());

    /// <summary><c>cols</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _cols(ref AttrText value) => _cols(value.ToStringAndClear());

    /// <summary><c>wrap</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _wrap(ref AttrText value) => _wrap(value.ToStringAndClear());

    /// <summary><c>autocomplete</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _autocomplete(ref AttrText value) => _autocomplete(value.ToStringAndClear());

    /// <summary><c>list</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _list(ref AttrText value) => _list(value.ToStringAndClear());

    /// <summary><c>dirname</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _dirname(ref AttrText value) => _dirname(value.ToStringAndClear());

    /// <summary><c>accept</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _accept(ref AttrText value) => _accept(value.ToStringAndClear());

    /// <summary><c>capture</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _capture(ref AttrText value) => _capture(value.ToStringAndClear());

    /// <summary><c>colorspace</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _colorspace(ref AttrText value) => _colorspace(value.ToStringAndClear());

    /// <summary><c>formaction</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _formaction(ref AttrText value) => _formaction(value.ToStringAndClear());

    /// <summary><c>formmethod</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _formmethod(ref AttrText value) => _formmethod(value.ToStringAndClear());

    /// <summary><c>formenctype</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _formenctype(ref AttrText value) => _formenctype(value.ToStringAndClear());

    /// <summary><c>formtarget</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _formtarget(ref AttrText value) => _formtarget(value.ToStringAndClear());

    /// <summary><c>popovertarget</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _popovertarget(ref AttrText value) => _popovertarget(value.ToStringAndClear());

    /// <summary><c>popovertargetaction</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _popovertargetaction(ref AttrText value) => _popovertargetaction(value.ToStringAndClear());

    /// <summary><c>command</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _command(ref AttrText value) => _command(value.ToStringAndClear());

    /// <summary><c>commandfor</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _commandfor(ref AttrText value) => _commandfor(value.ToStringAndClear());

    /// <summary><c>label</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _label(ref AttrText value) => _label(value.ToStringAndClear());

    /// <summary><c>low</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _low(ref AttrText value) => _low(value.ToStringAndClear());

    /// <summary><c>high</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _high(ref AttrText value) => _high(value.ToStringAndClear());

    /// <summary><c>optimum</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _optimum(ref AttrText value) => _optimum(value.ToStringAndClear());

    /// <summary><c>colspan</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _colspan(ref AttrText value) => _colspan(value.ToStringAndClear());

    /// <summary><c>rowspan</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _rowspan(ref AttrText value) => _rowspan(value.ToStringAndClear());

    /// <summary><c>headers</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _headers(ref AttrText value) => _headers(value.ToStringAndClear());

    /// <summary><c>scope</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _scope(ref AttrText value) => _scope(value.ToStringAndClear());

    /// <summary><c>abbr</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _abbr(ref AttrText value) => _abbr(value.ToStringAndClear());

    /// <summary><c>span</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _span(ref AttrText value) => _span(value.ToStringAndClear());

    /// <summary><c>start</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    [OverloadResolutionPriority(1)]
    public static Attr _start(ref AttrText value) => _start(value.ToStringAndClear());

    /// <summary><c>datetime</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _datetime(ref AttrText value) => _datetime(value.ToStringAndClear());

    /// <summary><c>cite</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _cite(ref AttrText value) => _cite(value.ToStringAndClear());

    /// <summary><c>closedby</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _closedby(ref AttrText value) => _closedby(value.ToStringAndClear());

    /// <summary><c>shadowrootmode</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _shadowrootmode(ref AttrText value) => _shadowrootmode(value.ToStringAndClear());

    /// <summary><c>shadowrootslotassignment</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _shadowrootslotassignment(ref AttrText value) => _shadowrootslotassignment(value.ToStringAndClear());

    /// <summary><c>onafterprint</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onafterprint(ref AttrText script) => _onafterprint(script.ToStringAndClear());

    /// <summary><c>onanimationcancel</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onanimationcancel(ref AttrText script) => _onanimationcancel(script.ToStringAndClear());

    /// <summary><c>onanimationend</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onanimationend(ref AttrText script) => _onanimationend(script.ToStringAndClear());

    /// <summary><c>onanimationiteration</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onanimationiteration(ref AttrText script) => _onanimationiteration(script.ToStringAndClear());

    /// <summary><c>onanimationstart</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onanimationstart(ref AttrText script) => _onanimationstart(script.ToStringAndClear());

    /// <summary><c>onauxclick</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onauxclick(ref AttrText script) => _onauxclick(script.ToStringAndClear());

    /// <summary><c>onbeforeinput</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onbeforeinput(ref AttrText script) => _onbeforeinput(script.ToStringAndClear());

    /// <summary><c>onbeforematch</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onbeforematch(ref AttrText script) => _onbeforematch(script.ToStringAndClear());

    /// <summary><c>onbeforeprint</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onbeforeprint(ref AttrText script) => _onbeforeprint(script.ToStringAndClear());

    /// <summary><c>onbeforetoggle</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onbeforetoggle(ref AttrText script) => _onbeforetoggle(script.ToStringAndClear());

    /// <summary><c>onbeforeunload</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onbeforeunload(ref AttrText script) => _onbeforeunload(script.ToStringAndClear());

    /// <summary><c>onblur</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onblur(ref AttrText script) => _onblur(script.ToStringAndClear());

    /// <summary><c>oncancel</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncancel(ref AttrText script) => _oncancel(script.ToStringAndClear());

    /// <summary><c>oncanplay</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncanplay(ref AttrText script) => _oncanplay(script.ToStringAndClear());

    /// <summary><c>oncanplaythrough</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncanplaythrough(ref AttrText script) => _oncanplaythrough(script.ToStringAndClear());

    /// <summary><c>onchange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onchange(ref AttrText script) => _onchange(script.ToStringAndClear());

    /// <summary><c>onclick</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onclick(ref AttrText script) => _onclick(script.ToStringAndClear());

    /// <summary><c>onclose</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onclose(ref AttrText script) => _onclose(script.ToStringAndClear());

    /// <summary><c>oncommand</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncommand(ref AttrText script) => _oncommand(script.ToStringAndClear());

    /// <summary><c>oncontextlost</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncontextlost(ref AttrText script) => _oncontextlost(script.ToStringAndClear());

    /// <summary><c>oncontextmenu</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncontextmenu(ref AttrText script) => _oncontextmenu(script.ToStringAndClear());

    /// <summary><c>oncontextrestored</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncontextrestored(ref AttrText script) => _oncontextrestored(script.ToStringAndClear());

    /// <summary><c>oncopy</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncopy(ref AttrText script) => _oncopy(script.ToStringAndClear());

    /// <summary><c>oncuechange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncuechange(ref AttrText script) => _oncuechange(script.ToStringAndClear());

    /// <summary><c>oncut</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oncut(ref AttrText script) => _oncut(script.ToStringAndClear());

    /// <summary><c>ondblclick</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ondblclick(ref AttrText script) => _ondblclick(script.ToStringAndClear());

    /// <summary><c>ondrag</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ondrag(ref AttrText script) => _ondrag(script.ToStringAndClear());

    /// <summary><c>ondragend</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ondragend(ref AttrText script) => _ondragend(script.ToStringAndClear());

    /// <summary><c>ondragenter</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ondragenter(ref AttrText script) => _ondragenter(script.ToStringAndClear());

    /// <summary><c>ondragleave</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ondragleave(ref AttrText script) => _ondragleave(script.ToStringAndClear());

    /// <summary><c>ondragover</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ondragover(ref AttrText script) => _ondragover(script.ToStringAndClear());

    /// <summary><c>ondragstart</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ondragstart(ref AttrText script) => _ondragstart(script.ToStringAndClear());

    /// <summary><c>ondrop</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ondrop(ref AttrText script) => _ondrop(script.ToStringAndClear());

    /// <summary><c>ondurationchange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ondurationchange(ref AttrText script) => _ondurationchange(script.ToStringAndClear());

    /// <summary><c>onemptied</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onemptied(ref AttrText script) => _onemptied(script.ToStringAndClear());

    /// <summary><c>onended</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onended(ref AttrText script) => _onended(script.ToStringAndClear());

    /// <summary><c>onerror</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onerror(ref AttrText script) => _onerror(script.ToStringAndClear());

    /// <summary><c>onfocus</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onfocus(ref AttrText script) => _onfocus(script.ToStringAndClear());

    /// <summary><c>onformdata</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onformdata(ref AttrText script) => _onformdata(script.ToStringAndClear());

    /// <summary><c>onfullscreenchange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onfullscreenchange(ref AttrText script) => _onfullscreenchange(script.ToStringAndClear());

    /// <summary><c>onfullscreenerror</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onfullscreenerror(ref AttrText script) => _onfullscreenerror(script.ToStringAndClear());

    /// <summary><c>ongotpointercapture</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ongotpointercapture(ref AttrText script) => _ongotpointercapture(script.ToStringAndClear());

    /// <summary><c>onhashchange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onhashchange(ref AttrText script) => _onhashchange(script.ToStringAndClear());

    /// <summary><c>oninput</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oninput(ref AttrText script) => _oninput(script.ToStringAndClear());

    /// <summary><c>oninvalid</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _oninvalid(ref AttrText script) => _oninvalid(script.ToStringAndClear());

    /// <summary><c>onkeydown</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onkeydown(ref AttrText script) => _onkeydown(script.ToStringAndClear());

    /// <summary><c>onkeypress</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onkeypress(ref AttrText script) => _onkeypress(script.ToStringAndClear());

    /// <summary><c>onkeyup</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onkeyup(ref AttrText script) => _onkeyup(script.ToStringAndClear());

    /// <summary><c>onlanguagechange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onlanguagechange(ref AttrText script) => _onlanguagechange(script.ToStringAndClear());

    /// <summary><c>onload</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onload(ref AttrText script) => _onload(script.ToStringAndClear());

    /// <summary><c>onloadeddata</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onloadeddata(ref AttrText script) => _onloadeddata(script.ToStringAndClear());

    /// <summary><c>onloadedmetadata</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onloadedmetadata(ref AttrText script) => _onloadedmetadata(script.ToStringAndClear());

    /// <summary><c>onloadstart</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onloadstart(ref AttrText script) => _onloadstart(script.ToStringAndClear());

    /// <summary><c>onlostpointercapture</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onlostpointercapture(ref AttrText script) => _onlostpointercapture(script.ToStringAndClear());

    /// <summary><c>onmessage</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onmessage(ref AttrText script) => _onmessage(script.ToStringAndClear());

    /// <summary><c>onmessageerror</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onmessageerror(ref AttrText script) => _onmessageerror(script.ToStringAndClear());

    /// <summary><c>onmousedown</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onmousedown(ref AttrText script) => _onmousedown(script.ToStringAndClear());

    /// <summary><c>onmouseenter</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onmouseenter(ref AttrText script) => _onmouseenter(script.ToStringAndClear());

    /// <summary><c>onmouseleave</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onmouseleave(ref AttrText script) => _onmouseleave(script.ToStringAndClear());

    /// <summary><c>onmousemove</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onmousemove(ref AttrText script) => _onmousemove(script.ToStringAndClear());

    /// <summary><c>onmouseout</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onmouseout(ref AttrText script) => _onmouseout(script.ToStringAndClear());

    /// <summary><c>onmouseover</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onmouseover(ref AttrText script) => _onmouseover(script.ToStringAndClear());

    /// <summary><c>onmouseup</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onmouseup(ref AttrText script) => _onmouseup(script.ToStringAndClear());

    /// <summary><c>onoffline</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onoffline(ref AttrText script) => _onoffline(script.ToStringAndClear());

    /// <summary><c>ononline</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ononline(ref AttrText script) => _ononline(script.ToStringAndClear());

    /// <summary><c>onpagehide</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpagehide(ref AttrText script) => _onpagehide(script.ToStringAndClear());

    /// <summary><c>onpagereveal</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpagereveal(ref AttrText script) => _onpagereveal(script.ToStringAndClear());

    /// <summary><c>onpageshow</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpageshow(ref AttrText script) => _onpageshow(script.ToStringAndClear());

    /// <summary><c>onpageswap</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpageswap(ref AttrText script) => _onpageswap(script.ToStringAndClear());

    /// <summary><c>onpaste</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpaste(ref AttrText script) => _onpaste(script.ToStringAndClear());

    /// <summary><c>onpause</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpause(ref AttrText script) => _onpause(script.ToStringAndClear());

    /// <summary><c>onplay</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onplay(ref AttrText script) => _onplay(script.ToStringAndClear());

    /// <summary><c>onplaying</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onplaying(ref AttrText script) => _onplaying(script.ToStringAndClear());

    /// <summary><c>onpointercancel</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpointercancel(ref AttrText script) => _onpointercancel(script.ToStringAndClear());

    /// <summary><c>onpointerdown</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpointerdown(ref AttrText script) => _onpointerdown(script.ToStringAndClear());

    /// <summary><c>onpointerenter</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpointerenter(ref AttrText script) => _onpointerenter(script.ToStringAndClear());

    /// <summary><c>onpointerleave</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpointerleave(ref AttrText script) => _onpointerleave(script.ToStringAndClear());

    /// <summary><c>onpointermove</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpointermove(ref AttrText script) => _onpointermove(script.ToStringAndClear());

    /// <summary><c>onpointerout</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpointerout(ref AttrText script) => _onpointerout(script.ToStringAndClear());

    /// <summary><c>onpointerover</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpointerover(ref AttrText script) => _onpointerover(script.ToStringAndClear());

    /// <summary><c>onpointerup</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpointerup(ref AttrText script) => _onpointerup(script.ToStringAndClear());

    /// <summary><c>onpopstate</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onpopstate(ref AttrText script) => _onpopstate(script.ToStringAndClear());

    /// <summary><c>onprogress</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onprogress(ref AttrText script) => _onprogress(script.ToStringAndClear());

    /// <summary><c>onratechange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onratechange(ref AttrText script) => _onratechange(script.ToStringAndClear());

    /// <summary><c>onrejectionhandled</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onrejectionhandled(ref AttrText script) => _onrejectionhandled(script.ToStringAndClear());

    /// <summary><c>onreset</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onreset(ref AttrText script) => _onreset(script.ToStringAndClear());

    /// <summary><c>onresize</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onresize(ref AttrText script) => _onresize(script.ToStringAndClear());

    /// <summary><c>onscroll</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onscroll(ref AttrText script) => _onscroll(script.ToStringAndClear());

    /// <summary><c>onscrollend</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onscrollend(ref AttrText script) => _onscrollend(script.ToStringAndClear());

    /// <summary><c>onsecuritypolicyviolation</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onsecuritypolicyviolation(ref AttrText script) => _onsecuritypolicyviolation(script.ToStringAndClear());

    /// <summary><c>onseeked</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onseeked(ref AttrText script) => _onseeked(script.ToStringAndClear());

    /// <summary><c>onseeking</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onseeking(ref AttrText script) => _onseeking(script.ToStringAndClear());

    /// <summary><c>onselect</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onselect(ref AttrText script) => _onselect(script.ToStringAndClear());

    /// <summary><c>onselectionchange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onselectionchange(ref AttrText script) => _onselectionchange(script.ToStringAndClear());

    /// <summary><c>onselectstart</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onselectstart(ref AttrText script) => _onselectstart(script.ToStringAndClear());

    /// <summary><c>onslotchange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onslotchange(ref AttrText script) => _onslotchange(script.ToStringAndClear());

    /// <summary><c>onstalled</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onstalled(ref AttrText script) => _onstalled(script.ToStringAndClear());

    /// <summary><c>onstorage</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onstorage(ref AttrText script) => _onstorage(script.ToStringAndClear());

    /// <summary><c>onsubmit</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onsubmit(ref AttrText script) => _onsubmit(script.ToStringAndClear());

    /// <summary><c>onsuspend</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onsuspend(ref AttrText script) => _onsuspend(script.ToStringAndClear());

    /// <summary><c>ontimeupdate</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontimeupdate(ref AttrText script) => _ontimeupdate(script.ToStringAndClear());

    /// <summary><c>ontoggle</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontoggle(ref AttrText script) => _ontoggle(script.ToStringAndClear());

    /// <summary><c>ontouchcancel</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontouchcancel(ref AttrText script) => _ontouchcancel(script.ToStringAndClear());

    /// <summary><c>ontouchend</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontouchend(ref AttrText script) => _ontouchend(script.ToStringAndClear());

    /// <summary><c>ontouchmove</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontouchmove(ref AttrText script) => _ontouchmove(script.ToStringAndClear());

    /// <summary><c>ontouchstart</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontouchstart(ref AttrText script) => _ontouchstart(script.ToStringAndClear());

    /// <summary><c>ontransitioncancel</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontransitioncancel(ref AttrText script) => _ontransitioncancel(script.ToStringAndClear());

    /// <summary><c>ontransitionend</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontransitionend(ref AttrText script) => _ontransitionend(script.ToStringAndClear());

    /// <summary><c>ontransitionrun</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontransitionrun(ref AttrText script) => _ontransitionrun(script.ToStringAndClear());

    /// <summary><c>ontransitionstart</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _ontransitionstart(ref AttrText script) => _ontransitionstart(script.ToStringAndClear());

    /// <summary><c>onunhandledrejection</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onunhandledrejection(ref AttrText script) => _onunhandledrejection(script.ToStringAndClear());

    /// <summary><c>onunload</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onunload(ref AttrText script) => _onunload(script.ToStringAndClear());

    /// <summary><c>onvolumechange</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onvolumechange(ref AttrText script) => _onvolumechange(script.ToStringAndClear());

    /// <summary><c>onwaiting</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onwaiting(ref AttrText script) => _onwaiting(script.ToStringAndClear());

    /// <summary><c>onwheel</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _onwheel(ref AttrText script) => _onwheel(script.ToStringAndClear());

    /// <summary><c>hx-get</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_get(ref AttrText value) => _hx_get(value.ToStringAndClear());

    /// <summary><c>hx-post</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_post(ref AttrText value) => _hx_post(value.ToStringAndClear());

    /// <summary><c>hx-put</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_put(ref AttrText value) => _hx_put(value.ToStringAndClear());

    /// <summary><c>hx-patch</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_patch(ref AttrText value) => _hx_patch(value.ToStringAndClear());

    /// <summary><c>hx-delete</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_delete(ref AttrText value) => _hx_delete(value.ToStringAndClear());

    /// <summary><c>hx-query</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_query(ref AttrText value) => _hx_query(value.ToStringAndClear());

    /// <summary><c>hx-action</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_action(ref AttrText value) => _hx_action(value.ToStringAndClear());

    /// <summary><c>hx-method</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_method(ref AttrText value) => _hx_method(value.ToStringAndClear());

    /// <summary><c>hx-trigger</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_trigger(ref AttrText value) => _hx_trigger(value.ToStringAndClear());

    /// <summary><c>hx-confirm</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_confirm(ref AttrText value) => _hx_confirm(value.ToStringAndClear());

    /// <summary><c>hx-prompt</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_prompt(ref AttrText value) => _hx_prompt(value.ToStringAndClear());

    /// <summary><c>hx-sync</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_sync(ref AttrText value) => _hx_sync(value.ToStringAndClear());

    /// <summary><c>hx-vals</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_vals(ref AttrText value) => _hx_vals(value.ToStringAndClear());

    /// <summary><c>hx-include</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_include(ref AttrText value) => _hx_include(value.ToStringAndClear());

    /// <summary><c>hx-headers</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_headers(ref AttrText value) => _hx_headers(value.ToStringAndClear());

    /// <summary><c>hx-encoding</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_encoding(ref AttrText value) => _hx_encoding(value.ToStringAndClear());

    /// <summary><c>hx-params</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_params(ref AttrText value) => _hx_params(value.ToStringAndClear());

    /// <summary><c>hx-request</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_request(ref AttrText value) => _hx_request(value.ToStringAndClear());

    /// <summary><c>hx-config</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_config(ref AttrText value) => _hx_config(value.ToStringAndClear());

    /// <summary><c>hx-target</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_target(ref AttrText value) => _hx_target(value.ToStringAndClear());

    /// <summary><c>hx-swap</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_swap(ref AttrText value) => _hx_swap(value.ToStringAndClear());

    /// <summary><c>hx-select</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_select(ref AttrText value) => _hx_select(value.ToStringAndClear());

    /// <summary><c>hx-select-oob</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_select_oob(ref AttrText value) => _hx_select_oob(value.ToStringAndClear());

    /// <summary><c>hx-swap-oob</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_swap_oob(ref AttrText value) => _hx_swap_oob(value.ToStringAndClear());

    /// <summary><c>hx-indicator</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_indicator(ref AttrText value) => _hx_indicator(value.ToStringAndClear());

    /// <summary><c>hx-disabled-elt</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_disabled_elt(ref AttrText value) => _hx_disabled_elt(value.ToStringAndClear());

    /// <summary><c>hx-pending</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_pending(ref AttrText value) => _hx_pending(value.ToStringAndClear());

    /// <summary><c>hx-preload</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_preload(ref AttrText value) => _hx_preload(value.ToStringAndClear());

    /// <summary><c>hx-push-url</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_push_url(ref AttrText value) => _hx_push_url(value.ToStringAndClear());

    /// <summary><c>hx-replace-url</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_replace_url(ref AttrText value) => _hx_replace_url(value.ToStringAndClear());

    /// <summary><c>hx-ext</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_ext(ref AttrText value) => _hx_ext(value.ToStringAndClear());

    /// <summary><c>hx-disinherit</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_disinherit(ref AttrText value) => _hx_disinherit(value.ToStringAndClear());

    /// <summary><c>hx-inherit</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_inherit(ref AttrText value) => _hx_inherit(value.ToStringAndClear());

    /// <summary><c>hx-disable</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_disable(ref AttrText value) => _hx_disable(value.ToStringAndClear());

    /// <summary><c>hx-on</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_on(string eventName, ref AttrText script) => _hx_on(eventName, script.ToStringAndClear());

    /// <summary><c>hx-status</c>, with values in the holes of <c>$"..."</c>. Numbers and dates are written the same in every language.</summary>
    public static Attr _hx_status(string code, ref AttrText value) => _hx_status(code, value.ToStringAndClear());
}
