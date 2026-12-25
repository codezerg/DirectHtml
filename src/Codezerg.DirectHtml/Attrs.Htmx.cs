namespace Codezerg.DirectHtml;

// htmx, versions 2 and 4. Values are strings, written as in the htmx docs. "htmx 2" and "htmx 4" mark what only one version has.
// In htmx 4, an attribute meant for the elements inside says so: _hx_target("#list").inherited().
public static partial class Attrs
{
    // Requests

    /// <summary><c>hx-get</c>: sends a GET to this URL.</summary>
    public static Attr _hx_get(string? value) => Text("hx-get", value);

    /// <summary><c>hx-post</c>: sends a POST to this URL.</summary>
    public static Attr _hx_post(string? value) => Text("hx-post", value);

    /// <summary><c>hx-put</c>: sends a PUT to this URL.</summary>
    public static Attr _hx_put(string? value) => Text("hx-put", value);

    /// <summary><c>hx-patch</c>: sends a PATCH to this URL.</summary>
    public static Attr _hx_patch(string? value) => Text("hx-patch", value);

    /// <summary><c>hx-delete</c>: sends a DELETE to this URL.</summary>
    public static Attr _hx_delete(string? value) => Text("hx-delete", value);

    /// <summary><c>hx-query</c>: sends a QUERY to this URL. htmx 4.</summary>
    public static Attr _hx_query(string? value) => Text("hx-query", value);

    /// <summary><c>hx-action</c>: the URL, with the method in _hx_method. htmx 4.</summary>
    public static Attr _hx_action(string? value) => Text("hx-action", value);

    /// <summary><c>hx-method</c>: the method for _hx_action. htmx 4.</summary>
    public static Attr _hx_method(string? value) => Text("hx-method", value);

    /// <summary><c>hx-trigger</c>: what starts the request, with modifiers: "input changed delay:300ms".</summary>
    public static Attr _hx_trigger(string? value) => Text("hx-trigger", value);

    /// <summary><c>hx-confirm</c>: asks the user first.</summary>
    public static Attr _hx_confirm(string? value) => Text("hx-confirm", value);

    /// <summary><c>hx-prompt</c>: asks the user for a value, sent in the HX-Prompt header. In htmx 4 this is an extension.</summary>
    public static Attr _hx_prompt(string? value) => Text("hx-prompt", value);

    /// <summary><c>hx-sync</c>: how requests from several elements line up: "closest form:abort".</summary>
    public static Attr _hx_sync(string? value) => Text("hx-sync", value);

    /// <summary><c>hx-validate</c>: checks the form's fields before the request.</summary>
    public static Attr _hx_validate(bool value = true) => Text("hx-validate", TrueFalse(value));

    /// <summary><c>hx-boost</c>: turns the links and forms inside into htmx requests.</summary>
    public static Attr _hx_boost(bool value = true) => Text("hx-boost", TrueFalse(value));

    // What is sent

    /// <summary><c>hx-vals</c>: adds values, as JSON.</summary>
    public static Attr _hx_vals(string? value) => Text("hx-vals", value);

    /// <summary><c>hx-include</c>: adds the values of other elements, by CSS selector.</summary>
    public static Attr _hx_include(string? value) => Text("hx-include", value);

    /// <summary><c>hx-headers</c>: adds headers, as JSON.</summary>
    public static Attr _hx_headers(string? value) => Text("hx-headers", value);

    /// <summary><c>hx-encoding</c>: "multipart/form-data" for files.</summary>
    public static Attr _hx_encoding(string? value) => Text("hx-encoding", value);

    /// <summary><c>hx-params</c>: which values are sent: *, none, not a,b or a,b. htmx 2.</summary>
    public static Attr _hx_params(string? value) => Text("hx-params", value);

    /// <summary><c>hx-request</c>: settings for the request, as JSON. htmx 2; in htmx 4 it's _hx_config.</summary>
    public static Attr _hx_request(string? value) => Text("hx-request", value);

    /// <summary><c>hx-config</c>: settings for the request. htmx 4.</summary>
    public static Attr _hx_config(string? value) => Text("hx-config", value);

    // Where the answer goes

    /// <summary><c>hx-target</c>: where the response goes: a CSS selector, this, or closest, find, next, previous with a selector.</summary>
    public static Attr _hx_target(string? value) => Text("hx-target", value);

    /// <summary><c>hx-swap</c>: how the response is put in, with modifiers: "outerHTML transition:true".</summary>
    public static Attr _hx_swap(string? value) => Text("hx-swap", value);
    /// <summary><c>hx-swap</c>: how the response is put in, with modifiers: "outerHTML transition:true".</summary>
    public static Attr _hx_swap(HxSwap value) => Text("hx-swap", value.ToString());

    /// <summary><c>hx-select</c>: takes only this part of the response, by CSS selector.</summary>
    public static Attr _hx_select(string? value) => Text("hx-select", value);

    /// <summary><c>hx-select-oob</c>: puts these parts of the response elsewhere, by id.</summary>
    public static Attr _hx_select_oob(string? value) => Text("hx-select-oob", value);

    /// <summary><c>hx-swap-oob</c>: on an element in a response: put it in by its id, wherever that is. "true" replaces it.</summary>
    public static Attr _hx_swap_oob(string? value) => Text("hx-swap-oob", value);

    /// <summary><c>hx-preserve</c>: keeps this element as it is when what's around it is replaced. Needs an id.</summary>
    public static Attr _hx_preserve(bool on = true) => Flag("hx-preserve", on);

    /// <summary><c>hx-morph-skip</c>: a morph leaves this element alone. htmx 4.</summary>
    public static Attr _hx_morph_skip(bool on = true) => Flag("hx-morph-skip", on);

    /// <summary><c>hx-morph-skip-children</c>: a morph updates this element's attributes, and leaves its content alone. htmx 4.</summary>
    public static Attr _hx_morph_skip_children(bool on = true) => Flag("hx-morph-skip-children", on);

    // While the request runs

    /// <summary><c>hx-indicator</c>: the element that gets the htmx-request class while the request runs.</summary>
    public static Attr _hx_indicator(string? value) => Text("hx-indicator", value);

    /// <summary><c>hx-disabled-elt</c>: the elements that are disabled while the request runs. htmx 2; in htmx 4 it's _hx_disable("...").</summary>
    public static Attr _hx_disabled_elt(string? value) => Text("hx-disabled-elt", value);

    /// <summary><c>hx-pending</c>: the template shown while the request runs. htmx 4, extension.</summary>
    public static Attr _hx_pending(string? value) => Text("hx-pending", value);

    /// <summary><c>hx-preload</c>: loads the response before the click: "mouseover". Extension.</summary>
    public static Attr _hx_preload(string? value) => Text("hx-preload", value);

    // History

    /// <summary><c>hx-push-url</c>: puts the request's URL, or the one you give, in the address bar as a new page.</summary>
    public static Attr _hx_push_url(bool value = true) => Text("hx-push-url", TrueFalse(value));
    /// <summary><c>hx-push-url</c>: puts the request's URL, or the one you give, in the address bar as a new page.</summary>
    public static Attr _hx_push_url(string? value) => Text("hx-push-url", value);

    /// <summary><c>hx-replace-url</c>: puts the request's URL, or the one you give, in the address bar.</summary>
    public static Attr _hx_replace_url(bool value = true) => Text("hx-replace-url", TrueFalse(value));
    /// <summary><c>hx-replace-url</c>: puts the request's URL, or the one you give, in the address bar.</summary>
    public static Attr _hx_replace_url(string? value) => Text("hx-replace-url", value);

    /// <summary><c>hx-history</c>: false keeps this page out of the history cache. htmx 2.</summary>
    public static Attr _hx_history(bool value = true) => Text("hx-history", TrueFalse(value));

    /// <summary><c>hx-history-elt</c>: the element that's saved and restored for the Back button.</summary>
    public static Attr _hx_history_elt(bool on = true) => Flag("hx-history-elt", on);

    // Turning things on and off

    /// <summary><c>hx-ext</c>: turns on extensions. htmx 2; in htmx 4 loading their script is enough.</summary>
    public static Attr _hx_ext(string? value) => Text("hx-ext", value);

    /// <summary><c>hx-disinherit</c>: attributes the elements inside don't inherit. htmx 2.</summary>
    public static Attr _hx_disinherit(string? value) => Text("hx-disinherit", value);

    /// <summary><c>hx-inherit</c>: attributes the elements inside do inherit, when inheriting is turned off. htmx 2.</summary>
    public static Attr _hx_inherit(string? value) => Text("hx-inherit", value);

    /// <summary><c>hx-ignore</c>: htmx ignores this element and everything inside. htmx 4; in htmx 2 it's _hx_disable().</summary>
    public static Attr _hx_ignore(bool on = true) => Flag("hx-ignore", on);

    /// <summary><c>hx-disable</c> without a value, in htmx 2: htmx ignores this element and everything inside. In htmx 4 that is <see cref="_hx_ignore"/>.</summary>
    public static Attr _hx_disable(bool on = true) => Flag("hx-disable", on);
    /// <summary><c>hx-disable</c> with a value, in htmx 4: the elements that are disabled while the request runs, such as "find button". In htmx 2 that is <see cref="_hx_disabled_elt(string)"/>.</summary>
    public static Attr _hx_disable(string? value) => Text("hx-disable", value);

    // With a name in the attribute

    /// <summary>
    /// Runs JavaScript on an event: <c>_hx_on("click", "go()")</c> gives <c>hx-on:click</c>. htmx's own events are written as in
    /// its docs: <c>_hx_on("::after-request", "this.reset()")</c>, or "::after:request" in htmx 4.
    /// </summary>
    public static Attr _hx_on(string eventName, string? script)
    {
        Attr.CheckName(eventName);
        return script == null ? default : new Attr(eventName.StartsWith("::", StringComparison.Ordinal) ? "hx-on" : "hx-on:", eventName, script);
    }

    /// <summary>
    /// htmx 4: what to do when the response has this status. <c>_hx_status("422", "target:#errors")</c> gives <c>hx-status:422</c>.
    /// The code can be a pattern: "5xx".
    /// </summary>
    public static Attr _hx_status(string code, string? value) => value == null ? default : new Attr("hx-status:", Attr.CheckName(code), value);
}
