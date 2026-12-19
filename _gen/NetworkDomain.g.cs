#nullable enable
#pragma warning disable CS0612
using global::System.Text.Json.Serialization;
using global::OpenQA.Selenium.BiDi;

namespace Selenium.WebDriver.BiDi.Cdp.Network;

/// <summary>
/// Network domain allows tracking network activities of the page. It exposes information about http,
/// file, data and other requests and responses, their headers, bodies, timing, etc.
/// </summary>
public interface INetwork
{
    /// <summary>
    /// Tells whether clearing browser cache is supported.
    /// </summary>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="CanClearBrowserCacheResult"/>.
    /// </returns>
    [global::System.Obsolete]
    Task<CanClearBrowserCacheResult> CanClearBrowserCacheAsync(string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tells whether clearing browser cookies is supported.
    /// </summary>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="CanClearBrowserCookiesResult"/>.
    /// </returns>
    [global::System.Obsolete]
    Task<CanClearBrowserCookiesResult> CanClearBrowserCookiesAsync(string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tells whether emulation of network conditions is supported.
    /// </summary>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="CanEmulateNetworkConditionsResult"/>.
    /// </returns>
    [global::System.Obsolete]
    Task<CanEmulateNetworkConditionsResult> CanEmulateNetworkConditionsAsync(string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears browser cache.
    /// </summary>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="ClearBrowserCacheResult"/>.
    /// </returns>
    Task<ClearBrowserCacheResult> ClearBrowserCacheAsync(string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears browser cookies.
    /// </summary>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="ClearBrowserCookiesResult"/>.
    /// </returns>
    Task<ClearBrowserCookiesResult> ClearBrowserCookiesAsync(string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes browser cookies with matching name and url or domain/path/partitionKey pair.
    /// </summary>
    /// <param name="name">
    /// Name of the cookies to remove.
    /// </param>
    /// <param name="url">
    /// If specified, deletes all the cookies with the given name where domain and path match
    /// provided URL.
    /// </param>
    /// <param name="domain">
    /// If specified, deletes only cookies with the exact domain.
    /// </param>
    /// <param name="path">
    /// If specified, deletes only cookies with the exact path.
    /// </param>
    /// <param name="partitionKey">
    /// If specified, deletes only cookies with the the given name and partitionKey where
    /// all partition key attributes match the cookie partition key attribute.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="DeleteCookiesResult"/>.
    /// </returns>
    Task<DeleteCookiesResult> DeleteCookiesAsync(string name, string? url = null, string? domain = null, string? path = null, CookiePartitionKey? partitionKey = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Disables network tracking, prevents network events from being sent to the client.
    /// </summary>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="DisableResult"/>.
    /// </returns>
    Task<DisableResult> DisableAsync(string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates emulation of network conditions. This command is deprecated in favor of the emulateNetworkConditionsByRule
    /// and overrideNetworkState commands, which can be used together to the same effect.
    /// </summary>
    /// <param name="offline">
    /// True to emulate internet disconnection.
    /// </param>
    /// <param name="latency">
    /// Minimum latency from request sent to response headers received (ms).
    /// </param>
    /// <param name="downloadThroughput">
    /// Maximal aggregated download throughput (bytes/sec). -1 disables download throttling.
    /// </param>
    /// <param name="uploadThroughput">
    /// Maximal aggregated upload throughput (bytes/sec).  -1 disables upload throttling.
    /// </param>
    /// <param name="connectionType">
    /// Connection type if known.
    /// </param>
    /// <param name="packetLoss">
    /// WebRTC packet loss (percent, 0-100). 0 disables packet loss emulation, 100 drops all the packets.
    /// </param>
    /// <param name="packetQueueLength">
    /// WebRTC packet queue length (packet). 0 removes any queue length limitations.
    /// </param>
    /// <param name="packetReordering">
    /// WebRTC packetReordering feature.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="EmulateNetworkConditionsResult"/>.
    /// </returns>
    [global::System.Obsolete]
    Task<EmulateNetworkConditionsResult> EmulateNetworkConditionsAsync(bool offline, double latency, double downloadThroughput, double uploadThroughput, ConnectionType? connectionType = null, double? packetLoss = null, long? packetQueueLength = null, bool? packetReordering = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Activates emulation of network conditions for individual requests using URL match patterns. Unlike the deprecated
    /// Network.emulateNetworkConditions this method does not affect <b>navigator</b> state. Use Network.overrideNetworkState to
    /// explicitly modify <b>navigator</b> behavior.
    /// </summary>
    /// <param name="matchedNetworkConditions">
    /// Configure conditions for matching requests. If multiple entries match a request, the first entry wins.  Global
    /// conditions can be configured by leaving the urlPattern for the conditions empty. These global conditions are
    /// also applied for throttling of p2p connections.
    /// </param>
    /// <param name="offline">
    /// True to emulate internet disconnection. Deprecated, use the offline property in matchedNetworkConditions
    /// or emulateOfflineServiceWorker instead.
    /// </param>
    /// <param name="emulateOfflineServiceWorker">
    /// True to emulate offline service worker.
    /// </param>
    /// <param name="blockP2P">
    /// True to block P2P/WebRTC traffic (e.g. ICE/STUN/TURN).
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="EmulateNetworkConditionsByRuleResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<EmulateNetworkConditionsByRuleResult> EmulateNetworkConditionsByRuleAsync(ImmutableArray<NetworkConditions> matchedNetworkConditions, bool? offline = null, bool? emulateOfflineServiceWorker = null, bool? blockP2P = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Override the state of navigator.onLine and navigator.connection.
    /// </summary>
    /// <param name="offline">
    /// True to emulate internet disconnection.
    /// </param>
    /// <param name="latency">
    /// Minimum latency from request sent to response headers received (ms).
    /// </param>
    /// <param name="downloadThroughput">
    /// Maximal aggregated download throughput (bytes/sec). -1 disables download throttling.
    /// </param>
    /// <param name="uploadThroughput">
    /// Maximal aggregated upload throughput (bytes/sec).  -1 disables upload throttling.
    /// </param>
    /// <param name="connectionType">
    /// Connection type if known.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="OverrideNetworkStateResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<OverrideNetworkStateResult> OverrideNetworkStateAsync(bool offline, double latency, double downloadThroughput, double uploadThroughput, ConnectionType? connectionType = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Enables network tracking, network events will now be delivered to the client.
    /// </summary>
    /// <param name="maxTotalBufferSize">
    /// Buffer size in bytes to use when preserving network payloads (XHRs, etc).
    /// This is the maximum number of bytes that will be collected by this
    /// DevTools session.
    /// </param>
    /// <param name="maxResourceBufferSize">
    /// Per-resource buffer size in bytes to use when preserving network payloads (XHRs, etc).
    /// </param>
    /// <param name="maxPostDataSize">
    /// Longest post body size (in bytes) that would be included in requestWillBeSent notification
    /// </param>
    /// <param name="reportDirectSocketTraffic">
    /// Whether DirectSocket chunk send/receive events should be reported.
    /// </param>
    /// <param name="enableDurableMessages">
    /// Enable storing response bodies outside of renderer, so that these survive
    /// a cross-process navigation. Requires maxTotalBufferSize to be set.
    /// Currently defaults to false. This field is being deprecated in favor of the dedicated
    /// configureDurableMessages command, due to the possibility of deadlocks when awaiting
    /// Network.enable before issuing Runtime.runIfWaitingForDebugger.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="EnableResult"/>.
    /// </returns>
    Task<EnableResult> EnableAsync(long? maxTotalBufferSize = null, long? maxResourceBufferSize = null, long? maxPostDataSize = null, bool? reportDirectSocketTraffic = null, bool? enableDurableMessages = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Configures storing response bodies outside of renderer, so that these survive
    /// a cross-process navigation.
    /// If maxTotalBufferSize is not set, durable messages are disabled.
    /// </summary>
    /// <param name="maxTotalBufferSize">
    /// Buffer size in bytes to use when preserving network payloads (XHRs, etc).
    /// </param>
    /// <param name="maxResourceBufferSize">
    /// Per-resource buffer size in bytes to use when preserving network payloads (XHRs, etc).
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="ConfigureDurableMessagesResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<ConfigureDurableMessagesResult> ConfigureDurableMessagesAsync(long? maxTotalBufferSize = null, long? maxResourceBufferSize = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all browser cookies. Depending on the backend support, will return detailed cookie
    /// information in the <b>cookies</b> field.
    /// Deprecated. Use Storage.getCookies instead.
    /// </summary>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="GetAllCookiesResult"/>.
    /// </returns>
    [global::System.Obsolete]
    Task<GetAllCookiesResult> GetAllCookiesAsync(string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the DER-encoded certificate.
    /// </summary>
    /// <param name="origin">
    /// Origin to get certificate for.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="GetCertificateResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<GetCertificateResult> GetCertificateAsync(string origin, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all browser cookies for the current URL. Depending on the backend support, will return
    /// detailed cookie information in the <b>cookies</b> field.
    /// </summary>
    /// <param name="urls">
    /// The list of URLs for which applicable cookies will be fetched.
    /// If not specified, it's assumed to be set to the list containing
    /// the URLs of the page and all of its subframes.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="GetCookiesResult"/>.
    /// </returns>
    Task<GetCookiesResult> GetCookiesAsync(ImmutableArray<string>? urls = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns content served for the given request.
    /// </summary>
    /// <param name="requestId">
    /// Identifier of the network request to get content for.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="GetResponseBodyResult"/>.
    /// </returns>
    Task<GetResponseBodyResult> GetResponseBodyAsync(RequestId requestId, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns post data sent with the request. Returns an error when no data was sent with the request.
    /// </summary>
    /// <param name="requestId">
    /// Identifier of the network request to get content for.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="GetRequestPostDataResult"/>.
    /// </returns>
    Task<GetRequestPostDataResult> GetRequestPostDataAsync(RequestId requestId, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// This method sends a new XMLHttpRequest which is identical to the original one. The following
    /// parameters should be identical: method, url, async, request body, extra headers, withCredentials
    /// attribute, user, password.
    /// </summary>
    /// <param name="requestId">
    /// Identifier of XHR to replay.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="ReplayXHRResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<ReplayXHRResult> ReplayXHRAsync(RequestId requestId, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for given string in response content.
    /// </summary>
    /// <param name="requestId">
    /// Identifier of the network response to search.
    /// </param>
    /// <param name="query">
    /// String to search for.
    /// </param>
    /// <param name="caseSensitive">
    /// If true, search is case sensitive.
    /// </param>
    /// <param name="isRegex">
    /// If true, treats string parameter as regex.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SearchInResponseBodyResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<SearchInResponseBodyResult> SearchInResponseBodyAsync(RequestId requestId, string query, bool? caseSensitive = null, bool? isRegex = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Blocks URLs from loading.
    /// </summary>
    /// <param name="urlPatterns">
    /// Patterns to match in the order in which they are given. These patterns
    /// also take precedence over any wildcard patterns defined in <b>urls</b>.
    /// </param>
    /// <param name="urls">
    /// URL patterns to block. Wildcards ('*') are allowed.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetBlockedURLsResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<SetBlockedURLsResult> SetBlockedURLsAsync(ImmutableArray<BlockPattern>? urlPatterns = null, ImmutableArray<string>? urls = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Toggles ignoring of service worker for each request.
    /// </summary>
    /// <param name="bypass">
    /// Bypass service worker and load from network.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetBypassServiceWorkerResult"/>.
    /// </returns>
    Task<SetBypassServiceWorkerResult> SetBypassServiceWorkerAsync(bool bypass, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Toggles ignoring cache for each request. If <b>true</b>, cache will not be used.
    /// </summary>
    /// <param name="cacheDisabled">
    /// Cache disabled state.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetCacheDisabledResult"/>.
    /// </returns>
    Task<SetCacheDisabledResult> SetCacheDisabledAsync(bool cacheDisabled, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets a cookie with the given cookie data; may overwrite equivalent cookies if they exist.
    /// </summary>
    /// <param name="name">
    /// Cookie name.
    /// </param>
    /// <param name="value">
    /// Cookie value.
    /// </param>
    /// <param name="url">
    /// The request-URI to associate with the setting of the cookie. This value can affect the
    /// default domain, path, source port, and source scheme values of the created cookie.
    /// </param>
    /// <param name="domain">
    /// Cookie domain.
    /// </param>
    /// <param name="path">
    /// Cookie path.
    /// </param>
    /// <param name="secure">
    /// True if cookie is secure.
    /// </param>
    /// <param name="httpOnly">
    /// True if cookie is http-only.
    /// </param>
    /// <param name="sameSite">
    /// Cookie SameSite type.
    /// </param>
    /// <param name="expires">
    /// Cookie expiration date, session cookie if not set
    /// </param>
    /// <param name="priority">
    /// Cookie Priority type.
    /// </param>
    /// <param name="sourceScheme">
    /// Cookie source scheme type.
    /// </param>
    /// <param name="sourcePort">
    /// Cookie source port. Valid values are {-1, [1, 65535]}, -1 indicates an unspecified port.
    /// An unspecified port value allows protocol clients to emulate legacy cookie scope for the port.
    /// This is a temporary ability and it will be removed in the future.
    /// </param>
    /// <param name="partitionKey">
    /// Cookie partition key. If not set, the cookie will be set as not partitioned.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetCookieResult"/>.
    /// </returns>
    Task<SetCookieResult> SetCookieAsync(string name, string value, string? url = null, string? domain = null, string? path = null, bool? secure = null, bool? httpOnly = null, CookieSameSite? sameSite = null, TimeSinceEpoch? expires = null, CookiePriority? priority = null, CookieSourceScheme? sourceScheme = null, long? sourcePort = null, CookiePartitionKey? partitionKey = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets given cookies.
    /// </summary>
    /// <param name="cookies">
    /// Cookies to be set.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetCookiesResult"/>.
    /// </returns>
    Task<SetCookiesResult> SetCookiesAsync(ImmutableArray<CookieParam> cookies, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Specifies whether to always send extra HTTP headers with the requests from this page.
    /// </summary>
    /// <param name="headers">
    /// Map with extra HTTP headers.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetExtraHTTPHeadersResult"/>.
    /// </returns>
    Task<SetExtraHTTPHeadersResult> SetExtraHTTPHeadersAsync(global::System.Collections.Generic.IReadOnlyDictionary<string, string> headers, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Specifies whether to attach a page script stack id in requests
    /// </summary>
    /// <param name="enabled">
    /// Whether to attach a page script stack for debugging purpose.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetAttachDebugStackResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<SetAttachDebugStackResult> SetAttachDebugStackAsync(bool enabled, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Allows overriding user agent with the given string.
    /// </summary>
    /// <param name="userAgent">
    /// User agent to use.
    /// </param>
    /// <param name="acceptLanguage">
    /// Browser language to emulate.
    /// </param>
    /// <param name="platform">
    /// The platform navigator.platform should return.
    /// </param>
    /// <param name="userAgentMetadata">
    /// To be sent in Sec-CH-UA-* headers and returned in navigator.userAgentData
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetUserAgentOverrideResult"/>.
    /// </returns>
    Task<SetUserAgentOverrideResult> SetUserAgentOverrideAsync(string userAgent, string? acceptLanguage = null, string? platform = null, Emulation.UserAgentMetadata? userAgentMetadata = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Enables streaming of the response for the given requestId.
    /// If enabled, the dataReceived event contains the data that was received during streaming.
    /// </summary>
    /// <param name="requestId">
    /// Identifier of the request to stream.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="StreamResourceContentResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<StreamResourceContentResult> StreamResourceContentAsync(RequestId requestId, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns information about the COEP/COOP isolation status.
    /// </summary>
    /// <param name="frameId">
    /// If no frameId is provided, the status of the target is provided.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="GetSecurityIsolationStatusResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<GetSecurityIsolationStatusResult> GetSecurityIsolationStatusAsync(Page.FrameId? frameId = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Enables tracking for the Reporting API, events generated by the Reporting API will now be delivered to the client.
    /// Enabling triggers 'reportingApiReportAdded' for all existing reports.
    /// </summary>
    /// <param name="enable">
    /// Whether to enable or disable events for the Reporting API
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="EnableReportingApiResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<EnableReportingApiResult> EnableReportingApiAsync(bool enable, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets up tracking device bound sessions and fetching of initial set of sessions.
    /// </summary>
    /// <param name="enable">
    /// Whether to enable or disable events.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="EnableDeviceBoundSessionsResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<EnableDeviceBoundSessionsResult> EnableDeviceBoundSessionsAsync(bool enable, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a device bound session.
    /// </summary>
    /// <param name="key">
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="DeleteDeviceBoundSessionResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<DeleteDeviceBoundSessionResult> DeleteDeviceBoundSessionAsync(DeviceBoundSessionKey key, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches the schemeful site for a specific origin.
    /// </summary>
    /// <param name="origin">
    /// The URL origin.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="FetchSchemefulSiteResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<FetchSchemefulSiteResult> FetchSchemefulSiteAsync(string origin, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches the resource and returns the content.
    /// </summary>
    /// <param name="url">
    /// URL of the resource to get content for.
    /// </param>
    /// <param name="options">
    /// Options for the request.
    /// </param>
    /// <param name="frameId">
    /// Frame id to get the resource for. Mandatory for frame targets, and
    /// should be omitted for worker targets.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="LoadNetworkResourceResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<LoadNetworkResourceResult> LoadNetworkResourceAsync(string url, LoadNetworkResourceOptions options, Page.FrameId? frameId = null, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets Controls for third-party cookie access
    /// Page reload is required before the new cookie behavior will be observed
    /// </summary>
    /// <param name="enableThirdPartyCookieRestriction">
    /// Whether 3pc restriction is enabled.
    /// </param>
    /// <param name="session">
    /// Optional CDP session override.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to cancel the asynchronous operation.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="SetCookieControlsResult"/>.
    /// </returns>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    Task<SetCookieControlsResult> SetCookieControlsAsync(bool enableThirdPartyCookieRestriction, string? session = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fired when data chunk was received over the network.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DataReceivedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>DataLength</b> - Data chunk length.</description></item>
    /// <item><description><b>EncodedDataLength</b> - Actual bytes received (might be less than dataLength for compressed encodings).</description></item>
    /// <item><description><b>Data</b> - Data that was received. (Encoded as a base64 string when passed over JSON)</description></item>
    /// </list>
    /// </remarks>
    IEventSource<DataReceivedEventArgs> DataReceived { get; }

    /// <summary>
    /// Fired when EventSource message is received.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="EventSourceMessageReceivedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>EventName</b> - Message type.</description></item>
    /// <item><description><b>EventId</b> - Message identifier.</description></item>
    /// <item><description><b>Data</b> - Message content.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<EventSourceMessageReceivedEventArgs> EventSourceMessageReceived { get; }

    /// <summary>
    /// Fired when HTTP request has failed to load.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="LoadingFailedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>Type</b> - Resource type.</description></item>
    /// <item><description><b>ErrorText</b> - Error message. List of network errors: https://cs.chromium.org/chromium/src/net/base/net_error_list.h</description></item>
    /// <item><description><b>Canceled</b> - True if loading was canceled.</description></item>
    /// <item><description><b>BlockedReason</b> - The reason why loading was blocked, if any.</description></item>
    /// <item><description><b>CorsErrorStatus</b> - The reason why loading was blocked by CORS, if any.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<LoadingFailedEventArgs> LoadingFailed { get; }

    /// <summary>
    /// Fired when HTTP request has finished loading.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="LoadingFinishedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>EncodedDataLength</b> - Total number of bytes received for this request.</description></item>
    /// <item><description><b>EncodedBodyLength</b> - Size of the response body before removing content encodings. Includes cached bodies, but excludes headers and transfer framing.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<LoadingFinishedEventArgs> LoadingFinished { get; }

    /// <summary>
    /// Fired if request ended up loading from cache.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="RequestServedFromCacheEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<RequestServedFromCacheEventArgs> RequestServedFromCache { get; }

    /// <summary>
    /// Fired when page is about to send HTTP request.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="RequestWillBeSentEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>LoaderId</b> - Loader identifier. Empty string if the request is fetched from worker.</description></item>
    /// <item><description><b>DocumentURL</b> - URL of the document this request is loaded for.</description></item>
    /// <item><description><b>Request</b> - Request data.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>WallTime</b> - Timestamp.</description></item>
    /// <item><description><b>Initiator</b> - Request initiator.</description></item>
    /// <item><description><b>RedirectHasExtraInfo</b> - In the case that redirectResponse is populated, this flag indicates whether requestWillBeSentExtraInfo and responseReceivedExtraInfo events will be or were emitted for the request which was just redirected.</description></item>
    /// <item><description><b>RedirectResponse</b> - Redirect response data.</description></item>
    /// <item><description><b>Type</b> - Type of this resource.</description></item>
    /// <item><description><b>FrameId</b> - Frame identifier.</description></item>
    /// <item><description><b>HasUserGesture</b> - Whether the request is initiated by a user gesture. Defaults to false.</description></item>
    /// <item><description><b>RenderBlockingBehavior</b> - The render-blocking behavior of the request.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<RequestWillBeSentEventArgs> RequestWillBeSent { get; }

    /// <summary>
    /// Fired when resource loading priority is changed
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="ResourceChangedPriorityEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>NewPriority</b> - New priority</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<ResourceChangedPriorityEventArgs> ResourceChangedPriority { get; }

    /// <summary>
    /// Fired when a signed exchange was received over the network
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="SignedExchangeReceivedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Info</b> - Information about the signed exchange response.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<SignedExchangeReceivedEventArgs> SignedExchangeReceived { get; }

    /// <summary>
    /// Fired when HTTP response is available.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="ResponseReceivedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>LoaderId</b> - Loader identifier. Empty string if the request is fetched from worker.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>Type</b> - Resource type.</description></item>
    /// <item><description><b>Response</b> - Response data.</description></item>
    /// <item><description><b>HasExtraInfo</b> - Indicates whether requestWillBeSentExtraInfo and responseReceivedExtraInfo events will be or were emitted for this request.</description></item>
    /// <item><description><b>FrameId</b> - Frame identifier.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<ResponseReceivedEventArgs> ResponseReceived { get; }

    /// <summary>
    /// Fired when WebSocket is closed.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebSocketClosedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebSocketClosedEventArgs> WebSocketClosed { get; }

    /// <summary>
    /// Fired upon WebSocket creation.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebSocketCreatedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Url</b> - WebSocket request URL.</description></item>
    /// <item><description><b>Initiator</b> - Request initiator.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebSocketCreatedEventArgs> WebSocketCreated { get; }

    /// <summary>
    /// Fired when WebSocket message error occurs.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebSocketFrameErrorEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>ErrorMessage</b> - WebSocket error message.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebSocketFrameErrorEventArgs> WebSocketFrameError { get; }

    /// <summary>
    /// Fired when WebSocket message is received.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebSocketFrameReceivedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>Response</b> - WebSocket response data.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebSocketFrameReceivedEventArgs> WebSocketFrameReceived { get; }

    /// <summary>
    /// Fired when WebSocket message is sent.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebSocketFrameSentEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>Response</b> - WebSocket response data.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebSocketFrameSentEventArgs> WebSocketFrameSent { get; }

    /// <summary>
    /// Fired when WebSocket handshake response becomes available.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebSocketHandshakeResponseReceivedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>Response</b> - WebSocket response data.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebSocketHandshakeResponseReceivedEventArgs> WebSocketHandshakeResponseReceived { get; }

    /// <summary>
    /// Fired when WebSocket is about to initiate handshake.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebSocketWillSendHandshakeRequestEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>WallTime</b> - UTC Timestamp.</description></item>
    /// <item><description><b>Request</b> - WebSocket request data.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebSocketWillSendHandshakeRequestEventArgs> WebSocketWillSendHandshakeRequest { get; }

    /// <summary>
    /// Fired upon WebTransport creation.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebTransportCreatedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>TransportId</b> - WebTransport identifier.</description></item>
    /// <item><description><b>Url</b> - WebTransport request URL.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// <item><description><b>Initiator</b> - Request initiator.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebTransportCreatedEventArgs> WebTransportCreated { get; }

    /// <summary>
    /// Fired when WebTransport handshake is finished.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebTransportConnectionEstablishedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>TransportId</b> - WebTransport identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebTransportConnectionEstablishedEventArgs> WebTransportConnectionEstablished { get; }

    /// <summary>
    /// Fired when WebTransport is disposed.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="WebTransportClosedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>TransportId</b> - WebTransport identifier.</description></item>
    /// <item><description><b>Timestamp</b> - Timestamp.</description></item>
    /// </list>
    /// </remarks>
    IEventSource<WebTransportClosedEventArgs> WebTransportClosed { get; }

    /// <summary>
    /// Fired upon direct_socket.TCPSocket creation.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectTCPSocketCreatedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>RemoteAddr</b></description></item>
    /// <item><description><b>RemotePort</b> - Unsigned int 16.</description></item>
    /// <item><description><b>Options</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// <item><description><b>Initiator</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectTCPSocketCreatedEventArgs> DirectTCPSocketCreated { get; }

    /// <summary>
    /// Fired when direct_socket.TCPSocket connection is opened.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectTCPSocketOpenedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>RemoteAddr</b></description></item>
    /// <item><description><b>RemotePort</b> - Expected to be unsigned integer.</description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// <item><description><b>LocalAddr</b></description></item>
    /// <item><description><b>LocalPort</b> - Expected to be unsigned integer.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectTCPSocketOpenedEventArgs> DirectTCPSocketOpened { get; }

    /// <summary>
    /// Fired when direct_socket.TCPSocket is aborted.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectTCPSocketAbortedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>ErrorMessage</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectTCPSocketAbortedEventArgs> DirectTCPSocketAborted { get; }

    /// <summary>
    /// Fired when direct_socket.TCPSocket is closed.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectTCPSocketClosedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectTCPSocketClosedEventArgs> DirectTCPSocketClosed { get; }

    /// <summary>
    /// Fired when data is sent to tcp direct socket stream.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectTCPSocketChunkSentEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>Data</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectTCPSocketChunkSentEventArgs> DirectTCPSocketChunkSent { get; }

    /// <summary>
    /// Fired when data is received from tcp direct socket stream.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectTCPSocketChunkReceivedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>Data</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectTCPSocketChunkReceivedEventArgs> DirectTCPSocketChunkReceived { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectUDPSocketJoinedMulticastGroupEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>IPAddress</b> - Multicast group address.</description></item>
    /// <item><description><b>SourceAddress</b> - Source address of a source-specific multicast (SSM) membership. Absent for any-source multicast (ASM) memberships.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectUDPSocketJoinedMulticastGroupEventArgs> DirectUDPSocketJoinedMulticastGroup { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectUDPSocketLeftMulticastGroupEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>IPAddress</b> - Multicast group address.</description></item>
    /// <item><description><b>SourceAddress</b> - Source address of a source-specific multicast (SSM) membership. Absent for any-source multicast (ASM) memberships.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectUDPSocketLeftMulticastGroupEventArgs> DirectUDPSocketLeftMulticastGroup { get; }

    /// <summary>
    /// Fired upon direct_socket.UDPSocket creation.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectUDPSocketCreatedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>Options</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// <item><description><b>Initiator</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectUDPSocketCreatedEventArgs> DirectUDPSocketCreated { get; }

    /// <summary>
    /// Fired when direct_socket.UDPSocket connection is opened.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectUDPSocketOpenedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>LocalAddr</b></description></item>
    /// <item><description><b>LocalPort</b> - Expected to be unsigned integer.</description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// <item><description><b>RemoteAddr</b></description></item>
    /// <item><description><b>RemotePort</b> - Expected to be unsigned integer.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectUDPSocketOpenedEventArgs> DirectUDPSocketOpened { get; }

    /// <summary>
    /// Fired when direct_socket.UDPSocket is aborted.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectUDPSocketAbortedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>ErrorMessage</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectUDPSocketAbortedEventArgs> DirectUDPSocketAborted { get; }

    /// <summary>
    /// Fired when direct_socket.UDPSocket is closed.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectUDPSocketClosedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectUDPSocketClosedEventArgs> DirectUDPSocketClosed { get; }

    /// <summary>
    /// Fired when message is sent to udp direct socket stream.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectUDPSocketChunkSentEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>Message</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectUDPSocketChunkSentEventArgs> DirectUDPSocketChunkSent { get; }

    /// <summary>
    /// Fired when message is received from udp direct socket stream.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DirectUDPSocketChunkReceivedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Identifier</b></description></item>
    /// <item><description><b>Message</b></description></item>
    /// <item><description><b>Timestamp</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DirectUDPSocketChunkReceivedEventArgs> DirectUDPSocketChunkReceived { get; }

    /// <summary>
    /// Fired when additional information about a requestWillBeSent event is available from the
    /// network stack. Not every requestWillBeSent event will have an additional
    /// requestWillBeSentExtraInfo fired for it, and there is no guarantee whether requestWillBeSent
    /// or requestWillBeSentExtraInfo will be fired first for the same request.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="RequestWillBeSentExtraInfoEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier. Used to match this information to an existing requestWillBeSent event.</description></item>
    /// <item><description><b>AssociatedCookies</b> - A list of cookies potentially associated to the requested URL. This includes both cookies sent with the request and the ones not sent; the latter are distinguished by having blockedReasons field set.</description></item>
    /// <item><description><b>Headers</b> - Raw request headers as they will be sent over the wire.</description></item>
    /// <item><description><b>ConnectTiming</b> - Connection timing information for the request.</description></item>
    /// <item><description><b>DeviceBoundSessionUsages</b> - How the request site's device bound sessions were used during this request.</description></item>
    /// <item><description><b>ClientSecurityState</b> - The client security state set for the request.</description></item>
    /// <item><description><b>SiteHasCookieInOtherPartition</b> - Whether the site has partitioned cookies stored in a partition different than the current one.</description></item>
    /// <item><description><b>AppliedNetworkConditionsId</b> - The network conditions id if this request was affected by network conditions configured via emulateNetworkConditionsByRule.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<RequestWillBeSentExtraInfoEventArgs> RequestWillBeSentExtraInfo { get; }

    /// <summary>
    /// Fired when additional information about a responseReceived event is available from the network
    /// stack. Not every responseReceived event will have an additional responseReceivedExtraInfo for
    /// it, and responseReceivedExtraInfo may be fired before or after responseReceived.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="ResponseReceivedExtraInfoEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier. Used to match this information to another responseReceived event.</description></item>
    /// <item><description><b>BlockedCookies</b> - A list of cookies which were not stored from the response along with the corresponding reasons for blocking. The cookies here may not be valid due to syntax errors, which are represented by the invalid cookie line string instead of a proper cookie.</description></item>
    /// <item><description><b>Headers</b> - Raw response headers as they were received over the wire. Duplicate headers in the response are represented as a single key with their values concatentated using <b>\n</b> as the separator. See also <b>headersText</b> that contains verbatim text for HTTP/1.*.</description></item>
    /// <item><description><b>ResourceIPAddressSpace</b> - The IP address space of the resource. The address space can only be determined once the transport established the connection, so we can't send it in <b>requestWillBeSentExtraInfo</b>.</description></item>
    /// <item><description><b>StatusCode</b> - The status code of the response. This is useful in cases the request failed and no responseReceived event is triggered, which is the case for, e.g., CORS errors. This is also the correct status code for cached requests, where the status in responseReceived is a 200 and this will be 304.</description></item>
    /// <item><description><b>HeadersText</b> - Raw response header text as it was received over the wire. The raw text may not always be available, such as in the case of HTTP/2 or QUIC.</description></item>
    /// <item><description><b>CookiePartitionKey</b> - The cookie partition key that will be used to store partitioned cookies set in this response. Only sent when partitioned cookies are enabled.</description></item>
    /// <item><description><b>CookiePartitionKeyOpaque</b> - True if partitioned cookies are enabled, but the partition key is not serializable to string.</description></item>
    /// <item><description><b>ExemptedCookies</b> - A list of cookies which should have been blocked by 3PCD but are exempted and stored from the response with the corresponding reason.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<ResponseReceivedExtraInfoEventArgs> ResponseReceivedExtraInfo { get; }

    /// <summary>
    /// Fired when 103 Early Hints headers is received in addition to the common response.
    /// Not every responseReceived event will have an responseReceivedEarlyHints fired.
    /// Only one responseReceivedEarlyHints may be fired for eached responseReceived event.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="ResponseReceivedEarlyHintsEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>RequestId</b> - Request identifier. Used to match this information to another responseReceived event.</description></item>
    /// <item><description><b>Headers</b> - Raw response headers as they were received over the wire. Duplicate headers in the response are represented as a single key with their values concatentated using <b>\n</b> as the separator. See also <b>headersText</b> that contains verbatim text for HTTP/1.*.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<ResponseReceivedEarlyHintsEventArgs> ResponseReceivedEarlyHints { get; }

    /// <summary>
    /// Fired exactly once for each Trust Token operation. Depending on
    /// the type of the operation and whether the operation succeeded or
    /// failed, the event is fired before the corresponding request was sent
    /// or after the response was received.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="TrustTokenOperationDoneEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Status</b> - Detailed success or error status of the operation. 'AlreadyExists' also signifies a successful operation, as the result of the operation already exists und thus, the operation was abort preemptively (e.g. a cache hit).</description></item>
    /// <item><description><b>Type</b></description></item>
    /// <item><description><b>RequestId</b></description></item>
    /// <item><description><b>TopLevelOrigin</b> - Top level origin. The context in which the operation was attempted.</description></item>
    /// <item><description><b>IssuerOrigin</b> - Origin of the issuer in case of a "Issuance" or "Redemption" operation.</description></item>
    /// <item><description><b>IssuedTokenCount</b> - The number of obtained Trust Tokens on a successful "Issuance" operation.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<TrustTokenOperationDoneEventArgs> TrustTokenOperationDone { get; }

    /// <summary>
    /// Fired once security policy has been updated.
    /// </summary>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<PolicyUpdatedEventArgs> PolicyUpdated { get; }

    /// <summary>
    /// Is sent whenever a new report is added.
    /// And after 'enableReportingApi' for all existing reports.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="ReportingApiReportAddedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Report</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<ReportingApiReportAddedEventArgs> ReportingApiReportAdded { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="ReportingApiReportUpdatedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Report</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<ReportingApiReportUpdatedEventArgs> ReportingApiReportUpdated { get; }

    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="ReportingApiEndpointsChangedForOriginEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Origin</b> - Origin of the document(s) which configured the endpoints.</description></item>
    /// <item><description><b>Endpoints</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<ReportingApiEndpointsChangedForOriginEventArgs> ReportingApiEndpointsChangedForOrigin { get; }

    /// <summary>
    /// Triggered when the initial set of device bound sessions is added.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DeviceBoundSessionsAddedEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>Sessions</b> - The device bound sessions.</description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DeviceBoundSessionsAddedEventArgs> DeviceBoundSessionsAdded { get; }

    /// <summary>
    /// Triggered when a device bound session event occurs.
    /// </summary>
    /// <remarks>
    /// Event args (<see cref="DeviceBoundSessionEventOccurredEventArgs"/>):
    /// <list type="bullet">
    /// <item><description><b>EventId</b> - A unique identifier for this session event.</description></item>
    /// <item><description><b>Site</b> - The site this session event is associated with.</description></item>
    /// <item><description><b>Succeeded</b> - Whether this event was considered successful.</description></item>
    /// <item><description><b>SessionId</b> - The session ID this event is associated with. May not be populated for failed events.</description></item>
    /// <item><description><b>CreationEventDetails</b> - The below are the different session event type details. Exactly one is populated.</description></item>
    /// <item><description><b>RefreshEventDetails</b></description></item>
    /// <item><description><b>TerminationEventDetails</b></description></item>
    /// <item><description><b>ChallengeEventDetails</b></description></item>
    /// </list>
    /// </remarks>
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    IEventSource<DeviceBoundSessionEventOccurredEventArgs> DeviceBoundSessionEventOccurred { get; }

}

internal sealed class NetworkDomain(CdpModule cdp) : global::Selenium.WebDriver.BiDi.Cdp.Domain(cdp), INetwork
{
    private static readonly NetworkJsonSerializerContext JsonContext = NetworkJsonSerializerContext.Default;

    [global::System.Obsolete]
    public async Task<CanClearBrowserCacheResult> CanClearBrowserCacheAsync(string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new CanClearBrowserCacheCommandParameters();
        return await ExecuteCommandAsync("Network.canClearBrowserCache", @params, JsonContext.CanClearBrowserCacheCommandParameters, JsonContext.CanClearBrowserCacheResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Obsolete]
    public async Task<CanClearBrowserCookiesResult> CanClearBrowserCookiesAsync(string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new CanClearBrowserCookiesCommandParameters();
        return await ExecuteCommandAsync("Network.canClearBrowserCookies", @params, JsonContext.CanClearBrowserCookiesCommandParameters, JsonContext.CanClearBrowserCookiesResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Obsolete]
    public async Task<CanEmulateNetworkConditionsResult> CanEmulateNetworkConditionsAsync(string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new CanEmulateNetworkConditionsCommandParameters();
        return await ExecuteCommandAsync("Network.canEmulateNetworkConditions", @params, JsonContext.CanEmulateNetworkConditionsCommandParameters, JsonContext.CanEmulateNetworkConditionsResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<ClearBrowserCacheResult> ClearBrowserCacheAsync(string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new ClearBrowserCacheCommandParameters();
        return await ExecuteCommandAsync("Network.clearBrowserCache", @params, JsonContext.ClearBrowserCacheCommandParameters, JsonContext.ClearBrowserCacheResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<ClearBrowserCookiesResult> ClearBrowserCookiesAsync(string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new ClearBrowserCookiesCommandParameters();
        return await ExecuteCommandAsync("Network.clearBrowserCookies", @params, JsonContext.ClearBrowserCookiesCommandParameters, JsonContext.ClearBrowserCookiesResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<DeleteCookiesResult> DeleteCookiesAsync(string name, string? url = null, string? domain = null, string? path = null, CookiePartitionKey? partitionKey = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new DeleteCookiesCommandParameters(Name: name, Url: url, Domain: domain, Path: path, PartitionKey: partitionKey);
        return await ExecuteCommandAsync("Network.deleteCookies", @params, JsonContext.DeleteCookiesCommandParameters, JsonContext.DeleteCookiesResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<DisableResult> DisableAsync(string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new DisableCommandParameters();
        return await ExecuteCommandAsync("Network.disable", @params, JsonContext.DisableCommandParameters, JsonContext.DisableResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Obsolete]
    public async Task<EmulateNetworkConditionsResult> EmulateNetworkConditionsAsync(bool offline, double latency, double downloadThroughput, double uploadThroughput, ConnectionType? connectionType = null, double? packetLoss = null, long? packetQueueLength = null, bool? packetReordering = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new EmulateNetworkConditionsCommandParameters(Offline: offline, Latency: latency, DownloadThroughput: downloadThroughput, UploadThroughput: uploadThroughput, ConnectionType: connectionType, PacketLoss: packetLoss, PacketQueueLength: packetQueueLength, PacketReordering: packetReordering);
        return await ExecuteCommandAsync("Network.emulateNetworkConditions", @params, JsonContext.EmulateNetworkConditionsCommandParameters, JsonContext.EmulateNetworkConditionsResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<EmulateNetworkConditionsByRuleResult> EmulateNetworkConditionsByRuleAsync(ImmutableArray<NetworkConditions> matchedNetworkConditions, bool? offline = null, bool? emulateOfflineServiceWorker = null, bool? blockP2P = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new EmulateNetworkConditionsByRuleCommandParameters(Offline: offline, EmulateOfflineServiceWorker: emulateOfflineServiceWorker, MatchedNetworkConditions: matchedNetworkConditions, BlockP2P: blockP2P);
        return await ExecuteCommandAsync("Network.emulateNetworkConditionsByRule", @params, JsonContext.EmulateNetworkConditionsByRuleCommandParameters, JsonContext.EmulateNetworkConditionsByRuleResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<OverrideNetworkStateResult> OverrideNetworkStateAsync(bool offline, double latency, double downloadThroughput, double uploadThroughput, ConnectionType? connectionType = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new OverrideNetworkStateCommandParameters(Offline: offline, Latency: latency, DownloadThroughput: downloadThroughput, UploadThroughput: uploadThroughput, ConnectionType: connectionType);
        return await ExecuteCommandAsync("Network.overrideNetworkState", @params, JsonContext.OverrideNetworkStateCommandParameters, JsonContext.OverrideNetworkStateResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<EnableResult> EnableAsync(long? maxTotalBufferSize = null, long? maxResourceBufferSize = null, long? maxPostDataSize = null, bool? reportDirectSocketTraffic = null, bool? enableDurableMessages = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new EnableCommandParameters(MaxTotalBufferSize: maxTotalBufferSize, MaxResourceBufferSize: maxResourceBufferSize, MaxPostDataSize: maxPostDataSize, ReportDirectSocketTraffic: reportDirectSocketTraffic, EnableDurableMessages: enableDurableMessages);
        return await ExecuteCommandAsync("Network.enable", @params, JsonContext.EnableCommandParameters, JsonContext.EnableResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<ConfigureDurableMessagesResult> ConfigureDurableMessagesAsync(long? maxTotalBufferSize = null, long? maxResourceBufferSize = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new ConfigureDurableMessagesCommandParameters(MaxTotalBufferSize: maxTotalBufferSize, MaxResourceBufferSize: maxResourceBufferSize);
        return await ExecuteCommandAsync("Network.configureDurableMessages", @params, JsonContext.ConfigureDurableMessagesCommandParameters, JsonContext.ConfigureDurableMessagesResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Obsolete]
    public async Task<GetAllCookiesResult> GetAllCookiesAsync(string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new GetAllCookiesCommandParameters();
        return await ExecuteCommandAsync("Network.getAllCookies", @params, JsonContext.GetAllCookiesCommandParameters, JsonContext.GetAllCookiesResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<GetCertificateResult> GetCertificateAsync(string origin, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new GetCertificateCommandParameters(Origin: origin);
        return await ExecuteCommandAsync("Network.getCertificate", @params, JsonContext.GetCertificateCommandParameters, JsonContext.GetCertificateResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<GetCookiesResult> GetCookiesAsync(ImmutableArray<string>? urls = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new GetCookiesCommandParameters(Urls: urls);
        return await ExecuteCommandAsync("Network.getCookies", @params, JsonContext.GetCookiesCommandParameters, JsonContext.GetCookiesResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<GetResponseBodyResult> GetResponseBodyAsync(RequestId requestId, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new GetResponseBodyCommandParameters(RequestId: requestId);
        return await ExecuteCommandAsync("Network.getResponseBody", @params, JsonContext.GetResponseBodyCommandParameters, JsonContext.GetResponseBodyResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<GetRequestPostDataResult> GetRequestPostDataAsync(RequestId requestId, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new GetRequestPostDataCommandParameters(RequestId: requestId);
        return await ExecuteCommandAsync("Network.getRequestPostData", @params, JsonContext.GetRequestPostDataCommandParameters, JsonContext.GetRequestPostDataResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<ReplayXHRResult> ReplayXHRAsync(RequestId requestId, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new ReplayXHRCommandParameters(RequestId: requestId);
        return await ExecuteCommandAsync("Network.replayXHR", @params, JsonContext.ReplayXHRCommandParameters, JsonContext.ReplayXHRResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<SearchInResponseBodyResult> SearchInResponseBodyAsync(RequestId requestId, string query, bool? caseSensitive = null, bool? isRegex = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SearchInResponseBodyCommandParameters(RequestId: requestId, Query: query, CaseSensitive: caseSensitive, IsRegex: isRegex);
        return await ExecuteCommandAsync("Network.searchInResponseBody", @params, JsonContext.SearchInResponseBodyCommandParameters, JsonContext.SearchInResponseBodyResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<SetBlockedURLsResult> SetBlockedURLsAsync(ImmutableArray<BlockPattern>? urlPatterns = null, ImmutableArray<string>? urls = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetBlockedURLsCommandParameters(UrlPatterns: urlPatterns, Urls: urls);
        return await ExecuteCommandAsync("Network.setBlockedURLs", @params, JsonContext.SetBlockedURLsCommandParameters, JsonContext.SetBlockedURLsResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetBypassServiceWorkerResult> SetBypassServiceWorkerAsync(bool bypass, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetBypassServiceWorkerCommandParameters(Bypass: bypass);
        return await ExecuteCommandAsync("Network.setBypassServiceWorker", @params, JsonContext.SetBypassServiceWorkerCommandParameters, JsonContext.SetBypassServiceWorkerResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetCacheDisabledResult> SetCacheDisabledAsync(bool cacheDisabled, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetCacheDisabledCommandParameters(CacheDisabled: cacheDisabled);
        return await ExecuteCommandAsync("Network.setCacheDisabled", @params, JsonContext.SetCacheDisabledCommandParameters, JsonContext.SetCacheDisabledResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetCookieResult> SetCookieAsync(string name, string value, string? url = null, string? domain = null, string? path = null, bool? secure = null, bool? httpOnly = null, CookieSameSite? sameSite = null, TimeSinceEpoch? expires = null, CookiePriority? priority = null, CookieSourceScheme? sourceScheme = null, long? sourcePort = null, CookiePartitionKey? partitionKey = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetCookieCommandParameters(Name: name, Value: value, Url: url, Domain: domain, Path: path, Secure: secure, HttpOnly: httpOnly, SameSite: sameSite, Expires: expires, Priority: priority, SourceScheme: sourceScheme, SourcePort: sourcePort, PartitionKey: partitionKey);
        return await ExecuteCommandAsync("Network.setCookie", @params, JsonContext.SetCookieCommandParameters, JsonContext.SetCookieResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetCookiesResult> SetCookiesAsync(ImmutableArray<CookieParam> cookies, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetCookiesCommandParameters(Cookies: cookies);
        return await ExecuteCommandAsync("Network.setCookies", @params, JsonContext.SetCookiesCommandParameters, JsonContext.SetCookiesResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetExtraHTTPHeadersResult> SetExtraHTTPHeadersAsync(global::System.Collections.Generic.IReadOnlyDictionary<string, string> headers, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetExtraHTTPHeadersCommandParameters(Headers: headers);
        return await ExecuteCommandAsync("Network.setExtraHTTPHeaders", @params, JsonContext.SetExtraHTTPHeadersCommandParameters, JsonContext.SetExtraHTTPHeadersResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<SetAttachDebugStackResult> SetAttachDebugStackAsync(bool enabled, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetAttachDebugStackCommandParameters(Enabled: enabled);
        return await ExecuteCommandAsync("Network.setAttachDebugStack", @params, JsonContext.SetAttachDebugStackCommandParameters, JsonContext.SetAttachDebugStackResult, session, cancellationToken).ConfigureAwait(false);
    }

    public async Task<SetUserAgentOverrideResult> SetUserAgentOverrideAsync(string userAgent, string? acceptLanguage = null, string? platform = null, Emulation.UserAgentMetadata? userAgentMetadata = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetUserAgentOverrideCommandParameters(UserAgent: userAgent, AcceptLanguage: acceptLanguage, Platform: platform, UserAgentMetadata: userAgentMetadata);
        return await ExecuteCommandAsync("Network.setUserAgentOverride", @params, JsonContext.SetUserAgentOverrideCommandParameters, JsonContext.SetUserAgentOverrideResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<StreamResourceContentResult> StreamResourceContentAsync(RequestId requestId, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new StreamResourceContentCommandParameters(RequestId: requestId);
        return await ExecuteCommandAsync("Network.streamResourceContent", @params, JsonContext.StreamResourceContentCommandParameters, JsonContext.StreamResourceContentResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<GetSecurityIsolationStatusResult> GetSecurityIsolationStatusAsync(Page.FrameId? frameId = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new GetSecurityIsolationStatusCommandParameters(FrameId: frameId);
        return await ExecuteCommandAsync("Network.getSecurityIsolationStatus", @params, JsonContext.GetSecurityIsolationStatusCommandParameters, JsonContext.GetSecurityIsolationStatusResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<EnableReportingApiResult> EnableReportingApiAsync(bool enable, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new EnableReportingApiCommandParameters(Enable: enable);
        return await ExecuteCommandAsync("Network.enableReportingApi", @params, JsonContext.EnableReportingApiCommandParameters, JsonContext.EnableReportingApiResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<EnableDeviceBoundSessionsResult> EnableDeviceBoundSessionsAsync(bool enable, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new EnableDeviceBoundSessionsCommandParameters(Enable: enable);
        return await ExecuteCommandAsync("Network.enableDeviceBoundSessions", @params, JsonContext.EnableDeviceBoundSessionsCommandParameters, JsonContext.EnableDeviceBoundSessionsResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<DeleteDeviceBoundSessionResult> DeleteDeviceBoundSessionAsync(DeviceBoundSessionKey key, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new DeleteDeviceBoundSessionCommandParameters(Key: key);
        return await ExecuteCommandAsync("Network.deleteDeviceBoundSession", @params, JsonContext.DeleteDeviceBoundSessionCommandParameters, JsonContext.DeleteDeviceBoundSessionResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<FetchSchemefulSiteResult> FetchSchemefulSiteAsync(string origin, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new FetchSchemefulSiteCommandParameters(Origin: origin);
        return await ExecuteCommandAsync("Network.fetchSchemefulSite", @params, JsonContext.FetchSchemefulSiteCommandParameters, JsonContext.FetchSchemefulSiteResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<LoadNetworkResourceResult> LoadNetworkResourceAsync(string url, LoadNetworkResourceOptions options, Page.FrameId? frameId = null, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new LoadNetworkResourceCommandParameters(FrameId: frameId, Url: url, Options: options);
        return await ExecuteCommandAsync("Network.loadNetworkResource", @params, JsonContext.LoadNetworkResourceCommandParameters, JsonContext.LoadNetworkResourceResult, session, cancellationToken).ConfigureAwait(false);
    }

    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public async Task<SetCookieControlsResult> SetCookieControlsAsync(bool enableThirdPartyCookieRestriction, string? session = null, CancellationToken cancellationToken = default)
    {
        var @params = new SetCookieControlsCommandParameters(EnableThirdPartyCookieRestriction: enableThirdPartyCookieRestriction);
        return await ExecuteCommandAsync("Network.setCookieControls", @params, JsonContext.SetCookieControlsCommandParameters, JsonContext.SetCookieControlsResult, session, cancellationToken).ConfigureAwait(false);
    }

    public IEventSource<DataReceivedEventArgs> DataReceived => CreateCdpEventSource(NetworkDomainEvent.DataReceived);
    public IEventSource<EventSourceMessageReceivedEventArgs> EventSourceMessageReceived => CreateCdpEventSource(NetworkDomainEvent.EventSourceMessageReceived);
    public IEventSource<LoadingFailedEventArgs> LoadingFailed => CreateCdpEventSource(NetworkDomainEvent.LoadingFailed);
    public IEventSource<LoadingFinishedEventArgs> LoadingFinished => CreateCdpEventSource(NetworkDomainEvent.LoadingFinished);
    public IEventSource<RequestServedFromCacheEventArgs> RequestServedFromCache => CreateCdpEventSource(NetworkDomainEvent.RequestServedFromCache);
    public IEventSource<RequestWillBeSentEventArgs> RequestWillBeSent => CreateCdpEventSource(NetworkDomainEvent.RequestWillBeSent);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<ResourceChangedPriorityEventArgs> ResourceChangedPriority => CreateCdpEventSource(NetworkDomainEvent.ResourceChangedPriority);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<SignedExchangeReceivedEventArgs> SignedExchangeReceived => CreateCdpEventSource(NetworkDomainEvent.SignedExchangeReceived);
    public IEventSource<ResponseReceivedEventArgs> ResponseReceived => CreateCdpEventSource(NetworkDomainEvent.ResponseReceived);
    public IEventSource<WebSocketClosedEventArgs> WebSocketClosed => CreateCdpEventSource(NetworkDomainEvent.WebSocketClosed);
    public IEventSource<WebSocketCreatedEventArgs> WebSocketCreated => CreateCdpEventSource(NetworkDomainEvent.WebSocketCreated);
    public IEventSource<WebSocketFrameErrorEventArgs> WebSocketFrameError => CreateCdpEventSource(NetworkDomainEvent.WebSocketFrameError);
    public IEventSource<WebSocketFrameReceivedEventArgs> WebSocketFrameReceived => CreateCdpEventSource(NetworkDomainEvent.WebSocketFrameReceived);
    public IEventSource<WebSocketFrameSentEventArgs> WebSocketFrameSent => CreateCdpEventSource(NetworkDomainEvent.WebSocketFrameSent);
    public IEventSource<WebSocketHandshakeResponseReceivedEventArgs> WebSocketHandshakeResponseReceived => CreateCdpEventSource(NetworkDomainEvent.WebSocketHandshakeResponseReceived);
    public IEventSource<WebSocketWillSendHandshakeRequestEventArgs> WebSocketWillSendHandshakeRequest => CreateCdpEventSource(NetworkDomainEvent.WebSocketWillSendHandshakeRequest);
    public IEventSource<WebTransportCreatedEventArgs> WebTransportCreated => CreateCdpEventSource(NetworkDomainEvent.WebTransportCreated);
    public IEventSource<WebTransportConnectionEstablishedEventArgs> WebTransportConnectionEstablished => CreateCdpEventSource(NetworkDomainEvent.WebTransportConnectionEstablished);
    public IEventSource<WebTransportClosedEventArgs> WebTransportClosed => CreateCdpEventSource(NetworkDomainEvent.WebTransportClosed);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectTCPSocketCreatedEventArgs> DirectTCPSocketCreated => CreateCdpEventSource(NetworkDomainEvent.DirectTCPSocketCreated);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectTCPSocketOpenedEventArgs> DirectTCPSocketOpened => CreateCdpEventSource(NetworkDomainEvent.DirectTCPSocketOpened);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectTCPSocketAbortedEventArgs> DirectTCPSocketAborted => CreateCdpEventSource(NetworkDomainEvent.DirectTCPSocketAborted);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectTCPSocketClosedEventArgs> DirectTCPSocketClosed => CreateCdpEventSource(NetworkDomainEvent.DirectTCPSocketClosed);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectTCPSocketChunkSentEventArgs> DirectTCPSocketChunkSent => CreateCdpEventSource(NetworkDomainEvent.DirectTCPSocketChunkSent);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectTCPSocketChunkReceivedEventArgs> DirectTCPSocketChunkReceived => CreateCdpEventSource(NetworkDomainEvent.DirectTCPSocketChunkReceived);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectUDPSocketJoinedMulticastGroupEventArgs> DirectUDPSocketJoinedMulticastGroup => CreateCdpEventSource(NetworkDomainEvent.DirectUDPSocketJoinedMulticastGroup);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectUDPSocketLeftMulticastGroupEventArgs> DirectUDPSocketLeftMulticastGroup => CreateCdpEventSource(NetworkDomainEvent.DirectUDPSocketLeftMulticastGroup);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectUDPSocketCreatedEventArgs> DirectUDPSocketCreated => CreateCdpEventSource(NetworkDomainEvent.DirectUDPSocketCreated);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectUDPSocketOpenedEventArgs> DirectUDPSocketOpened => CreateCdpEventSource(NetworkDomainEvent.DirectUDPSocketOpened);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectUDPSocketAbortedEventArgs> DirectUDPSocketAborted => CreateCdpEventSource(NetworkDomainEvent.DirectUDPSocketAborted);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectUDPSocketClosedEventArgs> DirectUDPSocketClosed => CreateCdpEventSource(NetworkDomainEvent.DirectUDPSocketClosed);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectUDPSocketChunkSentEventArgs> DirectUDPSocketChunkSent => CreateCdpEventSource(NetworkDomainEvent.DirectUDPSocketChunkSent);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DirectUDPSocketChunkReceivedEventArgs> DirectUDPSocketChunkReceived => CreateCdpEventSource(NetworkDomainEvent.DirectUDPSocketChunkReceived);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<RequestWillBeSentExtraInfoEventArgs> RequestWillBeSentExtraInfo => CreateCdpEventSource(NetworkDomainEvent.RequestWillBeSentExtraInfo);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<ResponseReceivedExtraInfoEventArgs> ResponseReceivedExtraInfo => CreateCdpEventSource(NetworkDomainEvent.ResponseReceivedExtraInfo);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<ResponseReceivedEarlyHintsEventArgs> ResponseReceivedEarlyHints => CreateCdpEventSource(NetworkDomainEvent.ResponseReceivedEarlyHints);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<TrustTokenOperationDoneEventArgs> TrustTokenOperationDone => CreateCdpEventSource(NetworkDomainEvent.TrustTokenOperationDone);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<PolicyUpdatedEventArgs> PolicyUpdated => CreateCdpEventSource(NetworkDomainEvent.PolicyUpdated);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<ReportingApiReportAddedEventArgs> ReportingApiReportAdded => CreateCdpEventSource(NetworkDomainEvent.ReportingApiReportAdded);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<ReportingApiReportUpdatedEventArgs> ReportingApiReportUpdated => CreateCdpEventSource(NetworkDomainEvent.ReportingApiReportUpdated);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<ReportingApiEndpointsChangedForOriginEventArgs> ReportingApiEndpointsChangedForOrigin => CreateCdpEventSource(NetworkDomainEvent.ReportingApiEndpointsChangedForOrigin);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DeviceBoundSessionsAddedEventArgs> DeviceBoundSessionsAdded => CreateCdpEventSource(NetworkDomainEvent.DeviceBoundSessionsAdded);
    [global::System.Diagnostics.CodeAnalysis.Experimental("BIDICDP001")]
    public IEventSource<DeviceBoundSessionEventOccurredEventArgs> DeviceBoundSessionEventOccurred => CreateCdpEventSource(NetworkDomainEvent.DeviceBoundSessionEventOccurred);
}

internal sealed record CanClearBrowserCacheCommandParameters() : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.CanClearBrowserCacheAsync"/> command.
/// </summary>
/// <param name="Result">
/// True if browser cache can be cleared.
/// </param>
public sealed record CanClearBrowserCacheResult(bool Result) : EmptyResult;


internal sealed record CanClearBrowserCookiesCommandParameters() : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.CanClearBrowserCookiesAsync"/> command.
/// </summary>
/// <param name="Result">
/// True if browser cookies can be cleared.
/// </param>
public sealed record CanClearBrowserCookiesResult(bool Result) : EmptyResult;


internal sealed record CanEmulateNetworkConditionsCommandParameters() : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.CanEmulateNetworkConditionsAsync"/> command.
/// </summary>
/// <param name="Result">
/// True if emulation of network conditions is supported.
/// </param>
public sealed record CanEmulateNetworkConditionsResult(bool Result) : EmptyResult;


internal sealed record ClearBrowserCacheCommandParameters() : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.ClearBrowserCacheAsync"/> command.
/// </summary>
public sealed record ClearBrowserCacheResult() : EmptyResult;


internal sealed record ClearBrowserCookiesCommandParameters() : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.ClearBrowserCookiesAsync"/> command.
/// </summary>
public sealed record ClearBrowserCookiesResult() : EmptyResult;


internal sealed record DeleteCookiesCommandParameters(string Name, string? Url, string? Domain, string? Path, CookiePartitionKey? PartitionKey) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.DeleteCookiesAsync"/> command.
/// </summary>
public sealed record DeleteCookiesResult() : EmptyResult;


internal sealed record DisableCommandParameters() : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.DisableAsync"/> command.
/// </summary>
public sealed record DisableResult() : EmptyResult;


internal sealed record EmulateNetworkConditionsCommandParameters(bool Offline, double Latency, double DownloadThroughput, double UploadThroughput, ConnectionType? ConnectionType, double? PacketLoss, long? PacketQueueLength, bool? PacketReordering) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.EmulateNetworkConditionsAsync"/> command.
/// </summary>
public sealed record EmulateNetworkConditionsResult() : EmptyResult;


internal sealed record EmulateNetworkConditionsByRuleCommandParameters(bool? Offline, bool? EmulateOfflineServiceWorker, ImmutableArray<NetworkConditions> MatchedNetworkConditions, bool? BlockP2P) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.EmulateNetworkConditionsByRuleAsync"/> command.
/// </summary>
/// <param name="RuleIds">
/// An id for each entry in matchedNetworkConditions. The id will be included in the requestWillBeSentExtraInfo for
/// requests affected by a rule.
/// </param>
public sealed record EmulateNetworkConditionsByRuleResult(ImmutableArray<string> RuleIds) : EmptyResult;


internal sealed record OverrideNetworkStateCommandParameters(bool Offline, double Latency, double DownloadThroughput, double UploadThroughput, ConnectionType? ConnectionType) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.OverrideNetworkStateAsync"/> command.
/// </summary>
public sealed record OverrideNetworkStateResult() : EmptyResult;


internal sealed record EnableCommandParameters(long? MaxTotalBufferSize, long? MaxResourceBufferSize, long? MaxPostDataSize, bool? ReportDirectSocketTraffic, bool? EnableDurableMessages) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.EnableAsync"/> command.
/// </summary>
public sealed record EnableResult() : EmptyResult;


internal sealed record ConfigureDurableMessagesCommandParameters(long? MaxTotalBufferSize, long? MaxResourceBufferSize) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.ConfigureDurableMessagesAsync"/> command.
/// </summary>
public sealed record ConfigureDurableMessagesResult() : EmptyResult;


internal sealed record GetAllCookiesCommandParameters() : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.GetAllCookiesAsync"/> command.
/// </summary>
/// <param name="Cookies">
/// Array of cookie objects.
/// </param>
public sealed record GetAllCookiesResult(ImmutableArray<Cookie> Cookies) : EmptyResult;


internal sealed record GetCertificateCommandParameters(string Origin) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.GetCertificateAsync"/> command.
/// </summary>
/// <param name="TableNames">
/// </param>
public sealed record GetCertificateResult(ImmutableArray<string> TableNames) : EmptyResult;


internal sealed record GetCookiesCommandParameters(ImmutableArray<string>? Urls) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.GetCookiesAsync"/> command.
/// </summary>
/// <param name="Cookies">
/// Array of cookie objects.
/// </param>
public sealed record GetCookiesResult(ImmutableArray<Cookie> Cookies) : EmptyResult;


internal sealed record GetResponseBodyCommandParameters(RequestId RequestId) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.GetResponseBodyAsync"/> command.
/// </summary>
/// <param name="Body">
/// Response body.
/// </param>
/// <param name="Base64Encoded">
/// True, if content was sent as base64.
/// </param>
public sealed record GetResponseBodyResult(string Body, bool Base64Encoded) : EmptyResult;


internal sealed record GetRequestPostDataCommandParameters(RequestId RequestId) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.GetRequestPostDataAsync"/> command.
/// </summary>
/// <param name="PostData">
/// Request body string, omitting files from multipart requests
/// </param>
/// <param name="Base64Encoded">
/// True, if content was sent as base64.
/// </param>
public sealed record GetRequestPostDataResult(string PostData, bool Base64Encoded) : EmptyResult;


internal sealed record ReplayXHRCommandParameters(RequestId RequestId) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.ReplayXHRAsync"/> command.
/// </summary>
public sealed record ReplayXHRResult() : EmptyResult;


internal sealed record SearchInResponseBodyCommandParameters(RequestId RequestId, string Query, bool? CaseSensitive, bool? IsRegex) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SearchInResponseBodyAsync"/> command.
/// </summary>
/// <param name="Result">
/// List of search matches.
/// </param>
public sealed record SearchInResponseBodyResult(ImmutableArray<Debugger.SearchMatch> Result) : EmptyResult;


internal sealed record SetBlockedURLsCommandParameters(ImmutableArray<BlockPattern>? UrlPatterns, ImmutableArray<string>? Urls) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SetBlockedURLsAsync"/> command.
/// </summary>
public sealed record SetBlockedURLsResult() : EmptyResult;


internal sealed record SetBypassServiceWorkerCommandParameters(bool Bypass) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SetBypassServiceWorkerAsync"/> command.
/// </summary>
public sealed record SetBypassServiceWorkerResult() : EmptyResult;


internal sealed record SetCacheDisabledCommandParameters(bool CacheDisabled) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SetCacheDisabledAsync"/> command.
/// </summary>
public sealed record SetCacheDisabledResult() : EmptyResult;


internal sealed record SetCookieCommandParameters(string Name, string Value, string? Url, string? Domain, string? Path, bool? Secure, bool? HttpOnly, CookieSameSite? SameSite, TimeSinceEpoch? Expires, CookiePriority? Priority, CookieSourceScheme? SourceScheme, long? SourcePort, CookiePartitionKey? PartitionKey) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SetCookieAsync"/> command.
/// </summary>
/// <param name="Success">
/// Always set to true. If an error occurs, the response indicates protocol error.
/// </param>
public sealed record SetCookieResult(bool Success) : EmptyResult;


internal sealed record SetCookiesCommandParameters(ImmutableArray<CookieParam> Cookies) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SetCookiesAsync"/> command.
/// </summary>
public sealed record SetCookiesResult() : EmptyResult;


internal sealed record SetExtraHTTPHeadersCommandParameters(global::System.Collections.Generic.IReadOnlyDictionary<string, string> Headers) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SetExtraHTTPHeadersAsync"/> command.
/// </summary>
public sealed record SetExtraHTTPHeadersResult() : EmptyResult;


internal sealed record SetAttachDebugStackCommandParameters(bool Enabled) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SetAttachDebugStackAsync"/> command.
/// </summary>
public sealed record SetAttachDebugStackResult() : EmptyResult;


internal sealed record SetUserAgentOverrideCommandParameters(string UserAgent, string? AcceptLanguage, string? Platform, Emulation.UserAgentMetadata? UserAgentMetadata) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SetUserAgentOverrideAsync"/> command.
/// </summary>
public sealed record SetUserAgentOverrideResult() : EmptyResult;


internal sealed record StreamResourceContentCommandParameters(RequestId RequestId) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.StreamResourceContentAsync"/> command.
/// </summary>
/// <param name="BufferedData">
/// Data that has been buffered until streaming is enabled. (Encoded as a base64 string when passed over JSON)
/// </param>
public sealed record StreamResourceContentResult(string BufferedData) : EmptyResult;


internal sealed record GetSecurityIsolationStatusCommandParameters(Page.FrameId? FrameId) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.GetSecurityIsolationStatusAsync"/> command.
/// </summary>
/// <param name="Status">
/// </param>
public sealed record GetSecurityIsolationStatusResult(SecurityIsolationStatus Status) : EmptyResult;


internal sealed record EnableReportingApiCommandParameters(bool Enable) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.EnableReportingApiAsync"/> command.
/// </summary>
public sealed record EnableReportingApiResult() : EmptyResult;


internal sealed record EnableDeviceBoundSessionsCommandParameters(bool Enable) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.EnableDeviceBoundSessionsAsync"/> command.
/// </summary>
public sealed record EnableDeviceBoundSessionsResult() : EmptyResult;


internal sealed record DeleteDeviceBoundSessionCommandParameters(DeviceBoundSessionKey Key) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.DeleteDeviceBoundSessionAsync"/> command.
/// </summary>
public sealed record DeleteDeviceBoundSessionResult() : EmptyResult;


internal sealed record FetchSchemefulSiteCommandParameters(string Origin) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.FetchSchemefulSiteAsync"/> command.
/// </summary>
/// <param name="SchemefulSite">
/// The corresponding schemeful site.
/// </param>
public sealed record FetchSchemefulSiteResult(string SchemefulSite) : EmptyResult;


internal sealed record LoadNetworkResourceCommandParameters(Page.FrameId? FrameId, string Url, LoadNetworkResourceOptions Options) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.LoadNetworkResourceAsync"/> command.
/// </summary>
/// <param name="Resource">
/// </param>
public sealed record LoadNetworkResourceResult(LoadNetworkResourcePageResult Resource) : EmptyResult;


internal sealed record SetCookieControlsCommandParameters(bool EnableThirdPartyCookieRestriction) : Parameters;

/// <summary>
/// Result of the <see cref="INetwork.SetCookieControlsAsync"/> command.
/// </summary>
public sealed record SetCookieControlsResult() : EmptyResult;


/// <summary>
/// Fired when data chunk was received over the network.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="DataLength">
/// Data chunk length.
/// </param>
/// <param name="EncodedDataLength">
/// Actual bytes received (might be less than dataLength for compressed encodings).
/// </param>
/// <param name="Data">
/// Data that was received. (Encoded as a base64 string when passed over JSON)
/// </param>
public sealed record DataReceivedEventArgs(RequestId RequestId, MonotonicTime Timestamp, long DataLength, long EncodedDataLength, string? Data = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when EventSource message is received.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="EventName">
/// Message type.
/// </param>
/// <param name="EventId">
/// Message identifier.
/// </param>
/// <param name="Data">
/// Message content.
/// </param>
public sealed record EventSourceMessageReceivedEventArgs(RequestId RequestId, MonotonicTime Timestamp, string EventName, string EventId, string Data) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when HTTP request has failed to load.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="Type">
/// Resource type.
/// </param>
/// <param name="ErrorText">
/// Error message. List of network errors: https://cs.chromium.org/chromium/src/net/base/net_error_list.h
/// </param>
/// <param name="Canceled">
/// True if loading was canceled.
/// </param>
/// <param name="BlockedReason">
/// The reason why loading was blocked, if any.
/// </param>
/// <param name="CorsErrorStatus">
/// The reason why loading was blocked by CORS, if any.
/// </param>
public sealed record LoadingFailedEventArgs(RequestId RequestId, MonotonicTime Timestamp, ResourceType Type, string ErrorText, bool? Canceled = null, BlockedReason? BlockedReason = null, CorsErrorStatus? CorsErrorStatus = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when HTTP request has finished loading.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="EncodedDataLength">
/// Total number of bytes received for this request.
/// </param>
/// <param name="EncodedBodyLength">
/// Size of the response body before removing content encodings.
/// Includes cached bodies, but excludes headers and transfer framing.
/// </param>
public sealed record LoadingFinishedEventArgs(RequestId RequestId, MonotonicTime Timestamp, double EncodedDataLength, double? EncodedBodyLength = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired if request ended up loading from cache.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
public sealed record RequestServedFromCacheEventArgs(RequestId RequestId) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when page is about to send HTTP request.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="LoaderId">
/// Loader identifier. Empty string if the request is fetched from worker.
/// </param>
/// <param name="DocumentURL">
/// URL of the document this request is loaded for.
/// </param>
/// <param name="Request">
/// Request data.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="WallTime">
/// Timestamp.
/// </param>
/// <param name="Initiator">
/// Request initiator.
/// </param>
/// <param name="RedirectHasExtraInfo">
/// In the case that redirectResponse is populated, this flag indicates whether
/// requestWillBeSentExtraInfo and responseReceivedExtraInfo events will be or were emitted
/// for the request which was just redirected.
/// </param>
/// <param name="RedirectResponse">
/// Redirect response data.
/// </param>
/// <param name="Type">
/// Type of this resource.
/// </param>
/// <param name="FrameId">
/// Frame identifier.
/// </param>
/// <param name="HasUserGesture">
/// Whether the request is initiated by a user gesture. Defaults to false.
/// </param>
/// <param name="RenderBlockingBehavior">
/// The render-blocking behavior of the request.
/// </param>
public sealed record RequestWillBeSentEventArgs(RequestId RequestId, LoaderId LoaderId, string DocumentURL, Request Request, MonotonicTime Timestamp, TimeSinceEpoch WallTime, Initiator Initiator, bool RedirectHasExtraInfo, Response? RedirectResponse = null, ResourceType? Type = null, Page.FrameId? FrameId = null, bool? HasUserGesture = null, RenderBlockingBehavior? RenderBlockingBehavior = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when resource loading priority is changed
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="NewPriority">
/// New priority
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
public sealed record ResourceChangedPriorityEventArgs(RequestId RequestId, ResourcePriority NewPriority, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when a signed exchange was received over the network
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Info">
/// Information about the signed exchange response.
/// </param>
public sealed record SignedExchangeReceivedEventArgs(RequestId RequestId, SignedExchangeInfo Info) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when HTTP response is available.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="LoaderId">
/// Loader identifier. Empty string if the request is fetched from worker.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="Type">
/// Resource type.
/// </param>
/// <param name="Response">
/// Response data.
/// </param>
/// <param name="HasExtraInfo">
/// Indicates whether requestWillBeSentExtraInfo and responseReceivedExtraInfo events will be
/// or were emitted for this request.
/// </param>
/// <param name="FrameId">
/// Frame identifier.
/// </param>
public sealed record ResponseReceivedEventArgs(RequestId RequestId, LoaderId LoaderId, MonotonicTime Timestamp, ResourceType Type, Response Response, bool HasExtraInfo, Page.FrameId? FrameId = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when WebSocket is closed.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
public sealed record WebSocketClosedEventArgs(RequestId RequestId, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired upon WebSocket creation.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Url">
/// WebSocket request URL.
/// </param>
/// <param name="Initiator">
/// Request initiator.
/// </param>
public sealed record WebSocketCreatedEventArgs(RequestId RequestId, string Url, Initiator? Initiator = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when WebSocket message error occurs.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="ErrorMessage">
/// WebSocket error message.
/// </param>
public sealed record WebSocketFrameErrorEventArgs(RequestId RequestId, MonotonicTime Timestamp, string ErrorMessage) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when WebSocket message is received.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="Response">
/// WebSocket response data.
/// </param>
public sealed record WebSocketFrameReceivedEventArgs(RequestId RequestId, MonotonicTime Timestamp, WebSocketFrame Response) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when WebSocket message is sent.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="Response">
/// WebSocket response data.
/// </param>
public sealed record WebSocketFrameSentEventArgs(RequestId RequestId, MonotonicTime Timestamp, WebSocketFrame Response) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when WebSocket handshake response becomes available.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="Response">
/// WebSocket response data.
/// </param>
public sealed record WebSocketHandshakeResponseReceivedEventArgs(RequestId RequestId, MonotonicTime Timestamp, WebSocketResponse Response) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when WebSocket is about to initiate handshake.
/// </summary>
/// <param name="RequestId">
/// Request identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="WallTime">
/// UTC Timestamp.
/// </param>
/// <param name="Request">
/// WebSocket request data.
/// </param>
public sealed record WebSocketWillSendHandshakeRequestEventArgs(RequestId RequestId, MonotonicTime Timestamp, TimeSinceEpoch WallTime, WebSocketRequest Request) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired upon WebTransport creation.
/// </summary>
/// <param name="TransportId">
/// WebTransport identifier.
/// </param>
/// <param name="Url">
/// WebTransport request URL.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
/// <param name="Initiator">
/// Request initiator.
/// </param>
public sealed record WebTransportCreatedEventArgs(RequestId TransportId, string Url, MonotonicTime Timestamp, Initiator? Initiator = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when WebTransport handshake is finished.
/// </summary>
/// <param name="TransportId">
/// WebTransport identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
public sealed record WebTransportConnectionEstablishedEventArgs(RequestId TransportId, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when WebTransport is disposed.
/// </summary>
/// <param name="TransportId">
/// WebTransport identifier.
/// </param>
/// <param name="Timestamp">
/// Timestamp.
/// </param>
public sealed record WebTransportClosedEventArgs(RequestId TransportId, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired upon direct_socket.TCPSocket creation.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="RemoteAddr">
/// </param>
/// <param name="RemotePort">
/// Unsigned int 16.
/// </param>
/// <param name="Options">
/// </param>
/// <param name="Timestamp">
/// </param>
/// <param name="Initiator">
/// </param>
public sealed record DirectTCPSocketCreatedEventArgs(RequestId Identifier, string RemoteAddr, long RemotePort, DirectTCPSocketOptions Options, MonotonicTime Timestamp, Initiator? Initiator = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when direct_socket.TCPSocket connection is opened.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="RemoteAddr">
/// </param>
/// <param name="RemotePort">
/// Expected to be unsigned integer.
/// </param>
/// <param name="Timestamp">
/// </param>
/// <param name="LocalAddr">
/// </param>
/// <param name="LocalPort">
/// Expected to be unsigned integer.
/// </param>
public sealed record DirectTCPSocketOpenedEventArgs(RequestId Identifier, string RemoteAddr, long RemotePort, MonotonicTime Timestamp, string? LocalAddr = null, long? LocalPort = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when direct_socket.TCPSocket is aborted.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="ErrorMessage">
/// </param>
/// <param name="Timestamp">
/// </param>
public sealed record DirectTCPSocketAbortedEventArgs(RequestId Identifier, ErrorReason ErrorMessage, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when direct_socket.TCPSocket is closed.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="Timestamp">
/// </param>
public sealed record DirectTCPSocketClosedEventArgs(RequestId Identifier, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when data is sent to tcp direct socket stream.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="Data">
/// </param>
/// <param name="Timestamp">
/// </param>
public sealed record DirectTCPSocketChunkSentEventArgs(RequestId Identifier, string Data, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when data is received from tcp direct socket stream.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="Data">
/// </param>
/// <param name="Timestamp">
/// </param>
public sealed record DirectTCPSocketChunkReceivedEventArgs(RequestId Identifier, string Data, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="IPAddress">
/// Multicast group address.
/// </param>
/// <param name="SourceAddress">
/// Source address of a source-specific multicast (SSM) membership. Absent
/// for any-source multicast (ASM) memberships.
/// </param>
public sealed record DirectUDPSocketJoinedMulticastGroupEventArgs(RequestId Identifier, string IPAddress, string? SourceAddress = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="IPAddress">
/// Multicast group address.
/// </param>
/// <param name="SourceAddress">
/// Source address of a source-specific multicast (SSM) membership. Absent
/// for any-source multicast (ASM) memberships.
/// </param>
public sealed record DirectUDPSocketLeftMulticastGroupEventArgs(RequestId Identifier, string IPAddress, string? SourceAddress = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired upon direct_socket.UDPSocket creation.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="Options">
/// </param>
/// <param name="Timestamp">
/// </param>
/// <param name="Initiator">
/// </param>
public sealed record DirectUDPSocketCreatedEventArgs(RequestId Identifier, DirectUDPSocketOptions Options, MonotonicTime Timestamp, Initiator? Initiator = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when direct_socket.UDPSocket connection is opened.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="LocalAddr">
/// </param>
/// <param name="LocalPort">
/// Expected to be unsigned integer.
/// </param>
/// <param name="Timestamp">
/// </param>
/// <param name="RemoteAddr">
/// </param>
/// <param name="RemotePort">
/// Expected to be unsigned integer.
/// </param>
public sealed record DirectUDPSocketOpenedEventArgs(RequestId Identifier, string LocalAddr, long LocalPort, MonotonicTime Timestamp, string? RemoteAddr = null, long? RemotePort = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when direct_socket.UDPSocket is aborted.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="ErrorMessage">
/// </param>
/// <param name="Timestamp">
/// </param>
public sealed record DirectUDPSocketAbortedEventArgs(RequestId Identifier, ErrorReason ErrorMessage, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when direct_socket.UDPSocket is closed.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="Timestamp">
/// </param>
public sealed record DirectUDPSocketClosedEventArgs(RequestId Identifier, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when message is sent to udp direct socket stream.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="Message">
/// </param>
/// <param name="Timestamp">
/// </param>
public sealed record DirectUDPSocketChunkSentEventArgs(RequestId Identifier, DirectUDPMessage Message, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when message is received from udp direct socket stream.
/// </summary>
/// <param name="Identifier">
/// </param>
/// <param name="Message">
/// </param>
/// <param name="Timestamp">
/// </param>
public sealed record DirectUDPSocketChunkReceivedEventArgs(RequestId Identifier, DirectUDPMessage Message, MonotonicTime Timestamp) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when additional information about a requestWillBeSent event is available from the
/// network stack. Not every requestWillBeSent event will have an additional
/// requestWillBeSentExtraInfo fired for it, and there is no guarantee whether requestWillBeSent
/// or requestWillBeSentExtraInfo will be fired first for the same request.
/// </summary>
/// <param name="RequestId">
/// Request identifier. Used to match this information to an existing requestWillBeSent event.
/// </param>
/// <param name="AssociatedCookies">
/// A list of cookies potentially associated to the requested URL. This includes both cookies sent with
/// the request and the ones not sent; the latter are distinguished by having blockedReasons field set.
/// </param>
/// <param name="Headers">
/// Raw request headers as they will be sent over the wire.
/// </param>
/// <param name="ConnectTiming">
/// Connection timing information for the request.
/// </param>
/// <param name="DeviceBoundSessionUsages">
/// How the request site's device bound sessions were used during this request.
/// </param>
/// <param name="ClientSecurityState">
/// The client security state set for the request.
/// </param>
/// <param name="SiteHasCookieInOtherPartition">
/// Whether the site has partitioned cookies stored in a partition different than the current one.
/// </param>
/// <param name="AppliedNetworkConditionsId">
/// The network conditions id if this request was affected by network conditions configured via
/// emulateNetworkConditionsByRule.
/// </param>
public sealed record RequestWillBeSentExtraInfoEventArgs(RequestId RequestId, ImmutableArray<AssociatedCookie> AssociatedCookies, global::System.Collections.Generic.IReadOnlyDictionary<string, string> Headers, ConnectTiming ConnectTiming, ImmutableArray<DeviceBoundSessionWithUsage>? DeviceBoundSessionUsages = null, ClientSecurityState? ClientSecurityState = null, bool? SiteHasCookieInOtherPartition = null, string? AppliedNetworkConditionsId = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when additional information about a responseReceived event is available from the network
/// stack. Not every responseReceived event will have an additional responseReceivedExtraInfo for
/// it, and responseReceivedExtraInfo may be fired before or after responseReceived.
/// </summary>
/// <param name="RequestId">
/// Request identifier. Used to match this information to another responseReceived event.
/// </param>
/// <param name="BlockedCookies">
/// A list of cookies which were not stored from the response along with the corresponding
/// reasons for blocking. The cookies here may not be valid due to syntax errors, which
/// are represented by the invalid cookie line string instead of a proper cookie.
/// </param>
/// <param name="Headers">
/// Raw response headers as they were received over the wire.
/// Duplicate headers in the response are represented as a single key with their values
/// concatentated using <b>\n</b> as the separator.
/// See also <b>headersText</b> that contains verbatim text for HTTP/1.*.
/// </param>
/// <param name="ResourceIPAddressSpace">
/// The IP address space of the resource. The address space can only be determined once the transport
/// established the connection, so we can't send it in <b>requestWillBeSentExtraInfo</b>.
/// </param>
/// <param name="StatusCode">
/// The status code of the response. This is useful in cases the request failed and no responseReceived
/// event is triggered, which is the case for, e.g., CORS errors. This is also the correct status code
/// for cached requests, where the status in responseReceived is a 200 and this will be 304.
/// </param>
/// <param name="HeadersText">
/// Raw response header text as it was received over the wire. The raw text may not always be
/// available, such as in the case of HTTP/2 or QUIC.
/// </param>
/// <param name="CookiePartitionKey">
/// The cookie partition key that will be used to store partitioned cookies set in this response.
/// Only sent when partitioned cookies are enabled.
/// </param>
/// <param name="CookiePartitionKeyOpaque">
/// True if partitioned cookies are enabled, but the partition key is not serializable to string.
/// </param>
/// <param name="ExemptedCookies">
/// A list of cookies which should have been blocked by 3PCD but are exempted and stored from
/// the response with the corresponding reason.
/// </param>
public sealed record ResponseReceivedExtraInfoEventArgs(RequestId RequestId, ImmutableArray<BlockedSetCookieWithReason> BlockedCookies, global::System.Collections.Generic.IReadOnlyDictionary<string, string> Headers, IPAddressSpace ResourceIPAddressSpace, long StatusCode, string? HeadersText = null, CookiePartitionKey? CookiePartitionKey = null, bool? CookiePartitionKeyOpaque = null, ImmutableArray<ExemptedSetCookieWithReason>? ExemptedCookies = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired when 103 Early Hints headers is received in addition to the common response.
/// Not every responseReceived event will have an responseReceivedEarlyHints fired.
/// Only one responseReceivedEarlyHints may be fired for eached responseReceived event.
/// </summary>
/// <param name="RequestId">
/// Request identifier. Used to match this information to another responseReceived event.
/// </param>
/// <param name="Headers">
/// Raw response headers as they were received over the wire.
/// Duplicate headers in the response are represented as a single key with their values
/// concatentated using <b>\n</b> as the separator.
/// See also <b>headersText</b> that contains verbatim text for HTTP/1.*.
/// </param>
public sealed record ResponseReceivedEarlyHintsEventArgs(RequestId RequestId, global::System.Collections.Generic.IReadOnlyDictionary<string, string> Headers) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired exactly once for each Trust Token operation. Depending on
/// the type of the operation and whether the operation succeeded or
/// failed, the event is fired before the corresponding request was sent
/// or after the response was received.
/// </summary>
/// <param name="Status">
/// Detailed success or error status of the operation.
/// 'AlreadyExists' also signifies a successful operation, as the result
/// of the operation already exists und thus, the operation was abort
/// preemptively (e.g. a cache hit).
/// </param>
/// <param name="Type">
/// </param>
/// <param name="RequestId">
/// </param>
/// <param name="TopLevelOrigin">
/// Top level origin. The context in which the operation was attempted.
/// </param>
/// <param name="IssuerOrigin">
/// Origin of the issuer in case of a "Issuance" or "Redemption" operation.
/// </param>
/// <param name="IssuedTokenCount">
/// The number of obtained Trust Tokens on a successful "Issuance" operation.
/// </param>
public sealed record TrustTokenOperationDoneEventArgs(TrustTokenOperationDoneStatus Status, TrustTokenOperationType Type, RequestId RequestId, string? TopLevelOrigin = null, string? IssuerOrigin = null, long? IssuedTokenCount = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Fired once security policy has been updated.
/// </summary>
public sealed record PolicyUpdatedEventArgs() : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Is sent whenever a new report is added.
/// And after 'enableReportingApi' for all existing reports.
/// </summary>
/// <param name="Report">
/// </param>
public sealed record ReportingApiReportAddedEventArgs(ReportingApiReport Report) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// </summary>
/// <param name="Report">
/// </param>
public sealed record ReportingApiReportUpdatedEventArgs(ReportingApiReport Report) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// </summary>
/// <param name="Origin">
/// Origin of the document(s) which configured the endpoints.
/// </param>
/// <param name="Endpoints">
/// </param>
public sealed record ReportingApiEndpointsChangedForOriginEventArgs(string Origin, ImmutableArray<ReportingApiEndpoint> Endpoints) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Triggered when the initial set of device bound sessions is added.
/// </summary>
/// <param name="Sessions">
/// The device bound sessions.
/// </param>
public sealed record DeviceBoundSessionsAddedEventArgs(ImmutableArray<DeviceBoundSession> Sessions) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Triggered when a device bound session event occurs.
/// </summary>
/// <param name="EventId">
/// A unique identifier for this session event.
/// </param>
/// <param name="Site">
/// The site this session event is associated with.
/// </param>
/// <param name="Succeeded">
/// Whether this event was considered successful.
/// </param>
/// <param name="SessionId">
/// The session ID this event is associated with. May not be populated for
/// failed events.
/// </param>
/// <param name="CreationEventDetails">
/// The below are the different session event type details. Exactly one is populated.
/// </param>
/// <param name="RefreshEventDetails">
/// </param>
/// <param name="TerminationEventDetails">
/// </param>
/// <param name="ChallengeEventDetails">
/// </param>
public sealed record DeviceBoundSessionEventOccurredEventArgs(DeviceBoundSessionEventId EventId, string Site, bool Succeeded, string? SessionId = null, CreationEventDetails? CreationEventDetails = null, RefreshEventDetails? RefreshEventDetails = null, TerminationEventDetails? TerminationEventDetails = null, ChallengeEventDetails? ChallengeEventDetails = null) : OpenQA.Selenium.BiDi.EventArgs;

/// <summary>
/// Resource type as it was perceived by the rendering engine.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<ResourceType>))]
public enum ResourceType
{
    /// <summary>
    /// Corresponds to the <c>"Document"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Document")]
    Document,
    /// <summary>
    /// Corresponds to the <c>"Stylesheet"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Stylesheet")]
    Stylesheet,
    /// <summary>
    /// Corresponds to the <c>"Image"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Image")]
    Image,
    /// <summary>
    /// Corresponds to the <c>"Media"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Media")]
    Media,
    /// <summary>
    /// Corresponds to the <c>"Font"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Font")]
    Font,
    /// <summary>
    /// Corresponds to the <c>"Script"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Script")]
    Script,
    /// <summary>
    /// Corresponds to the <c>"TextTrack"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("TextTrack")]
    TextTrack,
    /// <summary>
    /// Corresponds to the <c>"XHR"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("XHR")]
    XHR,
    /// <summary>
    /// Corresponds to the <c>"Fetch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Fetch")]
    Fetch,
    /// <summary>
    /// Corresponds to the <c>"Prefetch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Prefetch")]
    Prefetch,
    /// <summary>
    /// Corresponds to the <c>"EventSource"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("EventSource")]
    EventSource,
    /// <summary>
    /// Corresponds to the <c>"WebSocket"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("WebSocket")]
    WebSocket,
    /// <summary>
    /// Corresponds to the <c>"Manifest"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Manifest")]
    Manifest,
    /// <summary>
    /// Corresponds to the <c>"SignedExchange"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SignedExchange")]
    SignedExchange,
    /// <summary>
    /// Corresponds to the <c>"Ping"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Ping")]
    Ping,
    /// <summary>
    /// Corresponds to the <c>"CSPViolationReport"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("CSPViolationReport")]
    CSPViolationReport,
    /// <summary>
    /// Corresponds to the <c>"Preflight"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Preflight")]
    Preflight,
    /// <summary>
    /// Corresponds to the <c>"FedCM"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FedCM")]
    FedCM,
    /// <summary>
    /// Corresponds to the <c>"EmailVerification"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("EmailVerification")]
    EmailVerification,
    /// <summary>
    /// Corresponds to the <c>"Other"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Other")]
    Other,
}

/// <summary>
/// Unique loader identifier.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.StringRemoteIdConverter<LoaderId>))]
public record LoaderId : IStringRemoteId
{
    string IStringRemoteId.Id { get; init; } = null!;
}

/// <summary>
/// Unique network request identifier.
/// Note that this does not identify individual HTTP requests that are part of
/// a network request.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.StringRemoteIdConverter<RequestId>))]
public record RequestId : IStringRemoteId
{
    string IStringRemoteId.Id { get; init; } = null!;
}

/// <summary>
/// Network level fetch failure reason.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<ErrorReason>))]
public enum ErrorReason
{
    /// <summary>
    /// Corresponds to the <c>"Failed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Failed")]
    Failed,
    /// <summary>
    /// Corresponds to the <c>"Aborted"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Aborted")]
    Aborted,
    /// <summary>
    /// Corresponds to the <c>"TimedOut"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("TimedOut")]
    TimedOut,
    /// <summary>
    /// Corresponds to the <c>"AccessDenied"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("AccessDenied")]
    AccessDenied,
    /// <summary>
    /// Corresponds to the <c>"ConnectionClosed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ConnectionClosed")]
    ConnectionClosed,
    /// <summary>
    /// Corresponds to the <c>"ConnectionReset"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ConnectionReset")]
    ConnectionReset,
    /// <summary>
    /// Corresponds to the <c>"ConnectionRefused"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ConnectionRefused")]
    ConnectionRefused,
    /// <summary>
    /// Corresponds to the <c>"ConnectionAborted"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ConnectionAborted")]
    ConnectionAborted,
    /// <summary>
    /// Corresponds to the <c>"ConnectionFailed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ConnectionFailed")]
    ConnectionFailed,
    /// <summary>
    /// Corresponds to the <c>"NameNotResolved"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NameNotResolved")]
    NameNotResolved,
    /// <summary>
    /// Corresponds to the <c>"InternetDisconnected"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InternetDisconnected")]
    InternetDisconnected,
    /// <summary>
    /// Corresponds to the <c>"AddressUnreachable"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("AddressUnreachable")]
    AddressUnreachable,
    /// <summary>
    /// Corresponds to the <c>"BlockedByClient"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("BlockedByClient")]
    BlockedByClient,
    /// <summary>
    /// Corresponds to the <c>"BlockedByResponse"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("BlockedByResponse")]
    BlockedByResponse,
}

/// <summary>
/// UTC time in seconds, counted from January 1, 1970.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.NumberRemoteIdConverter<TimeSinceEpoch>))]
public record TimeSinceEpoch : INumberRemoteId
{
    double INumberRemoteId.Id { get; init; }
}

/// <summary>
/// Monotonically increasing time in seconds since an arbitrary point in the past.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.NumberRemoteIdConverter<MonotonicTime>))]
public record MonotonicTime : INumberRemoteId
{
    double INumberRemoteId.Id { get; init; }
}

/// <summary>
/// Request / response headers as keys / values of JSON object.
/// </summary>

/// <summary>
/// The underlying connection technology that the browser is supposedly using.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<ConnectionType>))]
public enum ConnectionType
{
    /// <summary>
    /// Corresponds to the <c>"none"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("none")]
    None,
    /// <summary>
    /// Corresponds to the <c>"cellular2g"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("cellular2g")]
    Cellular2g,
    /// <summary>
    /// Corresponds to the <c>"cellular3g"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("cellular3g")]
    Cellular3g,
    /// <summary>
    /// Corresponds to the <c>"cellular4g"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("cellular4g")]
    Cellular4g,
    /// <summary>
    /// Corresponds to the <c>"bluetooth"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("bluetooth")]
    Bluetooth,
    /// <summary>
    /// Corresponds to the <c>"ethernet"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ethernet")]
    Ethernet,
    /// <summary>
    /// Corresponds to the <c>"wifi"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("wifi")]
    Wifi,
    /// <summary>
    /// Corresponds to the <c>"wimax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("wimax")]
    Wimax,
    /// <summary>
    /// Corresponds to the <c>"other"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("other")]
    Other,
}

/// <summary>
/// Represents the cookie's 'SameSite' status:
/// https://tools.ietf.org/html/draft-west-first-party-cookies
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<CookieSameSite>))]
public enum CookieSameSite
{
    /// <summary>
    /// Corresponds to the <c>"Strict"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Strict")]
    Strict,
    /// <summary>
    /// Corresponds to the <c>"Lax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Lax")]
    Lax,
    /// <summary>
    /// Corresponds to the <c>"None"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("None")]
    None,
}

/// <summary>
/// Represents the cookie's 'Priority' status:
/// https://tools.ietf.org/html/draft-west-cookie-priority-00
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<CookiePriority>))]
public enum CookiePriority
{
    /// <summary>
    /// Corresponds to the <c>"Low"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Low")]
    Low,
    /// <summary>
    /// Corresponds to the <c>"Medium"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Medium")]
    Medium,
    /// <summary>
    /// Corresponds to the <c>"High"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("High")]
    High,
}

/// <summary>
/// Represents the source scheme of the origin that originally set the cookie.
/// A value of "Unset" allows protocol clients to emulate legacy cookie scope for the scheme.
/// This is a temporary ability and it will be removed in the future.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<CookieSourceScheme>))]
public enum CookieSourceScheme
{
    /// <summary>
    /// Corresponds to the <c>"Unset"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Unset")]
    Unset,
    /// <summary>
    /// Corresponds to the <c>"NonSecure"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NonSecure")]
    NonSecure,
    /// <summary>
    /// Corresponds to the <c>"Secure"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Secure")]
    Secure,
}

/// <summary>
/// Timing information for the request.
/// </summary>
/// <param name="RequestTime">
/// Timing's requestTime is a baseline in seconds, while the other numbers are ticks in
/// milliseconds relatively to this requestTime.
/// </param>
/// <param name="ProxyStart">
/// Started resolving proxy.
/// </param>
/// <param name="ProxyEnd">
/// Finished resolving proxy.
/// </param>
/// <param name="DnsStart">
/// Started DNS address resolve.
/// </param>
/// <param name="DnsEnd">
/// Finished DNS address resolve.
/// </param>
/// <param name="ConnectStart">
/// Started connecting to the remote host.
/// </param>
/// <param name="ConnectEnd">
/// Connected to the remote host.
/// </param>
/// <param name="SslStart">
/// Started SSL handshake.
/// </param>
/// <param name="SslEnd">
/// Finished SSL handshake.
/// </param>
/// <param name="WorkerStart">
/// Started running ServiceWorker.
/// </param>
/// <param name="WorkerReady">
/// Finished Starting ServiceWorker.
/// </param>
/// <param name="WorkerFetchStart">
/// Started fetch event.
/// </param>
/// <param name="WorkerRespondWithSettled">
/// Settled fetch event respondWith promise.
/// </param>
/// <param name="SendStart">
/// Started sending request.
/// </param>
/// <param name="SendEnd">
/// Finished sending request.
/// </param>
/// <param name="PushStart">
/// Time the server started pushing request.
/// </param>
/// <param name="PushEnd">
/// Time the server finished pushing request.
/// </param>
/// <param name="ReceiveHeadersStart">
/// Started receiving response headers.
/// </param>
/// <param name="ReceiveHeadersEnd">
/// Finished receiving response headers.
/// </param>
public sealed record ResourceTiming(double RequestTime, double ProxyStart, double ProxyEnd, double DnsStart, double DnsEnd, double ConnectStart, double ConnectEnd, double SslStart, double SslEnd, double WorkerStart, double WorkerReady, double WorkerFetchStart, double WorkerRespondWithSettled, double SendStart, double SendEnd, double PushStart, double PushEnd, double ReceiveHeadersStart, double ReceiveHeadersEnd)
{
    /// <summary>
    /// Started ServiceWorker static routing source evaluation.
    /// </summary>
    public double? WorkerRouterEvaluationStart { get; init; }

    /// <summary>
    /// Started cache lookup when the source was evaluated to <b>cache</b>.
    /// </summary>
    public double? WorkerCacheLookupStart { get; init; }
}

/// <summary>
/// Loading priority of a resource request.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<ResourcePriority>))]
public enum ResourcePriority
{
    /// <summary>
    /// Corresponds to the <c>"VeryLow"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("VeryLow")]
    VeryLow,
    /// <summary>
    /// Corresponds to the <c>"Low"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Low")]
    Low,
    /// <summary>
    /// Corresponds to the <c>"Medium"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Medium")]
    Medium,
    /// <summary>
    /// Corresponds to the <c>"High"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("High")]
    High,
    /// <summary>
    /// Corresponds to the <c>"VeryHigh"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("VeryHigh")]
    VeryHigh,
}

/// <summary>
/// The render-blocking behavior of a resource request.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<RenderBlockingBehavior>))]
public enum RenderBlockingBehavior
{
    /// <summary>
    /// Corresponds to the <c>"Blocking"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Blocking")]
    Blocking,
    /// <summary>
    /// Corresponds to the <c>"InBodyParserBlocking"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InBodyParserBlocking")]
    InBodyParserBlocking,
    /// <summary>
    /// Corresponds to the <c>"NonBlocking"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NonBlocking")]
    NonBlocking,
    /// <summary>
    /// Corresponds to the <c>"NonBlockingDynamic"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NonBlockingDynamic")]
    NonBlockingDynamic,
    /// <summary>
    /// Corresponds to the <c>"PotentiallyBlocking"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PotentiallyBlocking")]
    PotentiallyBlocking,
}

/// <summary>
/// Post data entry for HTTP request
/// </summary>
public sealed record PostDataEntry()
{
    /// <summary>
    /// </summary>
    public string? Bytes { get; init; }
}

/// <summary>
/// HTTP request data.
/// </summary>
/// <param name="Url">
/// Request URL (without fragment).
/// </param>
/// <param name="Method">
/// HTTP request method.
/// </param>
/// <param name="Headers">
/// HTTP request headers.
/// </param>
/// <param name="InitialPriority">
/// Priority of the resource request at the time request is sent.
/// </param>
/// <param name="ReferrerPolicy">
/// The referrer policy of the request, as defined in https://www.w3.org/TR/referrer-policy/
/// </param>
public sealed record Request(string Url, string Method, global::System.Collections.Generic.IReadOnlyDictionary<string, string> Headers, ResourcePriority InitialPriority, RequestReferrerPolicy ReferrerPolicy)
{
    /// <summary>
    /// Fragment of the requested URL starting with hash, if present.
    /// </summary>
    public string? UrlFragment { get; init; }

    /// <summary>
    /// HTTP POST request data.
    /// Use postDataEntries instead.
    /// </summary>
    [global::System.Obsolete]
    public string? PostData { get; init; }

    /// <summary>
    /// True when the request has POST data. Note that postData might still be omitted when this flag is true when the data is too long.
    /// </summary>
    public bool? HasPostData { get; init; }

    /// <summary>
    /// Request body elements (post data broken into individual entries).
    /// </summary>
    public ImmutableArray<PostDataEntry>? PostDataEntries { get; init; }

    /// <summary>
    /// The mixed content type of the request.
    /// </summary>
    public Security.MixedContentType? MixedContentType { get; init; }

    /// <summary>
    /// Whether is loaded via link preload.
    /// </summary>
    public bool? IsLinkPreload { get; init; }

    /// <summary>
    /// Set for requests when the TrustToken API is used. Contains the parameters
    /// passed by the developer (e.g. via "fetch") as understood by the backend.
    /// </summary>
    public TrustTokenParams? TrustTokenParams { get; init; }

    /// <summary>
    /// True if this resource request is considered to be the 'same site' as the
    /// request corresponding to the main frame.
    /// </summary>
    public bool? IsSameSite { get; init; }

    /// <summary>
    /// True when the resource request is ad-related.
    /// </summary>
    public bool? IsAdRelated { get; init; }

    /// <summary>
    /// The provenance of an ad resource request, if it is ad-related and
    /// provenance is available.
    /// </summary>
    public AdProvenance? AdProvenance { get; init; }
}

/// <summary>
/// Details of a signed certificate timestamp (SCT).
/// </summary>
/// <param name="Status">
/// Validation status.
/// </param>
/// <param name="Origin">
/// Origin.
/// </param>
/// <param name="LogDescription">
/// Log name / description.
/// </param>
/// <param name="LogId">
/// Log ID.
/// </param>
/// <param name="Timestamp">
/// Issuance date. Unlike TimeSinceEpoch, this contains the number of
/// milliseconds since January 1, 1970, UTC, not the number of seconds.
/// </param>
/// <param name="HashAlgorithm">
/// Hash algorithm.
/// </param>
/// <param name="SignatureAlgorithm">
/// Signature algorithm.
/// </param>
/// <param name="SignatureData">
/// Signature data.
/// </param>
public sealed record SignedCertificateTimestamp(string Status, string Origin, string LogDescription, string LogId, double Timestamp, string HashAlgorithm, string SignatureAlgorithm, string SignatureData)
{
}

/// <summary>
/// Security details about a request.
/// </summary>
/// <param name="Protocol">
/// Protocol name (e.g. "TLS 1.2" or "QUIC").
/// </param>
/// <param name="KeyExchange">
/// Key Exchange used by the connection, or the empty string if not applicable.
/// </param>
/// <param name="Cipher">
/// Cipher name.
/// </param>
/// <param name="CertificateId">
/// Certificate ID value.
/// </param>
/// <param name="SubjectName">
/// Certificate subject name.
/// </param>
/// <param name="SanList">
/// Subject Alternative Name (SAN) DNS names and IP addresses.
/// </param>
/// <param name="Issuer">
/// Name of the issuing CA.
/// </param>
/// <param name="ValidFrom">
/// Certificate valid from date.
/// </param>
/// <param name="ValidTo">
/// Certificate valid to (expiration) date
/// </param>
/// <param name="SignedCertificateTimestampList">
/// List of signed certificate timestamps (SCTs).
/// </param>
/// <param name="CertificateTransparencyCompliance">
/// Whether the request complied with Certificate Transparency policy
/// </param>
/// <param name="EncryptedClientHello">
/// Whether the connection used Encrypted ClientHello
/// </param>
public sealed record SecurityDetails(string Protocol, string KeyExchange, string Cipher, Security.CertificateId CertificateId, string SubjectName, ImmutableArray<string> SanList, string Issuer, TimeSinceEpoch ValidFrom, TimeSinceEpoch ValidTo, ImmutableArray<SignedCertificateTimestamp> SignedCertificateTimestampList, CertificateTransparencyCompliance CertificateTransparencyCompliance, bool EncryptedClientHello)
{
    /// <summary>
    /// (EC)DH group used by the connection, if applicable.
    /// </summary>
    public string? KeyExchangeGroup { get; init; }

    /// <summary>
    /// TLS MAC. Note that AEAD ciphers do not have separate MACs.
    /// </summary>
    public string? Mac { get; init; }

    /// <summary>
    /// The signature algorithm used by the server in the TLS server signature,
    /// represented as a TLS SignatureScheme code point. Omitted if not
    /// applicable or not known.
    /// </summary>
    public long? ServerSignatureAlgorithm { get; init; }
}

/// <summary>
/// Whether the request complied with Certificate Transparency policy.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<CertificateTransparencyCompliance>))]
public enum CertificateTransparencyCompliance
{
    /// <summary>
    /// Corresponds to the <c>"unknown"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("unknown")]
    Unknown,
    /// <summary>
    /// Corresponds to the <c>"not-compliant"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("not-compliant")]
    NotCompliant,
    /// <summary>
    /// Corresponds to the <c>"compliant"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("compliant")]
    Compliant,
}

/// <summary>
/// The reason why request was blocked.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<BlockedReason>))]
public enum BlockedReason
{
    /// <summary>
    /// Corresponds to the <c>"other"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("other")]
    Other,
    /// <summary>
    /// Corresponds to the <c>"csp"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("csp")]
    Csp,
    /// <summary>
    /// Corresponds to the <c>"mixed-content"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("mixed-content")]
    MixedContent,
    /// <summary>
    /// Corresponds to the <c>"origin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("origin")]
    Origin,
    /// <summary>
    /// Corresponds to the <c>"inspector"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("inspector")]
    Inspector,
    /// <summary>
    /// Corresponds to the <c>"integrity"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("integrity")]
    Integrity,
    /// <summary>
    /// Corresponds to the <c>"subresource-filter"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("subresource-filter")]
    SubresourceFilter,
    /// <summary>
    /// Corresponds to the <c>"content-type"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("content-type")]
    ContentType,
    /// <summary>
    /// Corresponds to the <c>"coep-frame-resource-needs-coep-header"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("coep-frame-resource-needs-coep-header")]
    CoepFrameResourceNeedsCoepHeader,
    /// <summary>
    /// Corresponds to the <c>"coop-sandboxed-iframe-cannot-navigate-to-coop-page"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("coop-sandboxed-iframe-cannot-navigate-to-coop-page")]
    CoopSandboxedIframeCannotNavigateToCoopPage,
    /// <summary>
    /// Corresponds to the <c>"corp-not-same-origin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("corp-not-same-origin")]
    CorpNotSameOrigin,
    /// <summary>
    /// Corresponds to the <c>"corp-not-same-origin-after-defaulted-to-same-origin-by-coep"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("corp-not-same-origin-after-defaulted-to-same-origin-by-coep")]
    CorpNotSameOriginAfterDefaultedToSameOriginByCoep,
    /// <summary>
    /// Corresponds to the <c>"corp-not-same-origin-after-defaulted-to-same-origin-by-dip"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("corp-not-same-origin-after-defaulted-to-same-origin-by-dip")]
    CorpNotSameOriginAfterDefaultedToSameOriginByDip,
    /// <summary>
    /// Corresponds to the <c>"corp-not-same-origin-after-defaulted-to-same-origin-by-coep-and-dip"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("corp-not-same-origin-after-defaulted-to-same-origin-by-coep-and-dip")]
    CorpNotSameOriginAfterDefaultedToSameOriginByCoepAndDip,
    /// <summary>
    /// Corresponds to the <c>"corp-not-same-site"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("corp-not-same-site")]
    CorpNotSameSite,
    /// <summary>
    /// Corresponds to the <c>"sri-message-signature-mismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("sri-message-signature-mismatch")]
    SriMessageSignatureMismatch,
}

/// <summary>
/// The reason why request was blocked.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<CorsError>))]
public enum CorsError
{
    /// <summary>
    /// Corresponds to the <c>"DisallowedByMode"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("DisallowedByMode")]
    DisallowedByMode,
    /// <summary>
    /// Corresponds to the <c>"InvalidResponse"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidResponse")]
    InvalidResponse,
    /// <summary>
    /// Corresponds to the <c>"WildcardOriginNotAllowed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("WildcardOriginNotAllowed")]
    WildcardOriginNotAllowed,
    /// <summary>
    /// Corresponds to the <c>"MissingAllowOriginHeader"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("MissingAllowOriginHeader")]
    MissingAllowOriginHeader,
    /// <summary>
    /// Corresponds to the <c>"MultipleAllowOriginValues"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("MultipleAllowOriginValues")]
    MultipleAllowOriginValues,
    /// <summary>
    /// Corresponds to the <c>"InvalidAllowOriginValue"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidAllowOriginValue")]
    InvalidAllowOriginValue,
    /// <summary>
    /// Corresponds to the <c>"AllowOriginMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("AllowOriginMismatch")]
    AllowOriginMismatch,
    /// <summary>
    /// Corresponds to the <c>"InvalidAllowCredentials"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidAllowCredentials")]
    InvalidAllowCredentials,
    /// <summary>
    /// Corresponds to the <c>"CorsDisabledScheme"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("CorsDisabledScheme")]
    CorsDisabledScheme,
    /// <summary>
    /// Corresponds to the <c>"PreflightInvalidStatus"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightInvalidStatus")]
    PreflightInvalidStatus,
    /// <summary>
    /// Corresponds to the <c>"PreflightDisallowedRedirect"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightDisallowedRedirect")]
    PreflightDisallowedRedirect,
    /// <summary>
    /// Corresponds to the <c>"PreflightWildcardOriginNotAllowed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightWildcardOriginNotAllowed")]
    PreflightWildcardOriginNotAllowed,
    /// <summary>
    /// Corresponds to the <c>"PreflightMissingAllowOriginHeader"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightMissingAllowOriginHeader")]
    PreflightMissingAllowOriginHeader,
    /// <summary>
    /// Corresponds to the <c>"PreflightMultipleAllowOriginValues"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightMultipleAllowOriginValues")]
    PreflightMultipleAllowOriginValues,
    /// <summary>
    /// Corresponds to the <c>"PreflightInvalidAllowOriginValue"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightInvalidAllowOriginValue")]
    PreflightInvalidAllowOriginValue,
    /// <summary>
    /// Corresponds to the <c>"PreflightAllowOriginMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightAllowOriginMismatch")]
    PreflightAllowOriginMismatch,
    /// <summary>
    /// Corresponds to the <c>"PreflightInvalidAllowCredentials"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightInvalidAllowCredentials")]
    PreflightInvalidAllowCredentials,
    /// <summary>
    /// Corresponds to the <c>"PreflightMissingAllowExternal"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightMissingAllowExternal")]
    PreflightMissingAllowExternal,
    /// <summary>
    /// Corresponds to the <c>"PreflightInvalidAllowExternal"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreflightInvalidAllowExternal")]
    PreflightInvalidAllowExternal,
    /// <summary>
    /// Corresponds to the <c>"InvalidAllowMethodsPreflightResponse"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidAllowMethodsPreflightResponse")]
    InvalidAllowMethodsPreflightResponse,
    /// <summary>
    /// Corresponds to the <c>"InvalidAllowHeadersPreflightResponse"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidAllowHeadersPreflightResponse")]
    InvalidAllowHeadersPreflightResponse,
    /// <summary>
    /// Corresponds to the <c>"MethodDisallowedByPreflightResponse"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("MethodDisallowedByPreflightResponse")]
    MethodDisallowedByPreflightResponse,
    /// <summary>
    /// Corresponds to the <c>"HeaderDisallowedByPreflightResponse"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("HeaderDisallowedByPreflightResponse")]
    HeaderDisallowedByPreflightResponse,
    /// <summary>
    /// Corresponds to the <c>"RedirectContainsCredentials"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RedirectContainsCredentials")]
    RedirectContainsCredentials,
    /// <summary>
    /// Corresponds to the <c>"InsecureLocalNetwork"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InsecureLocalNetwork")]
    InsecureLocalNetwork,
    /// <summary>
    /// Corresponds to the <c>"InvalidLocalNetworkAccess"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidLocalNetworkAccess")]
    InvalidLocalNetworkAccess,
    /// <summary>
    /// Corresponds to the <c>"NoCorsRedirectModeNotFollow"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NoCorsRedirectModeNotFollow")]
    NoCorsRedirectModeNotFollow,
    /// <summary>
    /// Corresponds to the <c>"LocalNetworkAccessPermissionDenied"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("LocalNetworkAccessPermissionDenied")]
    LocalNetworkAccessPermissionDenied,
}

/// <summary>
/// </summary>
/// <param name="CorsError">
/// </param>
/// <param name="FailedParameter">
/// </param>
public sealed record CorsErrorStatus(CorsError CorsError, string FailedParameter)
{
}

/// <summary>
/// Source of serviceworker response.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<ServiceWorkerResponseSource>))]
public enum ServiceWorkerResponseSource
{
    /// <summary>
    /// Corresponds to the <c>"cache-storage"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("cache-storage")]
    CacheStorage,
    /// <summary>
    /// Corresponds to the <c>"http-cache"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("http-cache")]
    HttpCache,
    /// <summary>
    /// Corresponds to the <c>"fallback-code"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("fallback-code")]
    FallbackCode,
    /// <summary>
    /// Corresponds to the <c>"network"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("network")]
    Network,
}

/// <summary>
/// Determines what type of Trust Token operation is executed and
/// depending on the type, some additional parameters. The values
/// are specified in third_party/blink/renderer/core/fetch/trust_token.idl.
/// </summary>
/// <param name="Operation">
/// </param>
/// <param name="RefreshPolicy">
/// Only set for "token-redemption" operation and determine whether
/// to request a fresh SRR or use a still valid cached SRR.
/// </param>
public sealed record TrustTokenParams(TrustTokenOperationType Operation, TrustTokenParamsRefreshPolicy RefreshPolicy)
{
    /// <summary>
    /// Origins of issuers from whom to request tokens or redemption
    /// records.
    /// </summary>
    public ImmutableArray<string>? Issuers { get; init; }
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<TrustTokenOperationType>))]
public enum TrustTokenOperationType
{
    /// <summary>
    /// Corresponds to the <c>"Issuance"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Issuance")]
    Issuance,
    /// <summary>
    /// Corresponds to the <c>"Redemption"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Redemption")]
    Redemption,
    /// <summary>
    /// Corresponds to the <c>"Signing"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Signing")]
    Signing,
}

/// <summary>
/// The reason why Chrome uses a specific transport protocol for HTTP semantics.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<AlternateProtocolUsage>))]
public enum AlternateProtocolUsage
{
    /// <summary>
    /// Corresponds to the <c>"alternativeJobWonWithoutRace"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("alternativeJobWonWithoutRace")]
    AlternativeJobWonWithoutRace,
    /// <summary>
    /// Corresponds to the <c>"alternativeJobWonRace"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("alternativeJobWonRace")]
    AlternativeJobWonRace,
    /// <summary>
    /// Corresponds to the <c>"mainJobWonRace"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("mainJobWonRace")]
    MainJobWonRace,
    /// <summary>
    /// Corresponds to the <c>"mappingMissing"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("mappingMissing")]
    MappingMissing,
    /// <summary>
    /// Corresponds to the <c>"broken"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("broken")]
    Broken,
    /// <summary>
    /// Corresponds to the <c>"dnsAlpnH3JobWonWithoutRace"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("dnsAlpnH3JobWonWithoutRace")]
    DnsAlpnH3JobWonWithoutRace,
    /// <summary>
    /// Corresponds to the <c>"dnsAlpnH3JobWonRace"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("dnsAlpnH3JobWonRace")]
    DnsAlpnH3JobWonRace,
    /// <summary>
    /// Corresponds to the <c>"unspecifiedReason"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("unspecifiedReason")]
    UnspecifiedReason,
}

/// <summary>
/// Source of service worker router.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<ServiceWorkerRouterSource>))]
public enum ServiceWorkerRouterSource
{
    /// <summary>
    /// Corresponds to the <c>"network"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("network")]
    Network,
    /// <summary>
    /// Corresponds to the <c>"cache"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("cache")]
    Cache,
    /// <summary>
    /// Corresponds to the <c>"fetch-event"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("fetch-event")]
    FetchEvent,
    /// <summary>
    /// Corresponds to the <c>"race-network-and-fetch-handler"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("race-network-and-fetch-handler")]
    RaceNetworkAndFetchHandler,
    /// <summary>
    /// Corresponds to the <c>"race-network-and-cache"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("race-network-and-cache")]
    RaceNetworkAndCache,
}

/// <summary>
/// </summary>
public sealed record ServiceWorkerRouterInfo()
{
    /// <summary>
    /// ID of the rule matched. If there is a matched rule, this field will
    /// be set, otherwiser no value will be set.
    /// </summary>
    public long? RuleIdMatched { get; init; }

    /// <summary>
    /// The router source of the matched rule. If there is a matched rule, this
    /// field will be set, otherwise no value will be set.
    /// </summary>
    public ServiceWorkerRouterSource? MatchedSourceType { get; init; }

    /// <summary>
    /// The actual router source used.
    /// </summary>
    public ServiceWorkerRouterSource? ActualSourceType { get; init; }
}

/// <summary>
/// HTTP response data.
/// </summary>
/// <param name="Url">
/// Response URL. This URL can be different from CachedResource.url in case of redirect.
/// </param>
/// <param name="Status">
/// HTTP response status code.
/// </param>
/// <param name="StatusText">
/// HTTP response status text.
/// </param>
/// <param name="Headers">
/// HTTP response headers.
/// </param>
/// <param name="MimeType">
/// Resource mimeType as determined by the browser.
/// </param>
/// <param name="Charset">
/// Resource charset as determined by the browser (if applicable).
/// </param>
/// <param name="ConnectionReused">
/// Specifies whether physical connection was actually reused for this request.
/// </param>
/// <param name="ConnectionId">
/// Physical connection id that was actually used for this request.
/// </param>
/// <param name="EncodedDataLength">
/// Total number of bytes received for this request so far.
/// </param>
/// <param name="SecurityState">
/// Security state of the request resource.
/// </param>
public sealed record Response(string Url, long Status, string StatusText, global::System.Collections.Generic.IReadOnlyDictionary<string, string> Headers, string MimeType, string Charset, bool ConnectionReused, double ConnectionId, double EncodedDataLength, Security.SecurityState SecurityState)
{
    /// <summary>
    /// HTTP response headers text. This has been replaced by the headers in Network.responseReceivedExtraInfo.
    /// </summary>
    [global::System.Obsolete]
    public string? HeadersText { get; init; }

    /// <summary>
    /// Refined HTTP request headers that were actually transmitted over the network.
    /// </summary>
    public global::System.Collections.Generic.IReadOnlyDictionary<string, string>? RequestHeaders { get; init; }

    /// <summary>
    /// HTTP request headers text. This has been replaced by the headers in Network.requestWillBeSentExtraInfo.
    /// </summary>
    [global::System.Obsolete]
    public string? RequestHeadersText { get; init; }

    /// <summary>
    /// Remote IP address.
    /// </summary>
    public string? RemoteIPAddress { get; init; }

    /// <summary>
    /// Remote port.
    /// </summary>
    public long? RemotePort { get; init; }

    /// <summary>
    /// Specifies that the request was served from the disk cache.
    /// </summary>
    public bool? FromDiskCache { get; init; }

    /// <summary>
    /// Specifies that the request was served from the ServiceWorker.
    /// </summary>
    public bool? FromServiceWorker { get; init; }

    /// <summary>
    /// Specifies that the request was served from the prefetch cache.
    /// </summary>
    public bool? FromPrefetchCache { get; init; }

    /// <summary>
    /// Specifies that the request was served from the prefetch cache.
    /// </summary>
    public bool? FromEarlyHints { get; init; }

    /// <summary>
    /// Information about how ServiceWorker Static Router API was used. If this
    /// field is set with <b>matchedSourceType</b> field, a matching rule is found.
    /// If this field is set without <b>matchedSource</b>, no matching rule is found.
    /// Otherwise, the API is not used.
    /// </summary>
    public ServiceWorkerRouterInfo? ServiceWorkerRouterInfo { get; init; }

    /// <summary>
    /// Timing information for the given request.
    /// </summary>
    public ResourceTiming? Timing { get; init; }

    /// <summary>
    /// Response source of response from ServiceWorker.
    /// </summary>
    public ServiceWorkerResponseSource? ServiceWorkerResponseSource { get; init; }

    /// <summary>
    /// The time at which the returned response was generated.
    /// </summary>
    public TimeSinceEpoch? ResponseTime { get; init; }

    /// <summary>
    /// Cache Storage Cache Name.
    /// </summary>
    public string? CacheStorageCacheName { get; init; }

    /// <summary>
    /// Protocol used to fetch this request.
    /// </summary>
    public string? Protocol { get; init; }

    /// <summary>
    /// The reason why Chrome uses a specific transport protocol for HTTP semantics.
    /// </summary>
    public AlternateProtocolUsage? AlternateProtocolUsage { get; init; }

    /// <summary>
    /// Security details for the request.
    /// </summary>
    public SecurityDetails? SecurityDetails { get; init; }
}

/// <summary>
/// WebSocket request data.
/// </summary>
/// <param name="Headers">
/// HTTP request headers.
/// </param>
public sealed record WebSocketRequest(global::System.Collections.Generic.IReadOnlyDictionary<string, string> Headers)
{
}

/// <summary>
/// WebSocket response data.
/// </summary>
/// <param name="Status">
/// HTTP response status code.
/// </param>
/// <param name="StatusText">
/// HTTP response status text.
/// </param>
/// <param name="Headers">
/// HTTP response headers.
/// </param>
public sealed record WebSocketResponse(long Status, string StatusText, global::System.Collections.Generic.IReadOnlyDictionary<string, string> Headers)
{
    /// <summary>
    /// HTTP response headers text.
    /// </summary>
    public string? HeadersText { get; init; }

    /// <summary>
    /// HTTP request headers.
    /// </summary>
    public global::System.Collections.Generic.IReadOnlyDictionary<string, string>? RequestHeaders { get; init; }

    /// <summary>
    /// HTTP request headers text.
    /// </summary>
    public string? RequestHeadersText { get; init; }
}

/// <summary>
/// WebSocket message data. This represents an entire WebSocket message, not just a fragmented frame as the name suggests.
/// </summary>
/// <param name="Opcode">
/// WebSocket message opcode.
/// </param>
/// <param name="Mask">
/// WebSocket message mask.
/// </param>
/// <param name="PayloadData">
/// WebSocket message payload data.
/// If the opcode is 1, this is a text message and payloadData is a UTF-8 string.
/// If the opcode isn't 1, then payloadData is a base64 encoded string representing binary data.
/// </param>
public sealed record WebSocketFrame(double Opcode, bool Mask, string PayloadData)
{
}

/// <summary>
/// Information about the cached resource.
/// </summary>
/// <param name="Url">
/// Resource URL. This is the url of the original network request.
/// </param>
/// <param name="Type">
/// Type of this resource.
/// </param>
/// <param name="BodySize">
/// Cached response body size.
/// </param>
public sealed record CachedResource(string Url, ResourceType Type, double BodySize)
{
    /// <summary>
    /// Cached response data.
    /// </summary>
    public Response? Response { get; init; }
}

/// <summary>
/// Information about the request initiator.
/// </summary>
/// <param name="Type">
/// Type of this initiator.
/// </param>
public sealed record Initiator(InitiatorType Type)
{
    /// <summary>
    /// Initiator JavaScript stack trace, set for Script only.
    /// Requires the Debugger domain to be enabled.
    /// </summary>
    public Runtime.StackTrace? Stack { get; init; }

    /// <summary>
    /// Initiator URL, set for Parser type or for Script type (when script is importing module) or for SignedExchange type.
    /// </summary>
    public string? Url { get; init; }

    /// <summary>
    /// Initiator line number, set for Parser type or for Script type (when script is importing
    /// module) (0-based).
    /// </summary>
    public double? LineNumber { get; init; }

    /// <summary>
    /// Initiator column number, set for Parser type or for Script type (when script is importing
    /// module) (0-based).
    /// </summary>
    public double? ColumnNumber { get; init; }

    /// <summary>
    /// Set if another request triggered this request (e.g. preflight).
    /// </summary>
    public RequestId? RequestId { get; init; }
}

/// <summary>
/// cookiePartitionKey object
/// The representation of the components of the key that are created by the cookiePartitionKey class contained in net/cookies/cookie_partition_key.h.
/// </summary>
/// <param name="TopLevelSite">
/// The site of the top-level URL the browser was visiting at the start
/// of the request to the endpoint that set the cookie.
/// </param>
/// <param name="HasCrossSiteAncestor">
/// Indicates if the cookie has any ancestors that are cross-site to the topLevelSite.
/// </param>
public sealed record CookiePartitionKey(string TopLevelSite, bool HasCrossSiteAncestor)
{
}

/// <summary>
/// Cookie object
/// </summary>
/// <param name="Name">
/// Cookie name.
/// </param>
/// <param name="Value">
/// Cookie value.
/// </param>
/// <param name="Domain">
/// Cookie domain.
/// </param>
/// <param name="Path">
/// Cookie path.
/// </param>
/// <param name="Expires">
/// Cookie expiration date as the number of seconds since the UNIX epoch.
/// The value is set to -1 if the expiry date is not set.
/// The value is set to 0 for cookies with the earliest representable
/// expiration time (e.g. Max-Age &lt;= 0).
/// </param>
/// <param name="Size">
/// Cookie size.
/// </param>
/// <param name="HttpOnly">
/// True if cookie is http-only.
/// </param>
/// <param name="Secure">
/// True if cookie is secure.
/// </param>
/// <param name="Session">
/// True in case of session cookie.
/// </param>
/// <param name="Priority">
/// Cookie Priority
/// </param>
/// <param name="SourceScheme">
/// Cookie source scheme type.
/// </param>
/// <param name="SourcePort">
/// Cookie source port. Valid values are {-1, [1, 65535]}, -1 indicates an unspecified port.
/// An unspecified port value allows protocol clients to emulate legacy cookie scope for the port.
/// This is a temporary ability and it will be removed in the future.
/// </param>
public sealed record Cookie(string Name, string Value, string Domain, string Path, double Expires, long Size, bool HttpOnly, bool Secure, bool Session, CookiePriority Priority, CookieSourceScheme SourceScheme, long SourcePort)
{
    /// <summary>
    /// Cookie SameSite type.
    /// </summary>
    public CookieSameSite? SameSite { get; init; }

    /// <summary>
    /// Cookie partition key.
    /// </summary>
    public CookiePartitionKey? PartitionKey { get; init; }

    /// <summary>
    /// True if cookie partition key is opaque.
    /// </summary>
    public bool? PartitionKeyOpaque { get; init; }
}

/// <summary>
/// Types of reasons why a cookie may not be stored from a response.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<SetCookieBlockedReason>))]
public enum SetCookieBlockedReason
{
    /// <summary>
    /// Corresponds to the <c>"SecureOnly"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SecureOnly")]
    SecureOnly,
    /// <summary>
    /// Corresponds to the <c>"SameSiteStrict"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameSiteStrict")]
    SameSiteStrict,
    /// <summary>
    /// Corresponds to the <c>"SameSiteLax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameSiteLax")]
    SameSiteLax,
    /// <summary>
    /// Corresponds to the <c>"SameSiteUnspecifiedTreatedAsLax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameSiteUnspecifiedTreatedAsLax")]
    SameSiteUnspecifiedTreatedAsLax,
    /// <summary>
    /// Corresponds to the <c>"SameSiteNoneInsecure"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameSiteNoneInsecure")]
    SameSiteNoneInsecure,
    /// <summary>
    /// Corresponds to the <c>"UserPreferences"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("UserPreferences")]
    UserPreferences,
    /// <summary>
    /// Corresponds to the <c>"ThirdPartyPhaseout"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ThirdPartyPhaseout")]
    ThirdPartyPhaseout,
    /// <summary>
    /// Corresponds to the <c>"SyntaxError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SyntaxError")]
    SyntaxError,
    /// <summary>
    /// Corresponds to the <c>"SchemeNotSupported"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SchemeNotSupported")]
    SchemeNotSupported,
    /// <summary>
    /// Corresponds to the <c>"OverwriteSecure"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("OverwriteSecure")]
    OverwriteSecure,
    /// <summary>
    /// Corresponds to the <c>"InvalidDomain"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidDomain")]
    InvalidDomain,
    /// <summary>
    /// Corresponds to the <c>"InvalidPrefix"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidPrefix")]
    InvalidPrefix,
    /// <summary>
    /// Corresponds to the <c>"UnknownError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("UnknownError")]
    UnknownError,
    /// <summary>
    /// Corresponds to the <c>"SchemefulSameSiteStrict"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SchemefulSameSiteStrict")]
    SchemefulSameSiteStrict,
    /// <summary>
    /// Corresponds to the <c>"SchemefulSameSiteLax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SchemefulSameSiteLax")]
    SchemefulSameSiteLax,
    /// <summary>
    /// Corresponds to the <c>"SchemefulSameSiteUnspecifiedTreatedAsLax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SchemefulSameSiteUnspecifiedTreatedAsLax")]
    SchemefulSameSiteUnspecifiedTreatedAsLax,
    /// <summary>
    /// Corresponds to the <c>"NameValuePairExceedsMaxSize"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NameValuePairExceedsMaxSize")]
    NameValuePairExceedsMaxSize,
    /// <summary>
    /// Corresponds to the <c>"DisallowedCharacter"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("DisallowedCharacter")]
    DisallowedCharacter,
    /// <summary>
    /// Corresponds to the <c>"NoCookieContent"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NoCookieContent")]
    NoCookieContent,
}

/// <summary>
/// Types of reasons why a cookie may not be sent with a request.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<CookieBlockedReason>))]
public enum CookieBlockedReason
{
    /// <summary>
    /// Corresponds to the <c>"SecureOnly"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SecureOnly")]
    SecureOnly,
    /// <summary>
    /// Corresponds to the <c>"NotOnPath"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NotOnPath")]
    NotOnPath,
    /// <summary>
    /// Corresponds to the <c>"DomainMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("DomainMismatch")]
    DomainMismatch,
    /// <summary>
    /// Corresponds to the <c>"SameSiteStrict"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameSiteStrict")]
    SameSiteStrict,
    /// <summary>
    /// Corresponds to the <c>"SameSiteLax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameSiteLax")]
    SameSiteLax,
    /// <summary>
    /// Corresponds to the <c>"SameSiteUnspecifiedTreatedAsLax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameSiteUnspecifiedTreatedAsLax")]
    SameSiteUnspecifiedTreatedAsLax,
    /// <summary>
    /// Corresponds to the <c>"SameSiteNoneInsecure"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameSiteNoneInsecure")]
    SameSiteNoneInsecure,
    /// <summary>
    /// Corresponds to the <c>"UserPreferences"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("UserPreferences")]
    UserPreferences,
    /// <summary>
    /// Corresponds to the <c>"ThirdPartyPhaseout"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ThirdPartyPhaseout")]
    ThirdPartyPhaseout,
    /// <summary>
    /// Corresponds to the <c>"UnknownError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("UnknownError")]
    UnknownError,
    /// <summary>
    /// Corresponds to the <c>"SchemefulSameSiteStrict"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SchemefulSameSiteStrict")]
    SchemefulSameSiteStrict,
    /// <summary>
    /// Corresponds to the <c>"SchemefulSameSiteLax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SchemefulSameSiteLax")]
    SchemefulSameSiteLax,
    /// <summary>
    /// Corresponds to the <c>"SchemefulSameSiteUnspecifiedTreatedAsLax"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SchemefulSameSiteUnspecifiedTreatedAsLax")]
    SchemefulSameSiteUnspecifiedTreatedAsLax,
    /// <summary>
    /// Corresponds to the <c>"NameValuePairExceedsMaxSize"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NameValuePairExceedsMaxSize")]
    NameValuePairExceedsMaxSize,
    /// <summary>
    /// Corresponds to the <c>"PortMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PortMismatch")]
    PortMismatch,
    /// <summary>
    /// Corresponds to the <c>"SchemeMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SchemeMismatch")]
    SchemeMismatch,
    /// <summary>
    /// Corresponds to the <c>"AnonymousContext"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("AnonymousContext")]
    AnonymousContext,
}

/// <summary>
/// Types of reasons why a cookie should have been blocked by 3PCD but is exempted for the request.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<CookieExemptionReason>))]
public enum CookieExemptionReason
{
    /// <summary>
    /// Corresponds to the <c>"None"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("None")]
    None,
    /// <summary>
    /// Corresponds to the <c>"UserSetting"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("UserSetting")]
    UserSetting,
    /// <summary>
    /// Corresponds to the <c>"EnterprisePolicy"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("EnterprisePolicy")]
    EnterprisePolicy,
    /// <summary>
    /// Corresponds to the <c>"StorageAccess"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("StorageAccess")]
    StorageAccess,
    /// <summary>
    /// Corresponds to the <c>"TopLevelStorageAccess"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("TopLevelStorageAccess")]
    TopLevelStorageAccess,
    /// <summary>
    /// Corresponds to the <c>"Scheme"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Scheme")]
    Scheme,
    /// <summary>
    /// Corresponds to the <c>"SameSiteNoneCookiesInSandbox"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameSiteNoneCookiesInSandbox")]
    SameSiteNoneCookiesInSandbox,
}

/// <summary>
/// A cookie which was not stored from a response with the corresponding reason.
/// </summary>
/// <param name="BlockedReasons">
/// The reason(s) this cookie was blocked.
/// </param>
/// <param name="CookieLine">
/// The string representing this individual cookie as it would appear in the header.
/// This is not the entire "cookie" or "set-cookie" header which could have multiple cookies.
/// </param>
public sealed record BlockedSetCookieWithReason(ImmutableArray<SetCookieBlockedReason> BlockedReasons, string CookieLine)
{
    /// <summary>
    /// The cookie object which represents the cookie which was not stored. It is optional because
    /// sometimes complete cookie information is not available, such as in the case of parsing
    /// errors.
    /// </summary>
    public Cookie? Cookie { get; init; }
}

/// <summary>
/// A cookie should have been blocked by 3PCD but is exempted and stored from a response with the
/// corresponding reason. A cookie could only have at most one exemption reason.
/// </summary>
/// <param name="ExemptionReason">
/// The reason the cookie was exempted.
/// </param>
/// <param name="CookieLine">
/// The string representing this individual cookie as it would appear in the header.
/// </param>
/// <param name="Cookie">
/// The cookie object representing the cookie.
/// </param>
public sealed record ExemptedSetCookieWithReason(CookieExemptionReason ExemptionReason, string CookieLine, Cookie Cookie)
{
}

/// <summary>
/// A cookie associated with the request which may or may not be sent with it.
/// Includes the cookies itself and reasons for blocking or exemption.
/// </summary>
/// <param name="Cookie">
/// The cookie object representing the cookie which was not sent.
/// </param>
/// <param name="BlockedReasons">
/// The reason(s) the cookie was blocked. If empty means the cookie is included.
/// </param>
public sealed record AssociatedCookie(Cookie Cookie, ImmutableArray<CookieBlockedReason> BlockedReasons)
{
    /// <summary>
    /// The reason the cookie should have been blocked by 3PCD but is exempted. A cookie could
    /// only have at most one exemption reason.
    /// </summary>
    public CookieExemptionReason? ExemptionReason { get; init; }
}

/// <summary>
/// Cookie parameter object
/// </summary>
/// <param name="Name">
/// Cookie name.
/// </param>
/// <param name="Value">
/// Cookie value.
/// </param>
public sealed record CookieParam(string Name, string Value)
{
    /// <summary>
    /// The request-URI to associate with the setting of the cookie. This value can affect the
    /// default domain, path, source port, and source scheme values of the created cookie.
    /// </summary>
    public string? Url { get; init; }

    /// <summary>
    /// Cookie domain.
    /// </summary>
    public string? Domain { get; init; }

    /// <summary>
    /// Cookie path.
    /// </summary>
    public string? Path { get; init; }

    /// <summary>
    /// True if cookie is secure.
    /// </summary>
    public bool? Secure { get; init; }

    /// <summary>
    /// True if cookie is http-only.
    /// </summary>
    public bool? HttpOnly { get; init; }

    /// <summary>
    /// Cookie SameSite type.
    /// </summary>
    public CookieSameSite? SameSite { get; init; }

    /// <summary>
    /// Cookie expiration date, session cookie if not set
    /// </summary>
    public TimeSinceEpoch? Expires { get; init; }

    /// <summary>
    /// Cookie Priority.
    /// </summary>
    public CookiePriority? Priority { get; init; }

    /// <summary>
    /// Cookie source scheme type.
    /// </summary>
    public CookieSourceScheme? SourceScheme { get; init; }

    /// <summary>
    /// Cookie source port. Valid values are {-1, [1, 65535]}, -1 indicates an unspecified port.
    /// An unspecified port value allows protocol clients to emulate legacy cookie scope for the port.
    /// This is a temporary ability and it will be removed in the future.
    /// </summary>
    public long? SourcePort { get; init; }

    /// <summary>
    /// Cookie partition key. If not set, the cookie will be set as not partitioned.
    /// </summary>
    public CookiePartitionKey? PartitionKey { get; init; }
}

/// <summary>
/// Authorization challenge for HTTP status code 401 or 407.
/// </summary>
/// <param name="Origin">
/// Origin of the challenger.
/// </param>
/// <param name="Scheme">
/// The authentication scheme used, such as basic or digest
/// </param>
/// <param name="Realm">
/// The realm of the challenge. May be empty.
/// </param>
public sealed record AuthChallenge(string Origin, string Scheme, string Realm)
{
    /// <summary>
    /// Source of the authentication challenge.
    /// </summary>
    public AuthChallengeSource? Source { get; init; }
}

/// <summary>
/// Response to an AuthChallenge.
/// </summary>
/// <param name="Response">
/// The decision on what to do in response to the authorization challenge.  Default means
/// deferring to the default behavior of the net stack, which will likely either the Cancel
/// authentication or display a popup dialog box.
/// </param>
public sealed record AuthChallengeResponse(AuthChallengeResponseResponse Response)
{
    /// <summary>
    /// The username to provide, possibly empty. Should only be set if response is
    /// ProvideCredentials.
    /// </summary>
    public string? Username { get; init; }

    /// <summary>
    /// The password to provide, possibly empty. Should only be set if response is
    /// ProvideCredentials.
    /// </summary>
    public string? Password { get; init; }
}

/// <summary>
/// Information about a signed exchange signature.
/// https://wicg.github.io/webpackage/draft-yasskin-httpbis-origin-signed-exchanges-impl.html#rfc.section.3.1
/// </summary>
/// <param name="Label">
/// Signed exchange signature label.
/// </param>
/// <param name="Signature">
/// The hex string of signed exchange signature.
/// </param>
/// <param name="Integrity">
/// Signed exchange signature integrity.
/// </param>
/// <param name="ValidityUrl">
/// Signed exchange signature validity Url.
/// </param>
/// <param name="Date">
/// Signed exchange signature date.
/// </param>
/// <param name="Expires">
/// Signed exchange signature expires.
/// </param>
public sealed record SignedExchangeSignature(string Label, string Signature, string Integrity, string ValidityUrl, long Date, long Expires)
{
    /// <summary>
    /// Signed exchange signature cert Url.
    /// </summary>
    public string? CertUrl { get; init; }

    /// <summary>
    /// The hex string of signed exchange signature cert sha256.
    /// </summary>
    public string? CertSha256 { get; init; }

    /// <summary>
    /// The encoded certificates.
    /// </summary>
    public ImmutableArray<string>? Certificates { get; init; }
}

/// <summary>
/// Information about a signed exchange header.
/// https://wicg.github.io/webpackage/draft-yasskin-httpbis-origin-signed-exchanges-impl.html#cbor-representation
/// </summary>
/// <param name="RequestUrl">
/// Signed exchange request URL.
/// </param>
/// <param name="ResponseCode">
/// Signed exchange response code.
/// </param>
/// <param name="ResponseHeaders">
/// Signed exchange response headers.
/// </param>
/// <param name="Signatures">
/// Signed exchange response signature.
/// </param>
/// <param name="HeaderIntegrity">
/// Signed exchange header integrity hash in the form of <b>sha256-&lt;base64-hash-value&gt;</b>.
/// </param>
public sealed record SignedExchangeHeader(string RequestUrl, long ResponseCode, global::System.Collections.Generic.IReadOnlyDictionary<string, string> ResponseHeaders, ImmutableArray<SignedExchangeSignature> Signatures, string HeaderIntegrity)
{
}

/// <summary>
/// Field type for a signed exchange related error.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<SignedExchangeErrorField>))]
public enum SignedExchangeErrorField
{
    /// <summary>
    /// Corresponds to the <c>"signatureSig"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("signatureSig")]
    SignatureSig,
    /// <summary>
    /// Corresponds to the <c>"signatureIntegrity"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("signatureIntegrity")]
    SignatureIntegrity,
    /// <summary>
    /// Corresponds to the <c>"signatureCertUrl"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("signatureCertUrl")]
    SignatureCertUrl,
    /// <summary>
    /// Corresponds to the <c>"signatureCertSha256"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("signatureCertSha256")]
    SignatureCertSha256,
    /// <summary>
    /// Corresponds to the <c>"signatureValidityUrl"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("signatureValidityUrl")]
    SignatureValidityUrl,
    /// <summary>
    /// Corresponds to the <c>"signatureTimestamps"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("signatureTimestamps")]
    SignatureTimestamps,
}

/// <summary>
/// Information about a signed exchange response.
/// </summary>
/// <param name="Message">
/// Error message.
/// </param>
public sealed record SignedExchangeError(string Message)
{
    /// <summary>
    /// The index of the signature which caused the error.
    /// </summary>
    public long? SignatureIndex { get; init; }

    /// <summary>
    /// The field which caused the error.
    /// </summary>
    public SignedExchangeErrorField? ErrorField { get; init; }
}

/// <summary>
/// Information about a signed exchange response.
/// </summary>
/// <param name="OuterResponse">
/// The outer response of signed HTTP exchange which was received from network.
/// </param>
/// <param name="HasExtraInfo">
/// Whether network response for the signed exchange was accompanied by
/// extra headers.
/// </param>
public sealed record SignedExchangeInfo(Response OuterResponse, bool HasExtraInfo)
{
    /// <summary>
    /// Information about the signed exchange header.
    /// </summary>
    public SignedExchangeHeader? Header { get; init; }

    /// <summary>
    /// Security details for the signed exchange header.
    /// </summary>
    public SecurityDetails? SecurityDetails { get; init; }

    /// <summary>
    /// Errors occurred while handling the signed exchange.
    /// </summary>
    public ImmutableArray<SignedExchangeError>? Errors { get; init; }
}

/// <summary>
/// </summary>
/// <param name="UrlPattern">
/// Only matching requests will be affected by these conditions. Patterns use the URLPattern constructor string
/// syntax (https://urlpattern.spec.whatwg.org/) and must be absolute. If the pattern is empty, all requests are
/// matched (including p2p connections).
/// </param>
/// <param name="Latency">
/// Minimum latency from request sent to response headers received (ms).
/// </param>
/// <param name="DownloadThroughput">
/// Maximal aggregated download throughput (bytes/sec). -1 disables download throttling.
/// </param>
/// <param name="UploadThroughput">
/// Maximal aggregated upload throughput (bytes/sec).  -1 disables upload throttling.
/// </param>
public sealed record NetworkConditions(string UrlPattern, double Latency, double DownloadThroughput, double UploadThroughput)
{
    /// <summary>
    /// Connection type if known.
    /// </summary>
    public ConnectionType? ConnectionType { get; init; }

    /// <summary>
    /// WebRTC packet loss (percent, 0-100). 0 disables packet loss emulation, 100 drops all the packets.
    /// </summary>
    public double? PacketLoss { get; init; }

    /// <summary>
    /// WebRTC packet queue length (packet). 0 removes any queue length limitations.
    /// </summary>
    public long? PacketQueueLength { get; init; }

    /// <summary>
    /// WebRTC packetReordering feature.
    /// </summary>
    public bool? PacketReordering { get; init; }

    /// <summary>
    /// True to emulate internet disconnection.
    /// </summary>
    public bool? Offline { get; init; }
}

/// <summary>
/// </summary>
/// <param name="UrlPattern">
/// URL pattern to match. Patterns use the URLPattern constructor string syntax
/// (https://urlpattern.spec.whatwg.org/) and must be absolute. Example: <b>*://*:*/*.css</b>.
/// </param>
/// <param name="Block">
/// Whether or not to block the pattern. If false, a matching request will not be blocked even if it matches a later
/// <b>BlockPattern</b>.
/// </param>
public sealed record BlockPattern(string UrlPattern, bool Block)
{
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<DirectSocketDnsQueryType>))]
public enum DirectSocketDnsQueryType
{
    /// <summary>
    /// Corresponds to the <c>"ipv4"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ipv4")]
    Ipv4,
    /// <summary>
    /// Corresponds to the <c>"ipv6"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ipv6")]
    Ipv6,
}

/// <summary>
/// </summary>
/// <param name="NoDelay">
/// TCP_NODELAY option
/// </param>
public sealed record DirectTCPSocketOptions(bool NoDelay)
{
    /// <summary>
    /// Expected to be unsigned integer.
    /// </summary>
    public double? KeepAliveDelay { get; init; }

    /// <summary>
    /// Expected to be unsigned integer.
    /// </summary>
    public double? SendBufferSize { get; init; }

    /// <summary>
    /// Expected to be unsigned integer.
    /// </summary>
    public double? ReceiveBufferSize { get; init; }

    /// <summary>
    /// </summary>
    public DirectSocketDnsQueryType? DnsQueryType { get; init; }
}

/// <summary>
/// </summary>
public sealed record DirectUDPSocketOptions()
{
    /// <summary>
    /// </summary>
    public string? RemoteAddr { get; init; }

    /// <summary>
    /// Unsigned int 16.
    /// </summary>
    public long? RemotePort { get; init; }

    /// <summary>
    /// </summary>
    public string? LocalAddr { get; init; }

    /// <summary>
    /// Unsigned int 16.
    /// </summary>
    public long? LocalPort { get; init; }

    /// <summary>
    /// </summary>
    public DirectSocketDnsQueryType? DnsQueryType { get; init; }

    /// <summary>
    /// Expected to be unsigned integer.
    /// </summary>
    public double? SendBufferSize { get; init; }

    /// <summary>
    /// Expected to be unsigned integer.
    /// </summary>
    public double? ReceiveBufferSize { get; init; }

    /// <summary>
    /// </summary>
    public bool? MulticastLoopback { get; init; }

    /// <summary>
    /// Unsigned int 8.
    /// </summary>
    public long? MulticastTimeToLive { get; init; }

    /// <summary>
    /// </summary>
    public bool? MulticastAllowAddressSharing { get; init; }
}

/// <summary>
/// </summary>
/// <param name="Data">
/// </param>
public sealed record DirectUDPMessage(string Data)
{
    /// <summary>
    /// Null for connected mode.
    /// </summary>
    public string? RemoteAddr { get; init; }

    /// <summary>
    /// Null for connected mode.
    /// Expected to be unsigned integer.
    /// </summary>
    public long? RemotePort { get; init; }
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<LocalNetworkAccessRequestPolicy>))]
public enum LocalNetworkAccessRequestPolicy
{
    /// <summary>
    /// Corresponds to the <c>"Allow"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Allow")]
    Allow,
    /// <summary>
    /// Corresponds to the <c>"BlockFromInsecureToMorePrivate"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("BlockFromInsecureToMorePrivate")]
    BlockFromInsecureToMorePrivate,
    /// <summary>
    /// Corresponds to the <c>"WarnFromInsecureToMorePrivate"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("WarnFromInsecureToMorePrivate")]
    WarnFromInsecureToMorePrivate,
    /// <summary>
    /// Corresponds to the <c>"PermissionBlock"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PermissionBlock")]
    PermissionBlock,
    /// <summary>
    /// Corresponds to the <c>"PermissionWarn"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PermissionWarn")]
    PermissionWarn,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<IPAddressSpace>))]
public enum IPAddressSpace
{
    /// <summary>
    /// Corresponds to the <c>"Loopback"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Loopback")]
    Loopback,
    /// <summary>
    /// Corresponds to the <c>"Local"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Local")]
    Local,
    /// <summary>
    /// Corresponds to the <c>"Public"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Public")]
    Public,
    /// <summary>
    /// Corresponds to the <c>"Unknown"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Unknown")]
    Unknown,
}

/// <summary>
/// </summary>
/// <param name="RequestTime">
/// Timing's requestTime is a baseline in seconds, while the other numbers are ticks in
/// milliseconds relatively to this requestTime. Matches ResourceTiming's requestTime for
/// the same request (but not for redirected requests).
/// </param>
public sealed record ConnectTiming(double RequestTime)
{
}

/// <summary>
/// </summary>
/// <param name="InitiatorIsSecureContext">
/// </param>
/// <param name="InitiatorIPAddressSpace">
/// </param>
/// <param name="LocalNetworkAccessRequestPolicy">
/// </param>
public sealed record ClientSecurityState(bool InitiatorIsSecureContext, IPAddressSpace InitiatorIPAddressSpace, LocalNetworkAccessRequestPolicy LocalNetworkAccessRequestPolicy)
{
}

/// <summary>
/// Identifies the script on the stack that caused a resource or element to be
/// labeled as an ad. For resources, this indicates the context that triggered
/// the fetch. For elements, this indicates the context that caused the element
/// to be appended to the DOM.
/// </summary>
/// <param name="ScriptId">
/// The script's V8 identifier.
/// </param>
/// <param name="DebuggerId">
/// V8's debugging ID for the v8::Context.
/// </param>
/// <param name="Name">
/// The script's url (or generated name based on id if inline script).
/// </param>
public sealed record AdScriptIdentifier(Runtime.ScriptId ScriptId, Runtime.UniqueDebuggerId DebuggerId, string Name)
{
}

/// <summary>
/// Encapsulates the script ancestry and the root script filter list rule that
/// caused the resource or element to be labeled as an ad.
/// </summary>
/// <param name="AncestryChain">
/// A chain of <b>AdScriptIdentifier</b>s representing the ancestry of an ad
/// script that led to the creation of a resource or element. The chain is
/// ordered from the script itself (lowest level) up to its root ancestor
/// that was flagged by a filter list.
/// </param>
public sealed record AdAncestry(ImmutableArray<AdScriptIdentifier> AncestryChain)
{
    /// <summary>
    /// The filter list rule that caused the root (last) script in
    /// <b>ancestryChain</b> to be tagged as an ad.
    /// </summary>
    public string? RootScriptFilterlistRule { get; init; }
}

/// <summary>
/// Represents the provenance of an ad resource or element. Only one of
/// <b>filterlistRule</b> or <b>adScriptAncestry</b> can be set. If <b>filterlistRule</b>
/// is provided, the resource URL directly matches a filter list rule. If
/// <b>adScriptAncestry</b> is provided, an ad script initiated the resource fetch or
/// appended the element to the DOM. If neither is provided, the entity is
/// known to be an ad, but provenance tracking information is unavailable.
/// </summary>
public sealed record AdProvenance()
{
    /// <summary>
    /// The filterlist rule that matched, if any.
    /// </summary>
    public string? FilterlistRule { get; init; }

    /// <summary>
    /// The script ancestry that created the ad, if any.
    /// Note: depending on the context, this may represent the full ancestry up
    /// to the root script, or it may contain only one script representing the
    /// immediate ancestor.
    /// </summary>
    public AdAncestry? AdScriptAncestry { get; init; }
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<CrossOriginOpenerPolicyValue>))]
public enum CrossOriginOpenerPolicyValue
{
    /// <summary>
    /// Corresponds to the <c>"SameOrigin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameOrigin")]
    SameOrigin,
    /// <summary>
    /// Corresponds to the <c>"SameOriginAllowPopups"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameOriginAllowPopups")]
    SameOriginAllowPopups,
    /// <summary>
    /// Corresponds to the <c>"RestrictProperties"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RestrictProperties")]
    RestrictProperties,
    /// <summary>
    /// Corresponds to the <c>"UnsafeNone"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("UnsafeNone")]
    UnsafeNone,
    /// <summary>
    /// Corresponds to the <c>"SameOriginPlusCoep"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SameOriginPlusCoep")]
    SameOriginPlusCoep,
    /// <summary>
    /// Corresponds to the <c>"RestrictPropertiesPlusCoep"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RestrictPropertiesPlusCoep")]
    RestrictPropertiesPlusCoep,
    /// <summary>
    /// Corresponds to the <c>"NoopenerAllowPopups"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NoopenerAllowPopups")]
    NoopenerAllowPopups,
}

/// <summary>
/// </summary>
/// <param name="Value">
/// </param>
/// <param name="ReportOnlyValue">
/// </param>
public sealed record CrossOriginOpenerPolicyStatus(CrossOriginOpenerPolicyValue Value, CrossOriginOpenerPolicyValue ReportOnlyValue)
{
    /// <summary>
    /// </summary>
    public string? ReportingEndpoint { get; init; }

    /// <summary>
    /// </summary>
    public string? ReportOnlyReportingEndpoint { get; init; }
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<CrossOriginEmbedderPolicyValue>))]
public enum CrossOriginEmbedderPolicyValue
{
    /// <summary>
    /// Corresponds to the <c>"None"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("None")]
    None,
    /// <summary>
    /// Corresponds to the <c>"Credentialless"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Credentialless")]
    Credentialless,
    /// <summary>
    /// Corresponds to the <c>"RequireCorp"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RequireCorp")]
    RequireCorp,
}

/// <summary>
/// </summary>
/// <param name="Value">
/// </param>
/// <param name="ReportOnlyValue">
/// </param>
public sealed record CrossOriginEmbedderPolicyStatus(CrossOriginEmbedderPolicyValue Value, CrossOriginEmbedderPolicyValue ReportOnlyValue)
{
    /// <summary>
    /// </summary>
    public string? ReportingEndpoint { get; init; }

    /// <summary>
    /// </summary>
    public string? ReportOnlyReportingEndpoint { get; init; }
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<ContentSecurityPolicySource>))]
public enum ContentSecurityPolicySource
{
    /// <summary>
    /// Corresponds to the <c>"HTTP"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("HTTP")]
    HTTP,
    /// <summary>
    /// Corresponds to the <c>"Meta"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Meta")]
    Meta,
}

/// <summary>
/// </summary>
/// <param name="EffectiveDirectives">
/// </param>
/// <param name="IsEnforced">
/// </param>
/// <param name="Source">
/// </param>
public sealed record ContentSecurityPolicyStatus(string EffectiveDirectives, bool IsEnforced, ContentSecurityPolicySource Source)
{
}

/// <summary>
/// </summary>
public sealed record SecurityIsolationStatus()
{
    /// <summary>
    /// </summary>
    public CrossOriginOpenerPolicyStatus? Coop { get; init; }

    /// <summary>
    /// </summary>
    public CrossOriginEmbedderPolicyStatus? Coep { get; init; }

    /// <summary>
    /// </summary>
    public ImmutableArray<ContentSecurityPolicyStatus>? Csp { get; init; }
}

/// <summary>
/// The status of a Reporting API report.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<ReportStatus>))]
public enum ReportStatus
{
    /// <summary>
    /// Corresponds to the <c>"Queued"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Queued")]
    Queued,
    /// <summary>
    /// Corresponds to the <c>"Pending"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Pending")]
    Pending,
    /// <summary>
    /// Corresponds to the <c>"MarkedForRemoval"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("MarkedForRemoval")]
    MarkedForRemoval,
    /// <summary>
    /// Corresponds to the <c>"Success"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Success")]
    Success,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.StringRemoteIdConverter<ReportId>))]
public record ReportId : IStringRemoteId
{
    string IStringRemoteId.Id { get; init; } = null!;
}

/// <summary>
/// An object representing a report generated by the Reporting API.
/// </summary>
/// <param name="Id">
/// </param>
/// <param name="InitiatorUrl">
/// The URL of the document that triggered the report.
/// </param>
/// <param name="Destination">
/// The name of the endpoint group that should be used to deliver the report.
/// </param>
/// <param name="Type">
/// The type of the report (specifies the set of data that is contained in the report body).
/// </param>
/// <param name="Timestamp">
/// When the report was generated.
/// </param>
/// <param name="Depth">
/// How many uploads deep the related request was.
/// </param>
/// <param name="CompletedAttempts">
/// The number of delivery attempts made so far, not including an active attempt.
/// </param>
/// <param name="Body">
/// </param>
/// <param name="Status">
/// </param>
public sealed record ReportingApiReport(ReportId Id, string InitiatorUrl, string Destination, string Type, Network.TimeSinceEpoch Timestamp, long Depth, long CompletedAttempts, global::System.Text.Json.JsonElement Body, ReportStatus Status)
{
}

/// <summary>
/// </summary>
/// <param name="Url">
/// The URL of the endpoint to which reports may be delivered.
/// </param>
/// <param name="GroupName">
/// Name of the endpoint group.
/// </param>
public sealed record ReportingApiEndpoint(string Url, string GroupName)
{
}

/// <summary>
/// Unique identifier for a device bound session.
/// </summary>
/// <param name="Site">
/// The site the session is set up for.
/// </param>
/// <param name="Id">
/// The id of the session.
/// </param>
public sealed record DeviceBoundSessionKey(string Site, string Id)
{
}

/// <summary>
/// How a device bound session was used during a request.
/// </summary>
/// <param name="SessionKey">
/// The key for the session.
/// </param>
/// <param name="Usage">
/// How the session was used (or not used).
/// </param>
public sealed record DeviceBoundSessionWithUsage(DeviceBoundSessionKey SessionKey, DeviceBoundSessionWithUsageUsage Usage)
{
}

/// <summary>
/// A device bound session's cookie craving.
/// </summary>
/// <param name="Name">
/// The name of the craving.
/// </param>
/// <param name="Domain">
/// The domain of the craving.
/// </param>
/// <param name="Path">
/// The path of the craving.
/// </param>
/// <param name="Secure">
/// The <b>Secure</b> attribute of the craving attributes.
/// </param>
/// <param name="HttpOnly">
/// The <b>HttpOnly</b> attribute of the craving attributes.
/// </param>
public sealed record DeviceBoundSessionCookieCraving(string Name, string Domain, string Path, bool Secure, bool HttpOnly)
{
    /// <summary>
    /// The <b>SameSite</b> attribute of the craving attributes.
    /// </summary>
    public CookieSameSite? SameSite { get; init; }
}

/// <summary>
/// A device bound session's inclusion URL rule.
/// </summary>
/// <param name="RuleType">
/// See comments on <b>net::device_bound_sessions::SessionInclusionRules::UrlRule::rule_type</b>.
/// </param>
/// <param name="HostPattern">
/// See comments on <b>net::device_bound_sessions::SessionInclusionRules::UrlRule::host_pattern</b>.
/// </param>
/// <param name="PathPrefix">
/// See comments on <b>net::device_bound_sessions::SessionInclusionRules::UrlRule::path_prefix</b>.
/// </param>
public sealed record DeviceBoundSessionUrlRule(DeviceBoundSessionUrlRuleRuleType RuleType, string HostPattern, string PathPrefix)
{
}

/// <summary>
/// A device bound session's inclusion rules.
/// </summary>
/// <param name="Origin">
/// See comments on <b>net::device_bound_sessions::SessionInclusionRules::origin_</b>.
/// </param>
/// <param name="IncludeSite">
/// Whether the whole site is included. See comments on
/// <b>net::device_bound_sessions::SessionInclusionRules::include_site_</b> for more
/// details; this boolean is true if that value is populated.
/// </param>
/// <param name="UrlRules">
/// See comments on <b>net::device_bound_sessions::SessionInclusionRules::url_rules_</b>.
/// </param>
public sealed record DeviceBoundSessionInclusionRules(string Origin, bool IncludeSite, ImmutableArray<DeviceBoundSessionUrlRule> UrlRules)
{
}

/// <summary>
/// A device bound session.
/// </summary>
/// <param name="Key">
/// The site and session ID of the session.
/// </param>
/// <param name="RefreshUrl">
/// See comments on <b>net::device_bound_sessions::Session::refresh_url_</b>.
/// </param>
/// <param name="InclusionRules">
/// See comments on <b>net::device_bound_sessions::Session::inclusion_rules_</b>.
/// </param>
/// <param name="CookieCravings">
/// See comments on <b>net::device_bound_sessions::Session::cookie_cravings_</b>.
/// </param>
/// <param name="ExpiryDate">
/// See comments on <b>net::device_bound_sessions::Session::expiry_date_</b>.
/// </param>
/// <param name="AllowedRefreshInitiators">
/// See comments on <b>net::device_bound_sessions::Session::allowed_refresh_initiators_</b>.
/// </param>
public sealed record DeviceBoundSession(DeviceBoundSessionKey Key, string RefreshUrl, DeviceBoundSessionInclusionRules InclusionRules, ImmutableArray<DeviceBoundSessionCookieCraving> CookieCravings, Network.TimeSinceEpoch ExpiryDate, ImmutableArray<string> AllowedRefreshInitiators)
{
    /// <summary>
    /// See comments on <b>net::device_bound_sessions::Session::cached_challenge__</b>.
    /// </summary>
    public string? CachedChallenge { get; init; }
}

/// <summary>
/// A unique identifier for a device bound session event.
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.StringRemoteIdConverter<DeviceBoundSessionEventId>))]
public record DeviceBoundSessionEventId : IStringRemoteId
{
    string IStringRemoteId.Id { get; init; } = null!;
}

/// <summary>
/// A fetch result for a device bound session creation or refresh.
/// LINT.IfChange(DeviceBoundSessionFetchResult)
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<DeviceBoundSessionFetchResult>))]
public enum DeviceBoundSessionFetchResult
{
    /// <summary>
    /// Corresponds to the <c>"Success"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Success")]
    Success,
    /// <summary>
    /// Corresponds to the <c>"SigningKeyGenerationError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SigningKeyGenerationError")]
    SigningKeyGenerationError,
    /// <summary>
    /// Corresponds to the <c>"AttestationKeyGenerationError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("AttestationKeyGenerationError")]
    AttestationKeyGenerationError,
    /// <summary>
    /// Corresponds to the <c>"SigningError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SigningError")]
    SigningError,
    /// <summary>
    /// Corresponds to the <c>"TransientSigningError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("TransientSigningError")]
    TransientSigningError,
    /// <summary>
    /// Corresponds to the <c>"ServerRequestedTermination"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ServerRequestedTermination")]
    ServerRequestedTermination,
    /// <summary>
    /// Corresponds to the <c>"InvalidSessionId"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidSessionId")]
    InvalidSessionId,
    /// <summary>
    /// Corresponds to the <c>"InvalidChallenge"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidChallenge")]
    InvalidChallenge,
    /// <summary>
    /// Corresponds to the <c>"TooManyChallenges"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("TooManyChallenges")]
    TooManyChallenges,
    /// <summary>
    /// Corresponds to the <c>"InvalidFetcherUrl"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidFetcherUrl")]
    InvalidFetcherUrl,
    /// <summary>
    /// Corresponds to the <c>"InvalidRefreshUrl"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidRefreshUrl")]
    InvalidRefreshUrl,
    /// <summary>
    /// Corresponds to the <c>"TransientHttpError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("TransientHttpError")]
    TransientHttpError,
    /// <summary>
    /// Corresponds to the <c>"ScopeOriginSameSiteMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ScopeOriginSameSiteMismatch")]
    ScopeOriginSameSiteMismatch,
    /// <summary>
    /// Corresponds to the <c>"RefreshUrlSameSiteMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RefreshUrlSameSiteMismatch")]
    RefreshUrlSameSiteMismatch,
    /// <summary>
    /// Corresponds to the <c>"MismatchedSessionId"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("MismatchedSessionId")]
    MismatchedSessionId,
    /// <summary>
    /// Corresponds to the <c>"MissingScope"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("MissingScope")]
    MissingScope,
    /// <summary>
    /// Corresponds to the <c>"NoCredentials"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NoCredentials")]
    NoCredentials,
    /// <summary>
    /// Corresponds to the <c>"SubdomainRegistrationWellKnownUnavailable"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SubdomainRegistrationWellKnownUnavailable")]
    SubdomainRegistrationWellKnownUnavailable,
    /// <summary>
    /// Corresponds to the <c>"SubdomainRegistrationUnauthorized"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SubdomainRegistrationUnauthorized")]
    SubdomainRegistrationUnauthorized,
    /// <summary>
    /// Corresponds to the <c>"SubdomainRegistrationWellKnownMalformed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SubdomainRegistrationWellKnownMalformed")]
    SubdomainRegistrationWellKnownMalformed,
    /// <summary>
    /// Corresponds to the <c>"SessionProviderWellKnownUnavailable"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SessionProviderWellKnownUnavailable")]
    SessionProviderWellKnownUnavailable,
    /// <summary>
    /// Corresponds to the <c>"RelyingPartyWellKnownUnavailable"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RelyingPartyWellKnownUnavailable")]
    RelyingPartyWellKnownUnavailable,
    /// <summary>
    /// Corresponds to the <c>"FederatedKeyThumbprintMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FederatedKeyThumbprintMismatch")]
    FederatedKeyThumbprintMismatch,
    /// <summary>
    /// Corresponds to the <c>"InvalidFederatedSessionUrl"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidFederatedSessionUrl")]
    InvalidFederatedSessionUrl,
    /// <summary>
    /// Corresponds to the <c>"InvalidFederatedKey"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidFederatedKey")]
    InvalidFederatedKey,
    /// <summary>
    /// Corresponds to the <c>"TooManyRelyingOriginLabels"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("TooManyRelyingOriginLabels")]
    TooManyRelyingOriginLabels,
    /// <summary>
    /// Corresponds to the <c>"BoundCookieSetForbidden"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("BoundCookieSetForbidden")]
    BoundCookieSetForbidden,
    /// <summary>
    /// Corresponds to the <c>"NetError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NetError")]
    NetError,
    /// <summary>
    /// Corresponds to the <c>"ProxyError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ProxyError")]
    ProxyError,
    /// <summary>
    /// Corresponds to the <c>"EmptySessionConfig"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("EmptySessionConfig")]
    EmptySessionConfig,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsConfig"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsConfig")]
    InvalidCredentialsConfig,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsType"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsType")]
    InvalidCredentialsType,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsEmptyName"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsEmptyName")]
    InvalidCredentialsEmptyName,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsCookie"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsCookie")]
    InvalidCredentialsCookie,
    /// <summary>
    /// Corresponds to the <c>"PersistentHttpError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PersistentHttpError")]
    PersistentHttpError,
    /// <summary>
    /// Corresponds to the <c>"RegistrationAttemptedChallenge"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RegistrationAttemptedChallenge")]
    RegistrationAttemptedChallenge,
    /// <summary>
    /// Corresponds to the <c>"InvalidScopeOrigin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidScopeOrigin")]
    InvalidScopeOrigin,
    /// <summary>
    /// Corresponds to the <c>"ScopeOriginContainsPath"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ScopeOriginContainsPath")]
    ScopeOriginContainsPath,
    /// <summary>
    /// Corresponds to the <c>"RefreshInitiatorNotString"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RefreshInitiatorNotString")]
    RefreshInitiatorNotString,
    /// <summary>
    /// Corresponds to the <c>"RefreshInitiatorInvalidHostPattern"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RefreshInitiatorInvalidHostPattern")]
    RefreshInitiatorInvalidHostPattern,
    /// <summary>
    /// Corresponds to the <c>"InvalidScopeSpecification"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidScopeSpecification")]
    InvalidScopeSpecification,
    /// <summary>
    /// Corresponds to the <c>"MissingScopeSpecificationType"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("MissingScopeSpecificationType")]
    MissingScopeSpecificationType,
    /// <summary>
    /// Corresponds to the <c>"EmptyScopeSpecificationDomain"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("EmptyScopeSpecificationDomain")]
    EmptyScopeSpecificationDomain,
    /// <summary>
    /// Corresponds to the <c>"EmptyScopeSpecificationPath"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("EmptyScopeSpecificationPath")]
    EmptyScopeSpecificationPath,
    /// <summary>
    /// Corresponds to the <c>"InvalidScopeSpecificationType"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidScopeSpecificationType")]
    InvalidScopeSpecificationType,
    /// <summary>
    /// Corresponds to the <c>"InvalidScopeIncludeSite"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidScopeIncludeSite")]
    InvalidScopeIncludeSite,
    /// <summary>
    /// Corresponds to the <c>"MissingScopeIncludeSite"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("MissingScopeIncludeSite")]
    MissingScopeIncludeSite,
    /// <summary>
    /// Corresponds to the <c>"FederatedNotAuthorizedByProvider"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FederatedNotAuthorizedByProvider")]
    FederatedNotAuthorizedByProvider,
    /// <summary>
    /// Corresponds to the <c>"FederatedNotAuthorizedByRelyingParty"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FederatedNotAuthorizedByRelyingParty")]
    FederatedNotAuthorizedByRelyingParty,
    /// <summary>
    /// Corresponds to the <c>"SessionProviderWellKnownMalformed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SessionProviderWellKnownMalformed")]
    SessionProviderWellKnownMalformed,
    /// <summary>
    /// Corresponds to the <c>"SessionProviderWellKnownHasProviderOrigin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SessionProviderWellKnownHasProviderOrigin")]
    SessionProviderWellKnownHasProviderOrigin,
    /// <summary>
    /// Corresponds to the <c>"RelyingPartyWellKnownMalformed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RelyingPartyWellKnownMalformed")]
    RelyingPartyWellKnownMalformed,
    /// <summary>
    /// Corresponds to the <c>"RelyingPartyWellKnownHasRelyingOrigins"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RelyingPartyWellKnownHasRelyingOrigins")]
    RelyingPartyWellKnownHasRelyingOrigins,
    /// <summary>
    /// Corresponds to the <c>"InvalidFederatedSessionProviderSessionMissing"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidFederatedSessionProviderSessionMissing")]
    InvalidFederatedSessionProviderSessionMissing,
    /// <summary>
    /// Corresponds to the <c>"InvalidFederatedSessionWrongProviderOrigin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidFederatedSessionWrongProviderOrigin")]
    InvalidFederatedSessionWrongProviderOrigin,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsCookieCreationTime"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsCookieCreationTime")]
    InvalidCredentialsCookieCreationTime,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsCookieName"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsCookieName")]
    InvalidCredentialsCookieName,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsCookieParsing"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsCookieParsing")]
    InvalidCredentialsCookieParsing,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsCookieUnpermittedAttribute"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsCookieUnpermittedAttribute")]
    InvalidCredentialsCookieUnpermittedAttribute,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsCookieInvalidDomain"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsCookieInvalidDomain")]
    InvalidCredentialsCookieInvalidDomain,
    /// <summary>
    /// Corresponds to the <c>"InvalidCredentialsCookiePrefix"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidCredentialsCookiePrefix")]
    InvalidCredentialsCookiePrefix,
    /// <summary>
    /// Corresponds to the <c>"InvalidScopeRulePath"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidScopeRulePath")]
    InvalidScopeRulePath,
    /// <summary>
    /// Corresponds to the <c>"InvalidScopeRuleHostPattern"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidScopeRuleHostPattern")]
    InvalidScopeRuleHostPattern,
    /// <summary>
    /// Corresponds to the <c>"ScopeRuleOriginScopedHostPatternMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ScopeRuleOriginScopedHostPatternMismatch")]
    ScopeRuleOriginScopedHostPatternMismatch,
    /// <summary>
    /// Corresponds to the <c>"ScopeRuleSiteScopedHostPatternMismatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ScopeRuleSiteScopedHostPatternMismatch")]
    ScopeRuleSiteScopedHostPatternMismatch,
    /// <summary>
    /// Corresponds to the <c>"SigningQuotaExceeded"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SigningQuotaExceeded")]
    SigningQuotaExceeded,
    /// <summary>
    /// Corresponds to the <c>"InvalidConfigJson"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidConfigJson")]
    InvalidConfigJson,
    /// <summary>
    /// Corresponds to the <c>"InvalidFederatedSessionProviderFailedToRestoreKey"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidFederatedSessionProviderFailedToRestoreKey")]
    InvalidFederatedSessionProviderFailedToRestoreKey,
    /// <summary>
    /// Corresponds to the <c>"FailedToUnwrapKey"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FailedToUnwrapKey")]
    FailedToUnwrapKey,
    /// <summary>
    /// Corresponds to the <c>"SessionDeletedDuringRefresh"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SessionDeletedDuringRefresh")]
    SessionDeletedDuringRefresh,
    /// <summary>
    /// Corresponds to the <c>"CrossOriginRegistrationSiteNotIncluded"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("CrossOriginRegistrationSiteNotIncluded")]
    CrossOriginRegistrationSiteNotIncluded,
    /// <summary>
    /// Corresponds to the <c>"PreProvisionedKeyAccessNotGranted"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreProvisionedKeyAccessNotGranted")]
    PreProvisionedKeyAccessNotGranted,
    /// <summary>
    /// Corresponds to the <c>"PreProvisionedKeyNotFound"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreProvisionedKeyNotFound")]
    PreProvisionedKeyNotFound,
    /// <summary>
    /// Corresponds to the <c>"AttestationCertificationError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("AttestationCertificationError")]
    AttestationCertificationError,
    /// <summary>
    /// Corresponds to the <c>"AttestationSigningError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("AttestationSigningError")]
    AttestationSigningError,
    /// <summary>
    /// Corresponds to the <c>"FederatedRegistrationRedirected"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FederatedRegistrationRedirected")]
    FederatedRegistrationRedirected,
    /// <summary>
    /// Corresponds to the <c>"CrossSiteRefreshSessionConfig"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("CrossSiteRefreshSessionConfig")]
    CrossSiteRefreshSessionConfig,
    /// <summary>
    /// Corresponds to the <c>"PreProvisionedKeyInUse"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreProvisionedKeyInUse")]
    PreProvisionedKeyInUse,
    /// <summary>
    /// Corresponds to the <c>"PreProvisionedKeyDeletedDuringRegistration"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("PreProvisionedKeyDeletedDuringRegistration")]
    PreProvisionedKeyDeletedDuringRegistration,
    /// <summary>
    /// Corresponds to the <c>"CrossSiteRegistrationSessionConfig"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("CrossSiteRegistrationSessionConfig")]
    CrossSiteRegistrationSessionConfig,
}

/// <summary>
/// Details about a failed device bound session network request.
/// </summary>
/// <param name="RequestUrl">
/// The failed request URL.
/// </param>
public sealed record DeviceBoundSessionFailedRequest(string RequestUrl)
{
    /// <summary>
    /// The net error of the response if it was not OK.
    /// </summary>
    public string? NetError { get; init; }

    /// <summary>
    /// The response code if the net error was OK and the response code was not
    /// 200.
    /// </summary>
    public long? ResponseError { get; init; }

    /// <summary>
    /// The body of the response if the net error was OK, the response code was
    /// not 200, and the response body was not empty.
    /// </summary>
    public string? ResponseErrorBody { get; init; }
}

/// <summary>
/// Session event details specific to creation.
/// </summary>
/// <param name="FetchResult">
/// The result of the fetch attempt.
/// </param>
public sealed record CreationEventDetails(DeviceBoundSessionFetchResult FetchResult)
{
    /// <summary>
    /// The session if there was a newly created session. This is populated for
    /// all successful creation events.
    /// </summary>
    public DeviceBoundSession? NewSession { get; init; }

    /// <summary>
    /// Details about a failed device bound session network request if there was
    /// one.
    /// </summary>
    public DeviceBoundSessionFailedRequest? FailedRequest { get; init; }
}

/// <summary>
/// Session event details specific to refresh.
/// </summary>
/// <param name="RefreshResult">
/// The result of a refresh.
/// LINT.IfChange(DeviceBoundSessionRefreshResult)
/// </param>
/// <param name="WasFullyProactiveRefresh">
/// See comments on <b>net::device_bound_sessions::RefreshEventResult::was_fully_proactive_refresh</b>.
/// </param>
public sealed record RefreshEventDetails(RefreshEventDetailsRefreshResult RefreshResult, bool WasFullyProactiveRefresh)
{
    /// <summary>
    /// LINT.ThenChange(//net/device_bound_sessions/refresh_result.h:DeviceBoundSessionRefreshResult,//content/browser/devtools/protocol/network_handler.cc:DeviceBoundSessionRefreshResult)
    /// If there was a fetch attempt, the result of that.
    /// </summary>
    public DeviceBoundSessionFetchResult? FetchResult { get; init; }

    /// <summary>
    /// The session display if there was a newly created session. This is populated
    /// for any refresh event that modifies the session config.
    /// </summary>
    public DeviceBoundSession? NewSession { get; init; }

    /// <summary>
    /// Details about a failed device bound session network request if there was
    /// one.
    /// </summary>
    public DeviceBoundSessionFailedRequest? FailedRequest { get; init; }
}

/// <summary>
/// Session event details specific to termination.
/// </summary>
/// <param name="DeletionReason">
/// The reason for a session being deleted.
/// </param>
public sealed record TerminationEventDetails(TerminationEventDetailsDeletionReason DeletionReason)
{
}

/// <summary>
/// Session event details specific to challenges.
/// </summary>
/// <param name="ChallengeResult">
/// The result of a challenge.
/// </param>
/// <param name="Challenge">
/// The challenge set.
/// </param>
public sealed record ChallengeEventDetails(ChallengeEventDetailsChallengeResult ChallengeResult, string Challenge)
{
}

/// <summary>
/// An object providing the result of a network resource load.
/// </summary>
/// <param name="Success">
/// </param>
public sealed record LoadNetworkResourcePageResult(bool Success)
{
    /// <summary>
    /// Optional values used for error reporting.
    /// </summary>
    public double? NetError { get; init; }

    /// <summary>
    /// </summary>
    public string? NetErrorName { get; init; }

    /// <summary>
    /// </summary>
    public double? HttpStatusCode { get; init; }

    /// <summary>
    /// If successful, one of the following two fields holds the result.
    /// </summary>
    public IO.StreamHandle? Stream { get; init; }

    /// <summary>
    /// Response headers.
    /// </summary>
    public global::System.Collections.Generic.IReadOnlyDictionary<string, string>? Headers { get; init; }
}

/// <summary>
/// An options object that may be extended later to better support CORS,
/// CORB and streaming.
/// </summary>
/// <param name="DisableCache">
/// </param>
/// <param name="IncludeCredentials">
/// </param>
public sealed record LoadNetworkResourceOptions(bool DisableCache, bool IncludeCredentials)
{
    /// <summary>
    /// Loader id of the document to get the resource for. If specified, the
    /// command fails unless that document is still the current document of
    /// the frame. If omitted, the resource is fetched on behalf of whichever
    /// document is current in the frame. Ignored for worker targets.
    /// </summary>
    public LoaderId? LoaderId { get; init; }
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<TrustTokenOperationDoneStatus>))]
public enum TrustTokenOperationDoneStatus
{
    /// <summary>
    /// Corresponds to the <c>"Ok"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Ok")]
    Ok,
    /// <summary>
    /// Corresponds to the <c>"InvalidArgument"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidArgument")]
    InvalidArgument,
    /// <summary>
    /// Corresponds to the <c>"MissingIssuerKeys"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("MissingIssuerKeys")]
    MissingIssuerKeys,
    /// <summary>
    /// Corresponds to the <c>"FailedPrecondition"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FailedPrecondition")]
    FailedPrecondition,
    /// <summary>
    /// Corresponds to the <c>"ResourceExhausted"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ResourceExhausted")]
    ResourceExhausted,
    /// <summary>
    /// Corresponds to the <c>"AlreadyExists"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("AlreadyExists")]
    AlreadyExists,
    /// <summary>
    /// Corresponds to the <c>"ResourceLimited"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ResourceLimited")]
    ResourceLimited,
    /// <summary>
    /// Corresponds to the <c>"Unauthorized"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Unauthorized")]
    Unauthorized,
    /// <summary>
    /// Corresponds to the <c>"BadResponse"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("BadResponse")]
    BadResponse,
    /// <summary>
    /// Corresponds to the <c>"InternalError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InternalError")]
    InternalError,
    /// <summary>
    /// Corresponds to the <c>"UnknownError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("UnknownError")]
    UnknownError,
    /// <summary>
    /// Corresponds to the <c>"FulfilledLocally"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FulfilledLocally")]
    FulfilledLocally,
    /// <summary>
    /// Corresponds to the <c>"SiteIssuerLimit"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SiteIssuerLimit")]
    SiteIssuerLimit,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<RequestReferrerPolicy>))]
public enum RequestReferrerPolicy
{
    /// <summary>
    /// Corresponds to the <c>"unsafe-url"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("unsafe-url")]
    UnsafeUrl,
    /// <summary>
    /// Corresponds to the <c>"no-referrer-when-downgrade"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("no-referrer-when-downgrade")]
    NoReferrerWhenDowngrade,
    /// <summary>
    /// Corresponds to the <c>"no-referrer"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("no-referrer")]
    NoReferrer,
    /// <summary>
    /// Corresponds to the <c>"origin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("origin")]
    Origin,
    /// <summary>
    /// Corresponds to the <c>"origin-when-cross-origin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("origin-when-cross-origin")]
    OriginWhenCrossOrigin,
    /// <summary>
    /// Corresponds to the <c>"same-origin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("same-origin")]
    SameOrigin,
    /// <summary>
    /// Corresponds to the <c>"strict-origin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("strict-origin")]
    StrictOrigin,
    /// <summary>
    /// Corresponds to the <c>"strict-origin-when-cross-origin"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("strict-origin-when-cross-origin")]
    StrictOriginWhenCrossOrigin,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<TrustTokenParamsRefreshPolicy>))]
public enum TrustTokenParamsRefreshPolicy
{
    /// <summary>
    /// Corresponds to the <c>"UseCached"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("UseCached")]
    UseCached,
    /// <summary>
    /// Corresponds to the <c>"Refresh"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Refresh")]
    Refresh,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<InitiatorType>))]
public enum InitiatorType
{
    /// <summary>
    /// Corresponds to the <c>"parser"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("parser")]
    Parser,
    /// <summary>
    /// Corresponds to the <c>"script"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("script")]
    Script,
    /// <summary>
    /// Corresponds to the <c>"preload"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("preload")]
    Preload,
    /// <summary>
    /// Corresponds to the <c>"SignedExchange"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SignedExchange")]
    SignedExchange,
    /// <summary>
    /// Corresponds to the <c>"preflight"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("preflight")]
    Preflight,
    /// <summary>
    /// Corresponds to the <c>"FedCM"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FedCM")]
    FedCM,
    /// <summary>
    /// Corresponds to the <c>"EmailVerification"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("EmailVerification")]
    EmailVerification,
    /// <summary>
    /// Corresponds to the <c>"other"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("other")]
    Other,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<AuthChallengeSource>))]
public enum AuthChallengeSource
{
    /// <summary>
    /// Corresponds to the <c>"Server"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Server")]
    Server,
    /// <summary>
    /// Corresponds to the <c>"Proxy"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Proxy")]
    Proxy,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<AuthChallengeResponseResponse>))]
public enum AuthChallengeResponseResponse
{
    /// <summary>
    /// Corresponds to the <c>"Default"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Default")]
    Default,
    /// <summary>
    /// Corresponds to the <c>"CancelAuth"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("CancelAuth")]
    CancelAuth,
    /// <summary>
    /// Corresponds to the <c>"ProvideCredentials"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ProvideCredentials")]
    ProvideCredentials,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<DeviceBoundSessionWithUsageUsage>))]
public enum DeviceBoundSessionWithUsageUsage
{
    /// <summary>
    /// Corresponds to the <c>"NotInScope"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NotInScope")]
    NotInScope,
    /// <summary>
    /// Corresponds to the <c>"InScopeRefreshNotYetNeeded"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InScopeRefreshNotYetNeeded")]
    InScopeRefreshNotYetNeeded,
    /// <summary>
    /// Corresponds to the <c>"InScopeRefreshNotAllowed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InScopeRefreshNotAllowed")]
    InScopeRefreshNotAllowed,
    /// <summary>
    /// Corresponds to the <c>"ProactiveRefreshNotPossible"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ProactiveRefreshNotPossible")]
    ProactiveRefreshNotPossible,
    /// <summary>
    /// Corresponds to the <c>"ProactiveRefreshAttempted"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ProactiveRefreshAttempted")]
    ProactiveRefreshAttempted,
    /// <summary>
    /// Corresponds to the <c>"Deferred"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Deferred")]
    Deferred,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<DeviceBoundSessionUrlRuleRuleType>))]
public enum DeviceBoundSessionUrlRuleRuleType
{
    /// <summary>
    /// Corresponds to the <c>"Exclude"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Exclude")]
    Exclude,
    /// <summary>
    /// Corresponds to the <c>"Include"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Include")]
    Include,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<RefreshEventDetailsRefreshResult>))]
public enum RefreshEventDetailsRefreshResult
{
    /// <summary>
    /// Corresponds to the <c>"Refreshed"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Refreshed")]
    Refreshed,
    /// <summary>
    /// Corresponds to the <c>"InitializedService"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InitializedService")]
    InitializedService,
    /// <summary>
    /// Corresponds to the <c>"Unreachable"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Unreachable")]
    Unreachable,
    /// <summary>
    /// Corresponds to the <c>"ServerError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ServerError")]
    ServerError,
    /// <summary>
    /// Corresponds to the <c>"FatalError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FatalError")]
    FatalError,
    /// <summary>
    /// Corresponds to the <c>"SigningQuotaExceeded"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("SigningQuotaExceeded")]
    SigningQuotaExceeded,
    /// <summary>
    /// Corresponds to the <c>"RefreshedAsWaiter"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RefreshedAsWaiter")]
    RefreshedAsWaiter,
    /// <summary>
    /// Corresponds to the <c>"TransientSigningError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("TransientSigningError")]
    TransientSigningError,
    /// <summary>
    /// Corresponds to the <c>"InScopeRefreshNotYetNeeded"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InScopeRefreshNotYetNeeded")]
    InScopeRefreshNotYetNeeded,
    /// <summary>
    /// Corresponds to the <c>"Canceled"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Canceled")]
    Canceled,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<TerminationEventDetailsDeletionReason>))]
public enum TerminationEventDetailsDeletionReason
{
    /// <summary>
    /// Corresponds to the <c>"Expired"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Expired")]
    Expired,
    /// <summary>
    /// Corresponds to the <c>"FailedToRestoreKey"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FailedToRestoreKey")]
    FailedToRestoreKey,
    /// <summary>
    /// Corresponds to the <c>"FailedToUnwrapKey"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("FailedToUnwrapKey")]
    FailedToUnwrapKey,
    /// <summary>
    /// Corresponds to the <c>"StoragePartitionCleared"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("StoragePartitionCleared")]
    StoragePartitionCleared,
    /// <summary>
    /// Corresponds to the <c>"ClearBrowsingData"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ClearBrowsingData")]
    ClearBrowsingData,
    /// <summary>
    /// Corresponds to the <c>"ServerRequested"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("ServerRequested")]
    ServerRequested,
    /// <summary>
    /// Corresponds to the <c>"InvalidSessionParams"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("InvalidSessionParams")]
    InvalidSessionParams,
    /// <summary>
    /// Corresponds to the <c>"RefreshFatalError"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("RefreshFatalError")]
    RefreshFatalError,
    /// <summary>
    /// Corresponds to the <c>"DevTools"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("DevTools")]
    DevTools,
    /// <summary>
    /// Corresponds to the <c>"Replaced"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Replaced")]
    Replaced,
}

/// <summary>
/// </summary>
[global::System.Text.Json.Serialization.JsonConverter(typeof(Json.JsonStringEnumConverter<ChallengeEventDetailsChallengeResult>))]
public enum ChallengeEventDetailsChallengeResult
{
    /// <summary>
    /// Corresponds to the <c>"Success"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("Success")]
    Success,
    /// <summary>
    /// Corresponds to the <c>"NoSessionId"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NoSessionId")]
    NoSessionId,
    /// <summary>
    /// Corresponds to the <c>"NoSessionMatch"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("NoSessionMatch")]
    NoSessionMatch,
    /// <summary>
    /// Corresponds to the <c>"CantSetBoundCookie"</c> wire value.
    /// </summary>
    [global::System.Text.Json.Serialization.JsonStringEnumMemberName("CantSetBoundCookie")]
    CantSetBoundCookie,
}

[JsonSerializable(typeof(CanClearBrowserCacheCommandParameters), TypeInfoPropertyName = "CanClearBrowserCacheCommandParameters")]
[JsonSerializable(typeof(CanClearBrowserCacheResult), TypeInfoPropertyName = "CanClearBrowserCacheResult")]
[JsonSerializable(typeof(CanClearBrowserCookiesCommandParameters), TypeInfoPropertyName = "CanClearBrowserCookiesCommandParameters")]
[JsonSerializable(typeof(CanClearBrowserCookiesResult), TypeInfoPropertyName = "CanClearBrowserCookiesResult")]
[JsonSerializable(typeof(CanEmulateNetworkConditionsCommandParameters), TypeInfoPropertyName = "CanEmulateNetworkConditionsCommandParameters")]
[JsonSerializable(typeof(CanEmulateNetworkConditionsResult), TypeInfoPropertyName = "CanEmulateNetworkConditionsResult")]
[JsonSerializable(typeof(ClearBrowserCacheCommandParameters), TypeInfoPropertyName = "ClearBrowserCacheCommandParameters")]
[JsonSerializable(typeof(ClearBrowserCacheResult), TypeInfoPropertyName = "ClearBrowserCacheResult")]
[JsonSerializable(typeof(ClearBrowserCookiesCommandParameters), TypeInfoPropertyName = "ClearBrowserCookiesCommandParameters")]
[JsonSerializable(typeof(ClearBrowserCookiesResult), TypeInfoPropertyName = "ClearBrowserCookiesResult")]
[JsonSerializable(typeof(DeleteCookiesCommandParameters), TypeInfoPropertyName = "DeleteCookiesCommandParameters")]
[JsonSerializable(typeof(DeleteCookiesResult), TypeInfoPropertyName = "DeleteCookiesResult")]
[JsonSerializable(typeof(DisableCommandParameters), TypeInfoPropertyName = "DisableCommandParameters")]
[JsonSerializable(typeof(DisableResult), TypeInfoPropertyName = "DisableResult")]
[JsonSerializable(typeof(EmulateNetworkConditionsCommandParameters), TypeInfoPropertyName = "EmulateNetworkConditionsCommandParameters")]
[JsonSerializable(typeof(EmulateNetworkConditionsResult), TypeInfoPropertyName = "EmulateNetworkConditionsResult")]
[JsonSerializable(typeof(EmulateNetworkConditionsByRuleCommandParameters), TypeInfoPropertyName = "EmulateNetworkConditionsByRuleCommandParameters")]
[JsonSerializable(typeof(EmulateNetworkConditionsByRuleResult), TypeInfoPropertyName = "EmulateNetworkConditionsByRuleResult")]
[JsonSerializable(typeof(OverrideNetworkStateCommandParameters), TypeInfoPropertyName = "OverrideNetworkStateCommandParameters")]
[JsonSerializable(typeof(OverrideNetworkStateResult), TypeInfoPropertyName = "OverrideNetworkStateResult")]
[JsonSerializable(typeof(EnableCommandParameters), TypeInfoPropertyName = "EnableCommandParameters")]
[JsonSerializable(typeof(EnableResult), TypeInfoPropertyName = "EnableResult")]
[JsonSerializable(typeof(ConfigureDurableMessagesCommandParameters), TypeInfoPropertyName = "ConfigureDurableMessagesCommandParameters")]
[JsonSerializable(typeof(ConfigureDurableMessagesResult), TypeInfoPropertyName = "ConfigureDurableMessagesResult")]
[JsonSerializable(typeof(GetAllCookiesCommandParameters), TypeInfoPropertyName = "GetAllCookiesCommandParameters")]
[JsonSerializable(typeof(GetAllCookiesResult), TypeInfoPropertyName = "GetAllCookiesResult")]
[JsonSerializable(typeof(GetCertificateCommandParameters), TypeInfoPropertyName = "GetCertificateCommandParameters")]
[JsonSerializable(typeof(GetCertificateResult), TypeInfoPropertyName = "GetCertificateResult")]
[JsonSerializable(typeof(GetCookiesCommandParameters), TypeInfoPropertyName = "GetCookiesCommandParameters")]
[JsonSerializable(typeof(GetCookiesResult), TypeInfoPropertyName = "GetCookiesResult")]
[JsonSerializable(typeof(GetResponseBodyCommandParameters), TypeInfoPropertyName = "GetResponseBodyCommandParameters")]
[JsonSerializable(typeof(GetResponseBodyResult), TypeInfoPropertyName = "GetResponseBodyResult")]
[JsonSerializable(typeof(GetRequestPostDataCommandParameters), TypeInfoPropertyName = "GetRequestPostDataCommandParameters")]
[JsonSerializable(typeof(GetRequestPostDataResult), TypeInfoPropertyName = "GetRequestPostDataResult")]
[JsonSerializable(typeof(ReplayXHRCommandParameters), TypeInfoPropertyName = "ReplayXHRCommandParameters")]
[JsonSerializable(typeof(ReplayXHRResult), TypeInfoPropertyName = "ReplayXHRResult")]
[JsonSerializable(typeof(SearchInResponseBodyCommandParameters), TypeInfoPropertyName = "SearchInResponseBodyCommandParameters")]
[JsonSerializable(typeof(SearchInResponseBodyResult), TypeInfoPropertyName = "SearchInResponseBodyResult")]
[JsonSerializable(typeof(SetBlockedURLsCommandParameters), TypeInfoPropertyName = "SetBlockedURLsCommandParameters")]
[JsonSerializable(typeof(SetBlockedURLsResult), TypeInfoPropertyName = "SetBlockedURLsResult")]
[JsonSerializable(typeof(SetBypassServiceWorkerCommandParameters), TypeInfoPropertyName = "SetBypassServiceWorkerCommandParameters")]
[JsonSerializable(typeof(SetBypassServiceWorkerResult), TypeInfoPropertyName = "SetBypassServiceWorkerResult")]
[JsonSerializable(typeof(SetCacheDisabledCommandParameters), TypeInfoPropertyName = "SetCacheDisabledCommandParameters")]
[JsonSerializable(typeof(SetCacheDisabledResult), TypeInfoPropertyName = "SetCacheDisabledResult")]
[JsonSerializable(typeof(SetCookieCommandParameters), TypeInfoPropertyName = "SetCookieCommandParameters")]
[JsonSerializable(typeof(SetCookieResult), TypeInfoPropertyName = "SetCookieResult")]
[JsonSerializable(typeof(SetCookiesCommandParameters), TypeInfoPropertyName = "SetCookiesCommandParameters")]
[JsonSerializable(typeof(SetCookiesResult), TypeInfoPropertyName = "SetCookiesResult")]
[JsonSerializable(typeof(SetExtraHTTPHeadersCommandParameters), TypeInfoPropertyName = "SetExtraHTTPHeadersCommandParameters")]
[JsonSerializable(typeof(SetExtraHTTPHeadersResult), TypeInfoPropertyName = "SetExtraHTTPHeadersResult")]
[JsonSerializable(typeof(SetAttachDebugStackCommandParameters), TypeInfoPropertyName = "SetAttachDebugStackCommandParameters")]
[JsonSerializable(typeof(SetAttachDebugStackResult), TypeInfoPropertyName = "SetAttachDebugStackResult")]
[JsonSerializable(typeof(SetUserAgentOverrideCommandParameters), TypeInfoPropertyName = "SetUserAgentOverrideCommandParameters")]
[JsonSerializable(typeof(SetUserAgentOverrideResult), TypeInfoPropertyName = "SetUserAgentOverrideResult")]
[JsonSerializable(typeof(StreamResourceContentCommandParameters), TypeInfoPropertyName = "StreamResourceContentCommandParameters")]
[JsonSerializable(typeof(StreamResourceContentResult), TypeInfoPropertyName = "StreamResourceContentResult")]
[JsonSerializable(typeof(GetSecurityIsolationStatusCommandParameters), TypeInfoPropertyName = "GetSecurityIsolationStatusCommandParameters")]
[JsonSerializable(typeof(GetSecurityIsolationStatusResult), TypeInfoPropertyName = "GetSecurityIsolationStatusResult")]
[JsonSerializable(typeof(EnableReportingApiCommandParameters), TypeInfoPropertyName = "EnableReportingApiCommandParameters")]
[JsonSerializable(typeof(EnableReportingApiResult), TypeInfoPropertyName = "EnableReportingApiResult")]
[JsonSerializable(typeof(EnableDeviceBoundSessionsCommandParameters), TypeInfoPropertyName = "EnableDeviceBoundSessionsCommandParameters")]
[JsonSerializable(typeof(EnableDeviceBoundSessionsResult), TypeInfoPropertyName = "EnableDeviceBoundSessionsResult")]
[JsonSerializable(typeof(DeleteDeviceBoundSessionCommandParameters), TypeInfoPropertyName = "DeleteDeviceBoundSessionCommandParameters")]
[JsonSerializable(typeof(DeleteDeviceBoundSessionResult), TypeInfoPropertyName = "DeleteDeviceBoundSessionResult")]
[JsonSerializable(typeof(FetchSchemefulSiteCommandParameters), TypeInfoPropertyName = "FetchSchemefulSiteCommandParameters")]
[JsonSerializable(typeof(FetchSchemefulSiteResult), TypeInfoPropertyName = "FetchSchemefulSiteResult")]
[JsonSerializable(typeof(LoadNetworkResourceCommandParameters), TypeInfoPropertyName = "LoadNetworkResourceCommandParameters")]
[JsonSerializable(typeof(LoadNetworkResourceResult), TypeInfoPropertyName = "LoadNetworkResourceResult")]
[JsonSerializable(typeof(SetCookieControlsCommandParameters), TypeInfoPropertyName = "SetCookieControlsCommandParameters")]
[JsonSerializable(typeof(SetCookieControlsResult), TypeInfoPropertyName = "SetCookieControlsResult")]
[JsonSerializable(typeof(CdpEventArgs<DataReceivedEventArgs>), TypeInfoPropertyName = "DataReceivedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<EventSourceMessageReceivedEventArgs>), TypeInfoPropertyName = "EventSourceMessageReceivedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<LoadingFailedEventArgs>), TypeInfoPropertyName = "LoadingFailedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<LoadingFinishedEventArgs>), TypeInfoPropertyName = "LoadingFinishedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<RequestServedFromCacheEventArgs>), TypeInfoPropertyName = "RequestServedFromCacheCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<RequestWillBeSentEventArgs>), TypeInfoPropertyName = "RequestWillBeSentCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<ResourceChangedPriorityEventArgs>), TypeInfoPropertyName = "ResourceChangedPriorityCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<SignedExchangeReceivedEventArgs>), TypeInfoPropertyName = "SignedExchangeReceivedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<ResponseReceivedEventArgs>), TypeInfoPropertyName = "ResponseReceivedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebSocketClosedEventArgs>), TypeInfoPropertyName = "WebSocketClosedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebSocketCreatedEventArgs>), TypeInfoPropertyName = "WebSocketCreatedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebSocketFrameErrorEventArgs>), TypeInfoPropertyName = "WebSocketFrameErrorCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebSocketFrameReceivedEventArgs>), TypeInfoPropertyName = "WebSocketFrameReceivedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebSocketFrameSentEventArgs>), TypeInfoPropertyName = "WebSocketFrameSentCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebSocketHandshakeResponseReceivedEventArgs>), TypeInfoPropertyName = "WebSocketHandshakeResponseReceivedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebSocketWillSendHandshakeRequestEventArgs>), TypeInfoPropertyName = "WebSocketWillSendHandshakeRequestCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebTransportCreatedEventArgs>), TypeInfoPropertyName = "WebTransportCreatedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebTransportConnectionEstablishedEventArgs>), TypeInfoPropertyName = "WebTransportConnectionEstablishedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<WebTransportClosedEventArgs>), TypeInfoPropertyName = "WebTransportClosedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectTCPSocketCreatedEventArgs>), TypeInfoPropertyName = "DirectTCPSocketCreatedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectTCPSocketOpenedEventArgs>), TypeInfoPropertyName = "DirectTCPSocketOpenedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectTCPSocketAbortedEventArgs>), TypeInfoPropertyName = "DirectTCPSocketAbortedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectTCPSocketClosedEventArgs>), TypeInfoPropertyName = "DirectTCPSocketClosedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectTCPSocketChunkSentEventArgs>), TypeInfoPropertyName = "DirectTCPSocketChunkSentCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectTCPSocketChunkReceivedEventArgs>), TypeInfoPropertyName = "DirectTCPSocketChunkReceivedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectUDPSocketJoinedMulticastGroupEventArgs>), TypeInfoPropertyName = "DirectUDPSocketJoinedMulticastGroupCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectUDPSocketLeftMulticastGroupEventArgs>), TypeInfoPropertyName = "DirectUDPSocketLeftMulticastGroupCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectUDPSocketCreatedEventArgs>), TypeInfoPropertyName = "DirectUDPSocketCreatedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectUDPSocketOpenedEventArgs>), TypeInfoPropertyName = "DirectUDPSocketOpenedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectUDPSocketAbortedEventArgs>), TypeInfoPropertyName = "DirectUDPSocketAbortedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectUDPSocketClosedEventArgs>), TypeInfoPropertyName = "DirectUDPSocketClosedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectUDPSocketChunkSentEventArgs>), TypeInfoPropertyName = "DirectUDPSocketChunkSentCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DirectUDPSocketChunkReceivedEventArgs>), TypeInfoPropertyName = "DirectUDPSocketChunkReceivedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<RequestWillBeSentExtraInfoEventArgs>), TypeInfoPropertyName = "RequestWillBeSentExtraInfoCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<ResponseReceivedExtraInfoEventArgs>), TypeInfoPropertyName = "ResponseReceivedExtraInfoCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<ResponseReceivedEarlyHintsEventArgs>), TypeInfoPropertyName = "ResponseReceivedEarlyHintsCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<TrustTokenOperationDoneEventArgs>), TypeInfoPropertyName = "TrustTokenOperationDoneCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<PolicyUpdatedEventArgs>), TypeInfoPropertyName = "PolicyUpdatedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<ReportingApiReportAddedEventArgs>), TypeInfoPropertyName = "ReportingApiReportAddedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<ReportingApiReportUpdatedEventArgs>), TypeInfoPropertyName = "ReportingApiReportUpdatedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<ReportingApiEndpointsChangedForOriginEventArgs>), TypeInfoPropertyName = "ReportingApiEndpointsChangedForOriginCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DeviceBoundSessionsAddedEventArgs>), TypeInfoPropertyName = "DeviceBoundSessionsAddedCdpEventArgs")]
[JsonSerializable(typeof(CdpEventArgs<DeviceBoundSessionEventOccurredEventArgs>), TypeInfoPropertyName = "DeviceBoundSessionEventOccurredCdpEventArgs")]
[JsonSerializable(typeof(ResourceType), TypeInfoPropertyName = "NetworkResourceType")]
[JsonSerializable(typeof(LoaderId), TypeInfoPropertyName = "NetworkLoaderId")]
[JsonSerializable(typeof(RequestId), TypeInfoPropertyName = "NetworkRequestId")]
[JsonSerializable(typeof(ErrorReason), TypeInfoPropertyName = "NetworkErrorReason")]
[JsonSerializable(typeof(TimeSinceEpoch), TypeInfoPropertyName = "NetworkTimeSinceEpoch")]
[JsonSerializable(typeof(MonotonicTime), TypeInfoPropertyName = "NetworkMonotonicTime")]
[JsonSerializable(typeof(ConnectionType), TypeInfoPropertyName = "NetworkConnectionType")]
[JsonSerializable(typeof(CookieSameSite), TypeInfoPropertyName = "NetworkCookieSameSite")]
[JsonSerializable(typeof(CookiePriority), TypeInfoPropertyName = "NetworkCookiePriority")]
[JsonSerializable(typeof(CookieSourceScheme), TypeInfoPropertyName = "NetworkCookieSourceScheme")]
[JsonSerializable(typeof(ResourceTiming), TypeInfoPropertyName = "NetworkResourceTiming")]
[JsonSerializable(typeof(ResourcePriority), TypeInfoPropertyName = "NetworkResourcePriority")]
[JsonSerializable(typeof(RenderBlockingBehavior), TypeInfoPropertyName = "NetworkRenderBlockingBehavior")]
[JsonSerializable(typeof(PostDataEntry), TypeInfoPropertyName = "NetworkPostDataEntry")]
[JsonSerializable(typeof(Request), TypeInfoPropertyName = "NetworkRequest")]
[JsonSerializable(typeof(SignedCertificateTimestamp), TypeInfoPropertyName = "NetworkSignedCertificateTimestamp")]
[JsonSerializable(typeof(SecurityDetails), TypeInfoPropertyName = "NetworkSecurityDetails")]
[JsonSerializable(typeof(CertificateTransparencyCompliance), TypeInfoPropertyName = "NetworkCertificateTransparencyCompliance")]
[JsonSerializable(typeof(BlockedReason), TypeInfoPropertyName = "NetworkBlockedReason")]
[JsonSerializable(typeof(CorsError), TypeInfoPropertyName = "NetworkCorsError")]
[JsonSerializable(typeof(CorsErrorStatus), TypeInfoPropertyName = "NetworkCorsErrorStatus")]
[JsonSerializable(typeof(ServiceWorkerResponseSource), TypeInfoPropertyName = "NetworkServiceWorkerResponseSource")]
[JsonSerializable(typeof(TrustTokenParams), TypeInfoPropertyName = "NetworkTrustTokenParams")]
[JsonSerializable(typeof(TrustTokenOperationType), TypeInfoPropertyName = "NetworkTrustTokenOperationType")]
[JsonSerializable(typeof(AlternateProtocolUsage), TypeInfoPropertyName = "NetworkAlternateProtocolUsage")]
[JsonSerializable(typeof(ServiceWorkerRouterSource), TypeInfoPropertyName = "NetworkServiceWorkerRouterSource")]
[JsonSerializable(typeof(ServiceWorkerRouterInfo), TypeInfoPropertyName = "NetworkServiceWorkerRouterInfo")]
[JsonSerializable(typeof(Response), TypeInfoPropertyName = "NetworkResponse")]
[JsonSerializable(typeof(WebSocketRequest), TypeInfoPropertyName = "NetworkWebSocketRequest")]
[JsonSerializable(typeof(WebSocketResponse), TypeInfoPropertyName = "NetworkWebSocketResponse")]
[JsonSerializable(typeof(WebSocketFrame), TypeInfoPropertyName = "NetworkWebSocketFrame")]
[JsonSerializable(typeof(CachedResource), TypeInfoPropertyName = "NetworkCachedResource")]
[JsonSerializable(typeof(Initiator), TypeInfoPropertyName = "NetworkInitiator")]
[JsonSerializable(typeof(CookiePartitionKey), TypeInfoPropertyName = "NetworkCookiePartitionKey")]
[JsonSerializable(typeof(Cookie), TypeInfoPropertyName = "NetworkCookie")]
[JsonSerializable(typeof(SetCookieBlockedReason), TypeInfoPropertyName = "NetworkSetCookieBlockedReason")]
[JsonSerializable(typeof(CookieBlockedReason), TypeInfoPropertyName = "NetworkCookieBlockedReason")]
[JsonSerializable(typeof(CookieExemptionReason), TypeInfoPropertyName = "NetworkCookieExemptionReason")]
[JsonSerializable(typeof(BlockedSetCookieWithReason), TypeInfoPropertyName = "NetworkBlockedSetCookieWithReason")]
[JsonSerializable(typeof(ExemptedSetCookieWithReason), TypeInfoPropertyName = "NetworkExemptedSetCookieWithReason")]
[JsonSerializable(typeof(AssociatedCookie), TypeInfoPropertyName = "NetworkAssociatedCookie")]
[JsonSerializable(typeof(CookieParam), TypeInfoPropertyName = "NetworkCookieParam")]
[JsonSerializable(typeof(AuthChallenge), TypeInfoPropertyName = "NetworkAuthChallenge")]
[JsonSerializable(typeof(AuthChallengeResponse), TypeInfoPropertyName = "NetworkAuthChallengeResponse")]
[JsonSerializable(typeof(SignedExchangeSignature), TypeInfoPropertyName = "NetworkSignedExchangeSignature")]
[JsonSerializable(typeof(SignedExchangeHeader), TypeInfoPropertyName = "NetworkSignedExchangeHeader")]
[JsonSerializable(typeof(SignedExchangeErrorField), TypeInfoPropertyName = "NetworkSignedExchangeErrorField")]
[JsonSerializable(typeof(SignedExchangeError), TypeInfoPropertyName = "NetworkSignedExchangeError")]
[JsonSerializable(typeof(SignedExchangeInfo), TypeInfoPropertyName = "NetworkSignedExchangeInfo")]
[JsonSerializable(typeof(NetworkConditions), TypeInfoPropertyName = "NetworkNetworkConditions")]
[JsonSerializable(typeof(BlockPattern), TypeInfoPropertyName = "NetworkBlockPattern")]
[JsonSerializable(typeof(DirectSocketDnsQueryType), TypeInfoPropertyName = "NetworkDirectSocketDnsQueryType")]
[JsonSerializable(typeof(DirectTCPSocketOptions), TypeInfoPropertyName = "NetworkDirectTCPSocketOptions")]
[JsonSerializable(typeof(DirectUDPSocketOptions), TypeInfoPropertyName = "NetworkDirectUDPSocketOptions")]
[JsonSerializable(typeof(DirectUDPMessage), TypeInfoPropertyName = "NetworkDirectUDPMessage")]
[JsonSerializable(typeof(LocalNetworkAccessRequestPolicy), TypeInfoPropertyName = "NetworkLocalNetworkAccessRequestPolicy")]
[JsonSerializable(typeof(IPAddressSpace), TypeInfoPropertyName = "NetworkIPAddressSpace")]
[JsonSerializable(typeof(ConnectTiming), TypeInfoPropertyName = "NetworkConnectTiming")]
[JsonSerializable(typeof(ClientSecurityState), TypeInfoPropertyName = "NetworkClientSecurityState")]
[JsonSerializable(typeof(AdScriptIdentifier), TypeInfoPropertyName = "NetworkAdScriptIdentifier")]
[JsonSerializable(typeof(AdAncestry), TypeInfoPropertyName = "NetworkAdAncestry")]
[JsonSerializable(typeof(AdProvenance), TypeInfoPropertyName = "NetworkAdProvenance")]
[JsonSerializable(typeof(CrossOriginOpenerPolicyValue), TypeInfoPropertyName = "NetworkCrossOriginOpenerPolicyValue")]
[JsonSerializable(typeof(CrossOriginOpenerPolicyStatus), TypeInfoPropertyName = "NetworkCrossOriginOpenerPolicyStatus")]
[JsonSerializable(typeof(CrossOriginEmbedderPolicyValue), TypeInfoPropertyName = "NetworkCrossOriginEmbedderPolicyValue")]
[JsonSerializable(typeof(CrossOriginEmbedderPolicyStatus), TypeInfoPropertyName = "NetworkCrossOriginEmbedderPolicyStatus")]
[JsonSerializable(typeof(ContentSecurityPolicySource), TypeInfoPropertyName = "NetworkContentSecurityPolicySource")]
[JsonSerializable(typeof(ContentSecurityPolicyStatus), TypeInfoPropertyName = "NetworkContentSecurityPolicyStatus")]
[JsonSerializable(typeof(SecurityIsolationStatus), TypeInfoPropertyName = "NetworkSecurityIsolationStatus")]
[JsonSerializable(typeof(ReportStatus), TypeInfoPropertyName = "NetworkReportStatus")]
[JsonSerializable(typeof(ReportId), TypeInfoPropertyName = "NetworkReportId")]
[JsonSerializable(typeof(ReportingApiReport), TypeInfoPropertyName = "NetworkReportingApiReport")]
[JsonSerializable(typeof(ReportingApiEndpoint), TypeInfoPropertyName = "NetworkReportingApiEndpoint")]
[JsonSerializable(typeof(DeviceBoundSessionKey), TypeInfoPropertyName = "NetworkDeviceBoundSessionKey")]
[JsonSerializable(typeof(DeviceBoundSessionWithUsage), TypeInfoPropertyName = "NetworkDeviceBoundSessionWithUsage")]
[JsonSerializable(typeof(DeviceBoundSessionCookieCraving), TypeInfoPropertyName = "NetworkDeviceBoundSessionCookieCraving")]
[JsonSerializable(typeof(DeviceBoundSessionUrlRule), TypeInfoPropertyName = "NetworkDeviceBoundSessionUrlRule")]
[JsonSerializable(typeof(DeviceBoundSessionInclusionRules), TypeInfoPropertyName = "NetworkDeviceBoundSessionInclusionRules")]
[JsonSerializable(typeof(DeviceBoundSession), TypeInfoPropertyName = "NetworkDeviceBoundSession")]
[JsonSerializable(typeof(DeviceBoundSessionEventId), TypeInfoPropertyName = "NetworkDeviceBoundSessionEventId")]
[JsonSerializable(typeof(DeviceBoundSessionFetchResult), TypeInfoPropertyName = "NetworkDeviceBoundSessionFetchResult")]
[JsonSerializable(typeof(DeviceBoundSessionFailedRequest), TypeInfoPropertyName = "NetworkDeviceBoundSessionFailedRequest")]
[JsonSerializable(typeof(CreationEventDetails), TypeInfoPropertyName = "NetworkCreationEventDetails")]
[JsonSerializable(typeof(RefreshEventDetails), TypeInfoPropertyName = "NetworkRefreshEventDetails")]
[JsonSerializable(typeof(TerminationEventDetails), TypeInfoPropertyName = "NetworkTerminationEventDetails")]
[JsonSerializable(typeof(ChallengeEventDetails), TypeInfoPropertyName = "NetworkChallengeEventDetails")]
[JsonSerializable(typeof(LoadNetworkResourcePageResult), TypeInfoPropertyName = "NetworkLoadNetworkResourcePageResult")]
[JsonSerializable(typeof(LoadNetworkResourceOptions), TypeInfoPropertyName = "NetworkLoadNetworkResourceOptions")]
[JsonSerializable(typeof(ImmutableArray<NetworkConditions>), TypeInfoPropertyName = "ImmutableArrayNetworkNetworkConditions")]
[JsonSerializable(typeof(ImmutableArray<Cookie>), TypeInfoPropertyName = "ImmutableArrayNetworkCookie")]
[JsonSerializable(typeof(ImmutableArray<Debugger.SearchMatch>), TypeInfoPropertyName = "ImmutableArrayDebuggerSearchMatch")]
[JsonSerializable(typeof(ImmutableArray<BlockPattern>), TypeInfoPropertyName = "ImmutableArrayNetworkBlockPattern")]
[JsonSerializable(typeof(ImmutableArray<CookieParam>), TypeInfoPropertyName = "ImmutableArrayNetworkCookieParam")]
[JsonSerializable(typeof(ImmutableArray<AssociatedCookie>), TypeInfoPropertyName = "ImmutableArrayNetworkAssociatedCookie")]
[JsonSerializable(typeof(ImmutableArray<DeviceBoundSessionWithUsage>), TypeInfoPropertyName = "ImmutableArrayNetworkDeviceBoundSessionWithUsage")]
[JsonSerializable(typeof(ImmutableArray<BlockedSetCookieWithReason>), TypeInfoPropertyName = "ImmutableArrayNetworkBlockedSetCookieWithReason")]
[JsonSerializable(typeof(ImmutableArray<ExemptedSetCookieWithReason>), TypeInfoPropertyName = "ImmutableArrayNetworkExemptedSetCookieWithReason")]
[JsonSerializable(typeof(ImmutableArray<ReportingApiEndpoint>), TypeInfoPropertyName = "ImmutableArrayNetworkReportingApiEndpoint")]
[JsonSerializable(typeof(ImmutableArray<DeviceBoundSession>), TypeInfoPropertyName = "ImmutableArrayNetworkDeviceBoundSession")]
[JsonSerializable(typeof(ImmutableArray<PostDataEntry>), TypeInfoPropertyName = "ImmutableArrayNetworkPostDataEntry")]
[JsonSerializable(typeof(ImmutableArray<SignedCertificateTimestamp>), TypeInfoPropertyName = "ImmutableArrayNetworkSignedCertificateTimestamp")]
[JsonSerializable(typeof(ImmutableArray<SetCookieBlockedReason>), TypeInfoPropertyName = "ImmutableArrayNetworkSetCookieBlockedReason")]
[JsonSerializable(typeof(ImmutableArray<CookieBlockedReason>), TypeInfoPropertyName = "ImmutableArrayNetworkCookieBlockedReason")]
[JsonSerializable(typeof(ImmutableArray<SignedExchangeSignature>), TypeInfoPropertyName = "ImmutableArrayNetworkSignedExchangeSignature")]
[JsonSerializable(typeof(ImmutableArray<SignedExchangeError>), TypeInfoPropertyName = "ImmutableArrayNetworkSignedExchangeError")]
[JsonSerializable(typeof(ImmutableArray<AdScriptIdentifier>), TypeInfoPropertyName = "ImmutableArrayNetworkAdScriptIdentifier")]
[JsonSerializable(typeof(ImmutableArray<ContentSecurityPolicyStatus>), TypeInfoPropertyName = "ImmutableArrayNetworkContentSecurityPolicyStatus")]
[JsonSerializable(typeof(ImmutableArray<DeviceBoundSessionUrlRule>), TypeInfoPropertyName = "ImmutableArrayNetworkDeviceBoundSessionUrlRule")]
[JsonSerializable(typeof(ImmutableArray<DeviceBoundSessionCookieCraving>), TypeInfoPropertyName = "ImmutableArrayNetworkDeviceBoundSessionCookieCraving")]
[JsonSourceGenerationOptions(
PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
partial class NetworkJsonSerializerContext : JsonSerializerContext;

/// <summary>
/// Provides static event descriptors for the <see cref="INetwork"/>.
/// </summary>
public static class NetworkDomainEvent
{
    /// <summary>
    /// Fired when data chunk was received over the network.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DataReceivedEventArgs>> DataReceived =>
        _dataReceived ?? global::System.Threading.Interlocked.CompareExchange(ref _dataReceived, EventDescriptor<CdpEventArgs<DataReceivedEventArgs>>.Create(
            "goog:cdp.Network.dataReceived",
            NetworkJsonSerializerContext.Default.DataReceivedCdpEventArgs), null) ?? _dataReceived;
    private static EventDescriptor<CdpEventArgs<DataReceivedEventArgs>>? _dataReceived;

    /// <summary>
    /// Fired when EventSource message is received.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<EventSourceMessageReceivedEventArgs>> EventSourceMessageReceived =>
        _eventSourceMessageReceived ?? global::System.Threading.Interlocked.CompareExchange(ref _eventSourceMessageReceived, EventDescriptor<CdpEventArgs<EventSourceMessageReceivedEventArgs>>.Create(
            "goog:cdp.Network.eventSourceMessageReceived",
            NetworkJsonSerializerContext.Default.EventSourceMessageReceivedCdpEventArgs), null) ?? _eventSourceMessageReceived;
    private static EventDescriptor<CdpEventArgs<EventSourceMessageReceivedEventArgs>>? _eventSourceMessageReceived;

    /// <summary>
    /// Fired when HTTP request has failed to load.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<LoadingFailedEventArgs>> LoadingFailed =>
        _loadingFailed ?? global::System.Threading.Interlocked.CompareExchange(ref _loadingFailed, EventDescriptor<CdpEventArgs<LoadingFailedEventArgs>>.Create(
            "goog:cdp.Network.loadingFailed",
            NetworkJsonSerializerContext.Default.LoadingFailedCdpEventArgs), null) ?? _loadingFailed;
    private static EventDescriptor<CdpEventArgs<LoadingFailedEventArgs>>? _loadingFailed;

    /// <summary>
    /// Fired when HTTP request has finished loading.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<LoadingFinishedEventArgs>> LoadingFinished =>
        _loadingFinished ?? global::System.Threading.Interlocked.CompareExchange(ref _loadingFinished, EventDescriptor<CdpEventArgs<LoadingFinishedEventArgs>>.Create(
            "goog:cdp.Network.loadingFinished",
            NetworkJsonSerializerContext.Default.LoadingFinishedCdpEventArgs), null) ?? _loadingFinished;
    private static EventDescriptor<CdpEventArgs<LoadingFinishedEventArgs>>? _loadingFinished;

    /// <summary>
    /// Fired if request ended up loading from cache.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<RequestServedFromCacheEventArgs>> RequestServedFromCache =>
        _requestServedFromCache ?? global::System.Threading.Interlocked.CompareExchange(ref _requestServedFromCache, EventDescriptor<CdpEventArgs<RequestServedFromCacheEventArgs>>.Create(
            "goog:cdp.Network.requestServedFromCache",
            NetworkJsonSerializerContext.Default.RequestServedFromCacheCdpEventArgs), null) ?? _requestServedFromCache;
    private static EventDescriptor<CdpEventArgs<RequestServedFromCacheEventArgs>>? _requestServedFromCache;

    /// <summary>
    /// Fired when page is about to send HTTP request.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<RequestWillBeSentEventArgs>> RequestWillBeSent =>
        _requestWillBeSent ?? global::System.Threading.Interlocked.CompareExchange(ref _requestWillBeSent, EventDescriptor<CdpEventArgs<RequestWillBeSentEventArgs>>.Create(
            "goog:cdp.Network.requestWillBeSent",
            NetworkJsonSerializerContext.Default.RequestWillBeSentCdpEventArgs), null) ?? _requestWillBeSent;
    private static EventDescriptor<CdpEventArgs<RequestWillBeSentEventArgs>>? _requestWillBeSent;

    /// <summary>
    /// Fired when resource loading priority is changed
    /// </summary>
    public static EventDescriptor<CdpEventArgs<ResourceChangedPriorityEventArgs>> ResourceChangedPriority =>
        _resourceChangedPriority ?? global::System.Threading.Interlocked.CompareExchange(ref _resourceChangedPriority, EventDescriptor<CdpEventArgs<ResourceChangedPriorityEventArgs>>.Create(
            "goog:cdp.Network.resourceChangedPriority",
            NetworkJsonSerializerContext.Default.ResourceChangedPriorityCdpEventArgs), null) ?? _resourceChangedPriority;
    private static EventDescriptor<CdpEventArgs<ResourceChangedPriorityEventArgs>>? _resourceChangedPriority;

    /// <summary>
    /// Fired when a signed exchange was received over the network
    /// </summary>
    public static EventDescriptor<CdpEventArgs<SignedExchangeReceivedEventArgs>> SignedExchangeReceived =>
        _signedExchangeReceived ?? global::System.Threading.Interlocked.CompareExchange(ref _signedExchangeReceived, EventDescriptor<CdpEventArgs<SignedExchangeReceivedEventArgs>>.Create(
            "goog:cdp.Network.signedExchangeReceived",
            NetworkJsonSerializerContext.Default.SignedExchangeReceivedCdpEventArgs), null) ?? _signedExchangeReceived;
    private static EventDescriptor<CdpEventArgs<SignedExchangeReceivedEventArgs>>? _signedExchangeReceived;

    /// <summary>
    /// Fired when HTTP response is available.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<ResponseReceivedEventArgs>> ResponseReceived =>
        _responseReceived ?? global::System.Threading.Interlocked.CompareExchange(ref _responseReceived, EventDescriptor<CdpEventArgs<ResponseReceivedEventArgs>>.Create(
            "goog:cdp.Network.responseReceived",
            NetworkJsonSerializerContext.Default.ResponseReceivedCdpEventArgs), null) ?? _responseReceived;
    private static EventDescriptor<CdpEventArgs<ResponseReceivedEventArgs>>? _responseReceived;

    /// <summary>
    /// Fired when WebSocket is closed.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebSocketClosedEventArgs>> WebSocketClosed =>
        _webSocketClosed ?? global::System.Threading.Interlocked.CompareExchange(ref _webSocketClosed, EventDescriptor<CdpEventArgs<WebSocketClosedEventArgs>>.Create(
            "goog:cdp.Network.webSocketClosed",
            NetworkJsonSerializerContext.Default.WebSocketClosedCdpEventArgs), null) ?? _webSocketClosed;
    private static EventDescriptor<CdpEventArgs<WebSocketClosedEventArgs>>? _webSocketClosed;

    /// <summary>
    /// Fired upon WebSocket creation.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebSocketCreatedEventArgs>> WebSocketCreated =>
        _webSocketCreated ?? global::System.Threading.Interlocked.CompareExchange(ref _webSocketCreated, EventDescriptor<CdpEventArgs<WebSocketCreatedEventArgs>>.Create(
            "goog:cdp.Network.webSocketCreated",
            NetworkJsonSerializerContext.Default.WebSocketCreatedCdpEventArgs), null) ?? _webSocketCreated;
    private static EventDescriptor<CdpEventArgs<WebSocketCreatedEventArgs>>? _webSocketCreated;

    /// <summary>
    /// Fired when WebSocket message error occurs.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebSocketFrameErrorEventArgs>> WebSocketFrameError =>
        _webSocketFrameError ?? global::System.Threading.Interlocked.CompareExchange(ref _webSocketFrameError, EventDescriptor<CdpEventArgs<WebSocketFrameErrorEventArgs>>.Create(
            "goog:cdp.Network.webSocketFrameError",
            NetworkJsonSerializerContext.Default.WebSocketFrameErrorCdpEventArgs), null) ?? _webSocketFrameError;
    private static EventDescriptor<CdpEventArgs<WebSocketFrameErrorEventArgs>>? _webSocketFrameError;

    /// <summary>
    /// Fired when WebSocket message is received.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebSocketFrameReceivedEventArgs>> WebSocketFrameReceived =>
        _webSocketFrameReceived ?? global::System.Threading.Interlocked.CompareExchange(ref _webSocketFrameReceived, EventDescriptor<CdpEventArgs<WebSocketFrameReceivedEventArgs>>.Create(
            "goog:cdp.Network.webSocketFrameReceived",
            NetworkJsonSerializerContext.Default.WebSocketFrameReceivedCdpEventArgs), null) ?? _webSocketFrameReceived;
    private static EventDescriptor<CdpEventArgs<WebSocketFrameReceivedEventArgs>>? _webSocketFrameReceived;

    /// <summary>
    /// Fired when WebSocket message is sent.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebSocketFrameSentEventArgs>> WebSocketFrameSent =>
        _webSocketFrameSent ?? global::System.Threading.Interlocked.CompareExchange(ref _webSocketFrameSent, EventDescriptor<CdpEventArgs<WebSocketFrameSentEventArgs>>.Create(
            "goog:cdp.Network.webSocketFrameSent",
            NetworkJsonSerializerContext.Default.WebSocketFrameSentCdpEventArgs), null) ?? _webSocketFrameSent;
    private static EventDescriptor<CdpEventArgs<WebSocketFrameSentEventArgs>>? _webSocketFrameSent;

    /// <summary>
    /// Fired when WebSocket handshake response becomes available.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebSocketHandshakeResponseReceivedEventArgs>> WebSocketHandshakeResponseReceived =>
        _webSocketHandshakeResponseReceived ?? global::System.Threading.Interlocked.CompareExchange(ref _webSocketHandshakeResponseReceived, EventDescriptor<CdpEventArgs<WebSocketHandshakeResponseReceivedEventArgs>>.Create(
            "goog:cdp.Network.webSocketHandshakeResponseReceived",
            NetworkJsonSerializerContext.Default.WebSocketHandshakeResponseReceivedCdpEventArgs), null) ?? _webSocketHandshakeResponseReceived;
    private static EventDescriptor<CdpEventArgs<WebSocketHandshakeResponseReceivedEventArgs>>? _webSocketHandshakeResponseReceived;

    /// <summary>
    /// Fired when WebSocket is about to initiate handshake.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebSocketWillSendHandshakeRequestEventArgs>> WebSocketWillSendHandshakeRequest =>
        _webSocketWillSendHandshakeRequest ?? global::System.Threading.Interlocked.CompareExchange(ref _webSocketWillSendHandshakeRequest, EventDescriptor<CdpEventArgs<WebSocketWillSendHandshakeRequestEventArgs>>.Create(
            "goog:cdp.Network.webSocketWillSendHandshakeRequest",
            NetworkJsonSerializerContext.Default.WebSocketWillSendHandshakeRequestCdpEventArgs), null) ?? _webSocketWillSendHandshakeRequest;
    private static EventDescriptor<CdpEventArgs<WebSocketWillSendHandshakeRequestEventArgs>>? _webSocketWillSendHandshakeRequest;

    /// <summary>
    /// Fired upon WebTransport creation.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebTransportCreatedEventArgs>> WebTransportCreated =>
        _webTransportCreated ?? global::System.Threading.Interlocked.CompareExchange(ref _webTransportCreated, EventDescriptor<CdpEventArgs<WebTransportCreatedEventArgs>>.Create(
            "goog:cdp.Network.webTransportCreated",
            NetworkJsonSerializerContext.Default.WebTransportCreatedCdpEventArgs), null) ?? _webTransportCreated;
    private static EventDescriptor<CdpEventArgs<WebTransportCreatedEventArgs>>? _webTransportCreated;

    /// <summary>
    /// Fired when WebTransport handshake is finished.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebTransportConnectionEstablishedEventArgs>> WebTransportConnectionEstablished =>
        _webTransportConnectionEstablished ?? global::System.Threading.Interlocked.CompareExchange(ref _webTransportConnectionEstablished, EventDescriptor<CdpEventArgs<WebTransportConnectionEstablishedEventArgs>>.Create(
            "goog:cdp.Network.webTransportConnectionEstablished",
            NetworkJsonSerializerContext.Default.WebTransportConnectionEstablishedCdpEventArgs), null) ?? _webTransportConnectionEstablished;
    private static EventDescriptor<CdpEventArgs<WebTransportConnectionEstablishedEventArgs>>? _webTransportConnectionEstablished;

    /// <summary>
    /// Fired when WebTransport is disposed.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<WebTransportClosedEventArgs>> WebTransportClosed =>
        _webTransportClosed ?? global::System.Threading.Interlocked.CompareExchange(ref _webTransportClosed, EventDescriptor<CdpEventArgs<WebTransportClosedEventArgs>>.Create(
            "goog:cdp.Network.webTransportClosed",
            NetworkJsonSerializerContext.Default.WebTransportClosedCdpEventArgs), null) ?? _webTransportClosed;
    private static EventDescriptor<CdpEventArgs<WebTransportClosedEventArgs>>? _webTransportClosed;

    /// <summary>
    /// Fired upon direct_socket.TCPSocket creation.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectTCPSocketCreatedEventArgs>> DirectTCPSocketCreated =>
        _directTCPSocketCreated ?? global::System.Threading.Interlocked.CompareExchange(ref _directTCPSocketCreated, EventDescriptor<CdpEventArgs<DirectTCPSocketCreatedEventArgs>>.Create(
            "goog:cdp.Network.directTCPSocketCreated",
            NetworkJsonSerializerContext.Default.DirectTCPSocketCreatedCdpEventArgs), null) ?? _directTCPSocketCreated;
    private static EventDescriptor<CdpEventArgs<DirectTCPSocketCreatedEventArgs>>? _directTCPSocketCreated;

    /// <summary>
    /// Fired when direct_socket.TCPSocket connection is opened.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectTCPSocketOpenedEventArgs>> DirectTCPSocketOpened =>
        _directTCPSocketOpened ?? global::System.Threading.Interlocked.CompareExchange(ref _directTCPSocketOpened, EventDescriptor<CdpEventArgs<DirectTCPSocketOpenedEventArgs>>.Create(
            "goog:cdp.Network.directTCPSocketOpened",
            NetworkJsonSerializerContext.Default.DirectTCPSocketOpenedCdpEventArgs), null) ?? _directTCPSocketOpened;
    private static EventDescriptor<CdpEventArgs<DirectTCPSocketOpenedEventArgs>>? _directTCPSocketOpened;

    /// <summary>
    /// Fired when direct_socket.TCPSocket is aborted.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectTCPSocketAbortedEventArgs>> DirectTCPSocketAborted =>
        _directTCPSocketAborted ?? global::System.Threading.Interlocked.CompareExchange(ref _directTCPSocketAborted, EventDescriptor<CdpEventArgs<DirectTCPSocketAbortedEventArgs>>.Create(
            "goog:cdp.Network.directTCPSocketAborted",
            NetworkJsonSerializerContext.Default.DirectTCPSocketAbortedCdpEventArgs), null) ?? _directTCPSocketAborted;
    private static EventDescriptor<CdpEventArgs<DirectTCPSocketAbortedEventArgs>>? _directTCPSocketAborted;

    /// <summary>
    /// Fired when direct_socket.TCPSocket is closed.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectTCPSocketClosedEventArgs>> DirectTCPSocketClosed =>
        _directTCPSocketClosed ?? global::System.Threading.Interlocked.CompareExchange(ref _directTCPSocketClosed, EventDescriptor<CdpEventArgs<DirectTCPSocketClosedEventArgs>>.Create(
            "goog:cdp.Network.directTCPSocketClosed",
            NetworkJsonSerializerContext.Default.DirectTCPSocketClosedCdpEventArgs), null) ?? _directTCPSocketClosed;
    private static EventDescriptor<CdpEventArgs<DirectTCPSocketClosedEventArgs>>? _directTCPSocketClosed;

    /// <summary>
    /// Fired when data is sent to tcp direct socket stream.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectTCPSocketChunkSentEventArgs>> DirectTCPSocketChunkSent =>
        _directTCPSocketChunkSent ?? global::System.Threading.Interlocked.CompareExchange(ref _directTCPSocketChunkSent, EventDescriptor<CdpEventArgs<DirectTCPSocketChunkSentEventArgs>>.Create(
            "goog:cdp.Network.directTCPSocketChunkSent",
            NetworkJsonSerializerContext.Default.DirectTCPSocketChunkSentCdpEventArgs), null) ?? _directTCPSocketChunkSent;
    private static EventDescriptor<CdpEventArgs<DirectTCPSocketChunkSentEventArgs>>? _directTCPSocketChunkSent;

    /// <summary>
    /// Fired when data is received from tcp direct socket stream.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectTCPSocketChunkReceivedEventArgs>> DirectTCPSocketChunkReceived =>
        _directTCPSocketChunkReceived ?? global::System.Threading.Interlocked.CompareExchange(ref _directTCPSocketChunkReceived, EventDescriptor<CdpEventArgs<DirectTCPSocketChunkReceivedEventArgs>>.Create(
            "goog:cdp.Network.directTCPSocketChunkReceived",
            NetworkJsonSerializerContext.Default.DirectTCPSocketChunkReceivedCdpEventArgs), null) ?? _directTCPSocketChunkReceived;
    private static EventDescriptor<CdpEventArgs<DirectTCPSocketChunkReceivedEventArgs>>? _directTCPSocketChunkReceived;

    /// <summary>
    /// 
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectUDPSocketJoinedMulticastGroupEventArgs>> DirectUDPSocketJoinedMulticastGroup =>
        _directUDPSocketJoinedMulticastGroup ?? global::System.Threading.Interlocked.CompareExchange(ref _directUDPSocketJoinedMulticastGroup, EventDescriptor<CdpEventArgs<DirectUDPSocketJoinedMulticastGroupEventArgs>>.Create(
            "goog:cdp.Network.directUDPSocketJoinedMulticastGroup",
            NetworkJsonSerializerContext.Default.DirectUDPSocketJoinedMulticastGroupCdpEventArgs), null) ?? _directUDPSocketJoinedMulticastGroup;
    private static EventDescriptor<CdpEventArgs<DirectUDPSocketJoinedMulticastGroupEventArgs>>? _directUDPSocketJoinedMulticastGroup;

    /// <summary>
    /// 
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectUDPSocketLeftMulticastGroupEventArgs>> DirectUDPSocketLeftMulticastGroup =>
        _directUDPSocketLeftMulticastGroup ?? global::System.Threading.Interlocked.CompareExchange(ref _directUDPSocketLeftMulticastGroup, EventDescriptor<CdpEventArgs<DirectUDPSocketLeftMulticastGroupEventArgs>>.Create(
            "goog:cdp.Network.directUDPSocketLeftMulticastGroup",
            NetworkJsonSerializerContext.Default.DirectUDPSocketLeftMulticastGroupCdpEventArgs), null) ?? _directUDPSocketLeftMulticastGroup;
    private static EventDescriptor<CdpEventArgs<DirectUDPSocketLeftMulticastGroupEventArgs>>? _directUDPSocketLeftMulticastGroup;

    /// <summary>
    /// Fired upon direct_socket.UDPSocket creation.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectUDPSocketCreatedEventArgs>> DirectUDPSocketCreated =>
        _directUDPSocketCreated ?? global::System.Threading.Interlocked.CompareExchange(ref _directUDPSocketCreated, EventDescriptor<CdpEventArgs<DirectUDPSocketCreatedEventArgs>>.Create(
            "goog:cdp.Network.directUDPSocketCreated",
            NetworkJsonSerializerContext.Default.DirectUDPSocketCreatedCdpEventArgs), null) ?? _directUDPSocketCreated;
    private static EventDescriptor<CdpEventArgs<DirectUDPSocketCreatedEventArgs>>? _directUDPSocketCreated;

    /// <summary>
    /// Fired when direct_socket.UDPSocket connection is opened.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectUDPSocketOpenedEventArgs>> DirectUDPSocketOpened =>
        _directUDPSocketOpened ?? global::System.Threading.Interlocked.CompareExchange(ref _directUDPSocketOpened, EventDescriptor<CdpEventArgs<DirectUDPSocketOpenedEventArgs>>.Create(
            "goog:cdp.Network.directUDPSocketOpened",
            NetworkJsonSerializerContext.Default.DirectUDPSocketOpenedCdpEventArgs), null) ?? _directUDPSocketOpened;
    private static EventDescriptor<CdpEventArgs<DirectUDPSocketOpenedEventArgs>>? _directUDPSocketOpened;

    /// <summary>
    /// Fired when direct_socket.UDPSocket is aborted.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectUDPSocketAbortedEventArgs>> DirectUDPSocketAborted =>
        _directUDPSocketAborted ?? global::System.Threading.Interlocked.CompareExchange(ref _directUDPSocketAborted, EventDescriptor<CdpEventArgs<DirectUDPSocketAbortedEventArgs>>.Create(
            "goog:cdp.Network.directUDPSocketAborted",
            NetworkJsonSerializerContext.Default.DirectUDPSocketAbortedCdpEventArgs), null) ?? _directUDPSocketAborted;
    private static EventDescriptor<CdpEventArgs<DirectUDPSocketAbortedEventArgs>>? _directUDPSocketAborted;

    /// <summary>
    /// Fired when direct_socket.UDPSocket is closed.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectUDPSocketClosedEventArgs>> DirectUDPSocketClosed =>
        _directUDPSocketClosed ?? global::System.Threading.Interlocked.CompareExchange(ref _directUDPSocketClosed, EventDescriptor<CdpEventArgs<DirectUDPSocketClosedEventArgs>>.Create(
            "goog:cdp.Network.directUDPSocketClosed",
            NetworkJsonSerializerContext.Default.DirectUDPSocketClosedCdpEventArgs), null) ?? _directUDPSocketClosed;
    private static EventDescriptor<CdpEventArgs<DirectUDPSocketClosedEventArgs>>? _directUDPSocketClosed;

    /// <summary>
    /// Fired when message is sent to udp direct socket stream.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectUDPSocketChunkSentEventArgs>> DirectUDPSocketChunkSent =>
        _directUDPSocketChunkSent ?? global::System.Threading.Interlocked.CompareExchange(ref _directUDPSocketChunkSent, EventDescriptor<CdpEventArgs<DirectUDPSocketChunkSentEventArgs>>.Create(
            "goog:cdp.Network.directUDPSocketChunkSent",
            NetworkJsonSerializerContext.Default.DirectUDPSocketChunkSentCdpEventArgs), null) ?? _directUDPSocketChunkSent;
    private static EventDescriptor<CdpEventArgs<DirectUDPSocketChunkSentEventArgs>>? _directUDPSocketChunkSent;

    /// <summary>
    /// Fired when message is received from udp direct socket stream.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DirectUDPSocketChunkReceivedEventArgs>> DirectUDPSocketChunkReceived =>
        _directUDPSocketChunkReceived ?? global::System.Threading.Interlocked.CompareExchange(ref _directUDPSocketChunkReceived, EventDescriptor<CdpEventArgs<DirectUDPSocketChunkReceivedEventArgs>>.Create(
            "goog:cdp.Network.directUDPSocketChunkReceived",
            NetworkJsonSerializerContext.Default.DirectUDPSocketChunkReceivedCdpEventArgs), null) ?? _directUDPSocketChunkReceived;
    private static EventDescriptor<CdpEventArgs<DirectUDPSocketChunkReceivedEventArgs>>? _directUDPSocketChunkReceived;

    /// <summary>
    /// Fired when additional information about a requestWillBeSent event is available from the
    /// network stack. Not every requestWillBeSent event will have an additional
    /// requestWillBeSentExtraInfo fired for it, and there is no guarantee whether requestWillBeSent
    /// or requestWillBeSentExtraInfo will be fired first for the same request.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<RequestWillBeSentExtraInfoEventArgs>> RequestWillBeSentExtraInfo =>
        _requestWillBeSentExtraInfo ?? global::System.Threading.Interlocked.CompareExchange(ref _requestWillBeSentExtraInfo, EventDescriptor<CdpEventArgs<RequestWillBeSentExtraInfoEventArgs>>.Create(
            "goog:cdp.Network.requestWillBeSentExtraInfo",
            NetworkJsonSerializerContext.Default.RequestWillBeSentExtraInfoCdpEventArgs), null) ?? _requestWillBeSentExtraInfo;
    private static EventDescriptor<CdpEventArgs<RequestWillBeSentExtraInfoEventArgs>>? _requestWillBeSentExtraInfo;

    /// <summary>
    /// Fired when additional information about a responseReceived event is available from the network
    /// stack. Not every responseReceived event will have an additional responseReceivedExtraInfo for
    /// it, and responseReceivedExtraInfo may be fired before or after responseReceived.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<ResponseReceivedExtraInfoEventArgs>> ResponseReceivedExtraInfo =>
        _responseReceivedExtraInfo ?? global::System.Threading.Interlocked.CompareExchange(ref _responseReceivedExtraInfo, EventDescriptor<CdpEventArgs<ResponseReceivedExtraInfoEventArgs>>.Create(
            "goog:cdp.Network.responseReceivedExtraInfo",
            NetworkJsonSerializerContext.Default.ResponseReceivedExtraInfoCdpEventArgs), null) ?? _responseReceivedExtraInfo;
    private static EventDescriptor<CdpEventArgs<ResponseReceivedExtraInfoEventArgs>>? _responseReceivedExtraInfo;

    /// <summary>
    /// Fired when 103 Early Hints headers is received in addition to the common response.
    /// Not every responseReceived event will have an responseReceivedEarlyHints fired.
    /// Only one responseReceivedEarlyHints may be fired for eached responseReceived event.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<ResponseReceivedEarlyHintsEventArgs>> ResponseReceivedEarlyHints =>
        _responseReceivedEarlyHints ?? global::System.Threading.Interlocked.CompareExchange(ref _responseReceivedEarlyHints, EventDescriptor<CdpEventArgs<ResponseReceivedEarlyHintsEventArgs>>.Create(
            "goog:cdp.Network.responseReceivedEarlyHints",
            NetworkJsonSerializerContext.Default.ResponseReceivedEarlyHintsCdpEventArgs), null) ?? _responseReceivedEarlyHints;
    private static EventDescriptor<CdpEventArgs<ResponseReceivedEarlyHintsEventArgs>>? _responseReceivedEarlyHints;

    /// <summary>
    /// Fired exactly once for each Trust Token operation. Depending on
    /// the type of the operation and whether the operation succeeded or
    /// failed, the event is fired before the corresponding request was sent
    /// or after the response was received.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<TrustTokenOperationDoneEventArgs>> TrustTokenOperationDone =>
        _trustTokenOperationDone ?? global::System.Threading.Interlocked.CompareExchange(ref _trustTokenOperationDone, EventDescriptor<CdpEventArgs<TrustTokenOperationDoneEventArgs>>.Create(
            "goog:cdp.Network.trustTokenOperationDone",
            NetworkJsonSerializerContext.Default.TrustTokenOperationDoneCdpEventArgs), null) ?? _trustTokenOperationDone;
    private static EventDescriptor<CdpEventArgs<TrustTokenOperationDoneEventArgs>>? _trustTokenOperationDone;

    /// <summary>
    /// Fired once security policy has been updated.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<PolicyUpdatedEventArgs>> PolicyUpdated =>
        _policyUpdated ?? global::System.Threading.Interlocked.CompareExchange(ref _policyUpdated, EventDescriptor<CdpEventArgs<PolicyUpdatedEventArgs>>.Create(
            "goog:cdp.Network.policyUpdated",
            NetworkJsonSerializerContext.Default.PolicyUpdatedCdpEventArgs), null) ?? _policyUpdated;
    private static EventDescriptor<CdpEventArgs<PolicyUpdatedEventArgs>>? _policyUpdated;

    /// <summary>
    /// Is sent whenever a new report is added.
    /// And after 'enableReportingApi' for all existing reports.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<ReportingApiReportAddedEventArgs>> ReportingApiReportAdded =>
        _reportingApiReportAdded ?? global::System.Threading.Interlocked.CompareExchange(ref _reportingApiReportAdded, EventDescriptor<CdpEventArgs<ReportingApiReportAddedEventArgs>>.Create(
            "goog:cdp.Network.reportingApiReportAdded",
            NetworkJsonSerializerContext.Default.ReportingApiReportAddedCdpEventArgs), null) ?? _reportingApiReportAdded;
    private static EventDescriptor<CdpEventArgs<ReportingApiReportAddedEventArgs>>? _reportingApiReportAdded;

    /// <summary>
    /// 
    /// </summary>
    public static EventDescriptor<CdpEventArgs<ReportingApiReportUpdatedEventArgs>> ReportingApiReportUpdated =>
        _reportingApiReportUpdated ?? global::System.Threading.Interlocked.CompareExchange(ref _reportingApiReportUpdated, EventDescriptor<CdpEventArgs<ReportingApiReportUpdatedEventArgs>>.Create(
            "goog:cdp.Network.reportingApiReportUpdated",
            NetworkJsonSerializerContext.Default.ReportingApiReportUpdatedCdpEventArgs), null) ?? _reportingApiReportUpdated;
    private static EventDescriptor<CdpEventArgs<ReportingApiReportUpdatedEventArgs>>? _reportingApiReportUpdated;

    /// <summary>
    /// 
    /// </summary>
    public static EventDescriptor<CdpEventArgs<ReportingApiEndpointsChangedForOriginEventArgs>> ReportingApiEndpointsChangedForOrigin =>
        _reportingApiEndpointsChangedForOrigin ?? global::System.Threading.Interlocked.CompareExchange(ref _reportingApiEndpointsChangedForOrigin, EventDescriptor<CdpEventArgs<ReportingApiEndpointsChangedForOriginEventArgs>>.Create(
            "goog:cdp.Network.reportingApiEndpointsChangedForOrigin",
            NetworkJsonSerializerContext.Default.ReportingApiEndpointsChangedForOriginCdpEventArgs), null) ?? _reportingApiEndpointsChangedForOrigin;
    private static EventDescriptor<CdpEventArgs<ReportingApiEndpointsChangedForOriginEventArgs>>? _reportingApiEndpointsChangedForOrigin;

    /// <summary>
    /// Triggered when the initial set of device bound sessions is added.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DeviceBoundSessionsAddedEventArgs>> DeviceBoundSessionsAdded =>
        _deviceBoundSessionsAdded ?? global::System.Threading.Interlocked.CompareExchange(ref _deviceBoundSessionsAdded, EventDescriptor<CdpEventArgs<DeviceBoundSessionsAddedEventArgs>>.Create(
            "goog:cdp.Network.deviceBoundSessionsAdded",
            NetworkJsonSerializerContext.Default.DeviceBoundSessionsAddedCdpEventArgs), null) ?? _deviceBoundSessionsAdded;
    private static EventDescriptor<CdpEventArgs<DeviceBoundSessionsAddedEventArgs>>? _deviceBoundSessionsAdded;

    /// <summary>
    /// Triggered when a device bound session event occurs.
    /// </summary>
    public static EventDescriptor<CdpEventArgs<DeviceBoundSessionEventOccurredEventArgs>> DeviceBoundSessionEventOccurred =>
        _deviceBoundSessionEventOccurred ?? global::System.Threading.Interlocked.CompareExchange(ref _deviceBoundSessionEventOccurred, EventDescriptor<CdpEventArgs<DeviceBoundSessionEventOccurredEventArgs>>.Create(
            "goog:cdp.Network.deviceBoundSessionEventOccurred",
            NetworkJsonSerializerContext.Default.DeviceBoundSessionEventOccurredCdpEventArgs), null) ?? _deviceBoundSessionEventOccurred;
    private static EventDescriptor<CdpEventArgs<DeviceBoundSessionEventOccurredEventArgs>>? _deviceBoundSessionEventOccurred;

}
