using System.Text;
using Microsoft.AspNetCore.Http;

namespace Codezerg.DirectHtml;

/// <summary>Reads the headers htmx sends with a request. "htmx 2" and "htmx 4" mark what only one version sends.</summary>
public static class HtmxRequestExtensions
{
    /// <summary>True when htmx made the request (HX-Request).</summary>
    public static bool IsHtmx(this HttpRequest request) => Is(request, "HX-Request", "true");

    /// <summary>
    /// True when htmx wants only the part that changes, not the whole page. False for a normal request, and also for the htmx
    /// requests that replace the whole page: a boosted link, or the Back button.
    /// </summary>
    /// <remarks>
    /// htmx 4 says it in HX-Request-Type. For htmx 2 it is an htmx request without HX-Boosted and HX-History-Restore-Request.
    /// The same URL then has two answers, so this also adds these headers to the response's Vary header. Without it, a browser
    /// can show the cached part as if it were the whole page.
    /// </remarks>
    public static bool WantsFragment(this HttpRequest request)
    {
        var response = request.HttpContext.Response;
        if (!response.HasStarted && !response.Headers.Vary.Contains(VaryBy))
            response.Headers.Append("Vary", VaryBy);

        if (!request.IsHtmx() || request.IsHistoryRestore())
            return false;
        var type = Header(request, "HX-Request-Type");
        return type == null ? !request.IsBoosted() : type == "partial";
    }

    /// <summary>True when the request came from a boosted link or form (HX-Boosted).</summary>
    public static bool IsBoosted(this HttpRequest request) => Is(request, "HX-Boosted", "true");

    /// <summary>True when htmx restores a page for the Back button (HX-History-Restore-Request). It wants the whole page.</summary>
    public static bool IsHistoryRestore(this HttpRequest request) => Is(request, "HX-History-Restore-Request", "true");

    /// <summary>The URL of the page the request came from (HX-Current-URL).</summary>
    public static string? HtmxCurrentUrl(this HttpRequest request) => Header(request, "HX-Current-URL");

    /// <summary>The element the response goes into (HX-Target): its id in htmx 2, "div#list" in htmx 4.</summary>
    public static string? HtmxTarget(this HttpRequest request) => Header(request, "HX-Target");

    /// <summary>The element that made the request, such as "button#save" (HX-Source). htmx 4.</summary>
    public static string? HtmxSource(this HttpRequest request) => Header(request, "HX-Source");

    /// <summary>The id of the element that made the request (HX-Trigger). htmx 2.</summary>
    public static string? HtmxTrigger(this HttpRequest request) => Header(request, "HX-Trigger");

    /// <summary>The name of the element that made the request (HX-Trigger-Name). htmx 2.</summary>
    public static string? HtmxTriggerName(this HttpRequest request) => Header(request, "HX-Trigger-Name");

    /// <summary>What the user typed into an hx-prompt (HX-Prompt).</summary>
    public static string? HtmxPrompt(this HttpRequest request) => Header(request, "HX-Prompt");

    private const string VaryBy = "HX-Request, HX-Request-Type, HX-Boosted, HX-History-Restore-Request";

    private static string? Header(HttpRequest request, string name)
    {
        var value = request.Headers[name].ToString();
        return value.Length == 0 ? null : value;
    }

    private static bool Is(HttpRequest request, string name, string value) =>
        string.Equals(request.Headers[name].ToString(), value, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Tells htmx what to do, through response headers. Each returns the response, so they chain:
/// <c>response.HxTrigger("cart-changed").HxReswap("none")</c>.
/// </summary>
public static class HtmxResponseExtensions
{
    /// <summary>Sends the browser to a URL, as a new page (HX-Redirect).</summary>
    public static HttpResponse HxRedirect(this HttpResponse response, string url) => Set(response, "HX-Redirect", Ascii(url));

    /// <summary>Goes to a URL without loading a new page, like a boosted link (HX-Location). With options: JSON.</summary>
    public static HttpResponse HxLocation(this HttpResponse response, string url) => Set(response, "HX-Location", url.StartsWith('{') ? url : Ascii(url));

    /// <summary>Reloads the page (HX-Refresh).</summary>
    public static HttpResponse HxRefresh(this HttpResponse response) => Set(response, "HX-Refresh", "true");

    /// <summary>Puts a URL in the address bar, as a new page in the history (HX-Push-Url).</summary>
    public static HttpResponse HxPushUrl(this HttpResponse response, string url) => Set(response, "HX-Push-Url", Ascii(url));

    /// <summary>Puts a URL in the address bar (HX-Replace-Url).</summary>
    public static HttpResponse HxReplaceUrl(this HttpResponse response, string url) => Set(response, "HX-Replace-Url", Ascii(url));

    /// <summary>Puts the response somewhere else, by CSS selector (HX-Retarget).</summary>
    public static HttpResponse HxRetarget(this HttpResponse response, string selector) => Set(response, "HX-Retarget", selector);

    /// <summary>Puts the response in another way, with modifiers (HX-Reswap).</summary>
    public static HttpResponse HxReswap(this HttpResponse response, string swap) => Set(response, "HX-Reswap", swap);

    /// <summary>Puts the response in another way (HX-Reswap).</summary>
    public static HttpResponse HxReswap(this HttpResponse response, HxSwap swap) => Set(response, "HX-Reswap", swap.ToString());

    /// <summary>Takes only part of the response, by CSS selector (HX-Reselect).</summary>
    public static HttpResponse HxReselect(this HttpResponse response, string selector) => Set(response, "HX-Reselect", selector);

    /// <summary>Fires an event in the browser (HX-Trigger). Several: "a, b", or call it again. With data: JSON, all in one call.</summary>
    public static HttpResponse HxTrigger(this HttpResponse response, string events) => Add(response, "HX-Trigger", events);

    /// <summary>Fires an event after the swap (HX-Trigger-After-Swap). htmx 2.</summary>
    public static HttpResponse HxTriggerAfterSwap(this HttpResponse response, string events) => Add(response, "HX-Trigger-After-Swap", events);

    /// <summary>Fires an event after the settle step (HX-Trigger-After-Settle). htmx 2.</summary>
    public static HttpResponse HxTriggerAfterSettle(this HttpResponse response, string events) => Add(response, "HX-Trigger-After-Settle", events);

    private static HttpResponse Add(HttpResponse response, string name, string events)
    {
        var before = response.Headers[name].ToString();
        if (before.Length == 0)
            return Set(response, name, events);
        if (before.StartsWith('{') || events.StartsWith('{'))
            throw new InvalidOperationException($"{name} already has \"{before}\". JSON can't be added to other events, so give them all in one call.");
        return Set(response, name, before + ", " + events);
    }

    // A header can only have ASCII. In a URL, the other characters are percent-encoded, as browsers do.
    private static string Ascii(string url)
    {
        if (System.Text.Ascii.IsValid(url))
            return url;
        var ascii = new StringBuilder(url.Length + 16);
        foreach (var rune in url.EnumerateRunes())
            ascii.Append(rune.IsAscii ? rune.ToString() : Uri.EscapeDataString(rune.ToString()));
        return ascii.ToString();
    }

    private static HttpResponse Set(HttpResponse response, string name, string value)
    {
        response.Headers[name] = value;
        return response;
    }
}
