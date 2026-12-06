using System.Net;

namespace Graspea.Fakturoid.Client;

/// <summary>
/// Settings of a <see cref="FakturoidContext"/> and of its static methods. A context copies them when it is created, so changing the object afterwards has no effect on it.
/// </summary>
public sealed class FakturoidContextOptions {

    internal static readonly Uri ProductionBaseAddress = new("https://app.fakturoid.cz/api/v3/");

    /// <summary>
    /// Gets or sets the account name, the slug in the API URL. Required by the constructors; the static methods ignore it.
    /// </summary>
    public string AccountName { get; set; }

    /// <summary>
    /// Gets or sets the client ID of the OAuth 2 application. Required.
    /// </summary>
    public string ClientId { get; set; }

    /// <summary>
    /// Gets or sets the client secret of the OAuth 2 application. Required unless <see cref="ClientSecretProvider"/> is set; setting both is an error.
    /// </summary>
    public string ClientSecret { get; set; }

    /// <summary>
    /// Gets or sets a function that returns the client secret. It is called before every attempt, so a rotated secret is used by the next request
    /// without a new context. Use it instead of <see cref="ClientSecret"/>; a null or empty result throws <see cref="InvalidOperationException"/> before any request.
    /// </summary>
    public Func<string> ClientSecretProvider { get; set; }

    /// <summary>
    /// Gets or sets the refresh token of the Authorization Code Flow. Null or empty uses the Client Credentials Flow,
    /// unless <see cref="OAuthFlow"/> is <see cref="FakturoidOAuthFlow.AuthorizationCode"/>, which makes it an error.
    /// </summary>
    public string RefreshToken { get; set; }

    /// <summary>
    /// Gets or sets the OAuth 2 flow. The default, <see cref="FakturoidOAuthFlow.Automatic"/>, keeps the choice of earlier versions.
    /// Set an explicit flow to have the settings checked before any request: <see cref="FakturoidOAuthFlow.AuthorizationCode"/> requires <see cref="RefreshToken"/>
    /// (null, empty or white space throws <see cref="ArgumentException"/>), and <see cref="FakturoidOAuthFlow.ClientCredentials"/> forbids it.
    /// A value that is not defined throws <see cref="ArgumentException"/>. The value is copied when a context is created.
    /// </summary>
    public FakturoidOAuthFlow OAuthFlow { get; set; }

    /// <summary>
    /// Gets or sets the User-Agent header sent with every request. Required: Fakturoid wants the name of your application and a technical contact,
    /// <c>"YourAppName (admin@example.com)"</c>, in printable ASCII, and rejects requests without it.
    /// </summary>
    public string UserAgent { get; set; }

    /// <summary>
    /// Gets or sets where the access tokens are kept. Set, the library reads it before every attempt and keeps no token of its own in front of it.
    /// Null uses the built-in store: in memory, shared by all contexts of the process.
    /// </summary>
    public IFakturoidAccessTokenCache AccessTokenCache { get; set; }

    /// <summary>
    /// Gets or sets the root of the API: an absolute https URI without user info, query or fragment; a missing trailing slash is added.
    /// The default is <c>https://app.fakturoid.cz/api/v3/</c>.
    /// </summary>
    public Uri BaseAddress { get; set; } = ProductionBaseAddress;

    /// <summary>
    /// Gets or sets the time one request may take: a token request or one attempt of an API request, including its body; for a download,
    /// the time to the response headers and the longest pause of the body. The default is 30 seconds; <see cref="Timeout.InfiniteTimeSpan"/> turns it off.
    /// When it runs out the attempt fails with <see cref="TimeoutException"/>, and the retry rules decide whether another one follows.
    /// </summary>
    public TimeSpan AttemptTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Gets or sets the time one call may take, with its token request, retries and waits. The default is 100 seconds; <see cref="Timeout.InfiniteTimeSpan"/> turns it off.
    /// A download is covered as a whole, including the copy into the caller's stream: the writes to the stream get the operation token, and a single stalled read
    /// is still bounded by <see cref="AttemptTimeout"/>. When it runs out the call throws <see cref="TimeoutException"/>.
    /// </summary>
    public TimeSpan OperationTimeout { get; set; } = TimeSpan.FromSeconds(100);

    /// <summary>
    /// Gets or sets how many times a failed request is sent again. The default is 3; 0 sends each request once.
    /// HTTP 429 is retried for every method; 408, 500, 502, 503, 504, a failure without a response and an <see cref="AttemptTimeout"/> only for GET, PUT and DELETE,
    /// or for POST and PATCH when <see cref="AllowWriteRetries"/> is set. The single resend after HTTP 401 with a new access token is not counted.
    /// </summary>
    /// <remarks>
    /// The token request follows the retry table of the operation that needs it: a token request inside a POST is not retried after HTTP 500, one inside a GET is.
    /// <see cref="FakturoidContext.GetAccessTokenAsync"/> is a read. A retry layer of the host (a resilience handler on the supplied client) resends the token the library attached,
    /// which had at least 5 minutes left when it was attached; when the API answers such a resend with HTTP 401, the library resends once with a new token.
    /// Set it to 0 when the host retries.
    /// </remarks>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Gets or sets whether POST and PATCH requests are retried like GET, PUT and DELETE (after HTTP 408, 500, 502, 503, 504, a failure without a response or <see cref="AttemptTimeout"/>).
    /// The default is false, and the value is copied when the context is created. Set it only for a context whose writes are safe to repeat: a retried write the server had already
    /// applied is applied twice, for example as a second invoice. A host that wants retried writes for some calls uses a second context, which shares the transport and the access tokens.
    /// Without it, POST and PATCH are retried only after HTTP 429 and resent once after HTTP 401 with a new access token; both mean the server did not apply the request.
    /// </summary>
    public bool AllowWriteRetries { get; set; }

    /// <summary>
    /// Gets or sets the wait before the first retry when the server signals none; it doubles with every retry, with random jitter. The default is 1 second.
    /// </summary>
    public TimeSpan RetryBaseDelay { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Gets or sets the longest wait before a retry. When the server asks for a longer wait (Retry-After, or the reset time of the rate limit on HTTP 429),
    /// or the wait would outlast <see cref="OperationTimeout"/>, the call fails at once. The default is 60 seconds.
    /// </summary>
    public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Gets or sets how long the default transport keeps a connection before it opens a new one, which resolves DNS again. The default is 5 minutes.
    /// Only the default transport uses it, and it is one per process: the first context or static call that uses it sets the value, and one with another value throws <see cref="ArgumentException"/>.
    /// </summary>
    public TimeSpan ConnectionLifetime { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Gets or sets the maximum number of concurrent connections of the default transport to the API host. Null means 20 on modern .NET and sets no limit on .NET Framework,
    /// where a value set here is written to the API host's ServicePoint and so applies to all code of the process that calls the API host. In an app that targets .NET Framework 4.6.1 to 4.7.1,
    /// the System.Net.Http 4.2.0.0 that the build adds for .NET Standard libraries writes the limit of every handler (<c>ServicePointManager.DefaultConnectionLimit</c> unless set)
    /// on each request, so there the latest request to the API host sets the limit. Process-wide like <see cref="ConnectionLifetime"/>.
    /// On .NET Framework the limit is the one of the API host and covers all connections. On .NET 8 and 9 (the .NET Standard 2.0 build) it applies to each handler: when the library
    /// replaces its handler after <see cref="ConnectionLifetime"/>, the old handler keeps its connections until its running requests finish, so for that time the connections to the API host
    /// can exceed the value by up to this value for each handler still finishing.
    /// </summary>
    public int? MaxConnectionsPerServer { get; set; }

    /// <summary>
    /// Gets or sets the observer of the operations of the contexts and static calls created with these options; null (the default) observes nothing.
    /// It is called on the flow of every call, so it must be thread-safe and quick. The context copies the reference when it is created.
    /// </summary>
    public FakturoidObserver Observer { get; set; }

    /// <summary>
    /// Gets or sets the function that receives a refresh token returned in the answer to a refresh_token grant when it is not blank and differs from <see cref="RefreshToken"/>.
    /// Fakturoid's documented refresh response contains no refresh token and its documentation does not describe rotation; this is a safeguard for an answer that does.
    /// Store <see cref="FakturoidRefreshTokenRotation.RefreshToken"/> durably before the returned task completes, and only while the stored value still is
    /// <see cref="FakturoidRefreshTokenRotation.PreviousRefreshToken"/>; then create contexts with it. A context never changes its own refresh token.
    /// Null (the default) keeps the behaviour of earlier versions: the returned value is not used.
    /// </summary>
    /// <remarks>
    /// Only the call that led the token request runs the function, once per such answer, after the access token of the answer is stored and released to the calls that waited for it.
    /// The calls that waited never wait for the function, and a function that calls the library cannot deadlock on its token request.
    /// The function gets the cancellation token of the call that runs it, so a cancel or <see cref="OperationTimeout"/> during the function ends that call as usual, and the function is not awaited further.
    /// Then the returned refresh token can be lost: store it first, and do the rest of the work afterwards.
    /// When the function throws, that call throws <see cref="FakturoidRefreshTokenHandoverException"/> without sending an API request and without a retry, and the other calls keep using the access token.
    /// It is not called for the Client Credentials Flow, for a returned value that is blank or equal to the one sent, or by <see cref="FakturoidContext.ExchangeAuthorizationCodeAsync"/>.
    /// Give every options object with the same refresh token the same function, and make it thread-safe and idempotent: different connections call it concurrently, and one connection can call it again.
    /// The library puts no token into an event, observer payload, telemetry or message; the exception of the function, which is the inner exception of <see cref="FakturoidRefreshTokenHandoverException"/>, is yours and is not changed.
    /// </remarks>
    public Func<FakturoidRefreshTokenRotation, CancellationToken, Task> OnRefreshTokenRotated { get; set; }

    /// <summary>
    /// Lets the tests use http on a loopback IP address. Any other http address is still refused.
    /// </summary>
    internal bool AllowInsecureBaseAddress { get; set; }

    /// <summary>
    /// The clock of token expiry, of Retry-After dates and of the remaining operation time; the tests replace it.
    /// </summary>
    internal Func<DateTimeOffset> UtcNow { get; set; } = () => DateTimeOffset.UtcNow;

    /// <summary>
    /// The wait before a retry; the tests replace it.
    /// </summary>
    internal Func<TimeSpan, CancellationToken, Task> Delay { get; set; } = Task.Delay;

    /// <summary>
    /// The jitter of the back-off, a number from 0 to 1; the tests replace it.
    /// </summary>
    internal Func<double> Jitter { get; set; } = NextJitter;

    private static readonly Random JitterSource = new();

    /// <summary>
    /// Checks the settings and returns the copy a context or a static call keeps, with the normalized base address.
    /// </summary>
    /// <param name="options">The settings.</param>
    /// <param name="use">What the copy is for: a context needs an account name, a static call ignores it, and the flow rules differ by use.</param>
    /// <returns>The checked copy.</returns>
    /// <exception cref="ArgumentNullException">options</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid; the message names it.</exception>
    internal static FakturoidContextOptions Validate(FakturoidContextOptions options, OptionsUse use) {
        if (options == null) throw new ArgumentNullException(nameof(options));

        var copy = (FakturoidContextOptions)options.MemberwiseClone();
        if (use == OptionsUse.Context) Require(copy.AccountName, nameof(AccountName)); else copy.AccountName = null;
        Require(copy.ClientId, nameof(ClientId));
        if ((copy.ClientSecretProvider == null) == string.IsNullOrWhiteSpace(copy.ClientSecret)) throw new ArgumentException("Set either ClientSecret or ClientSecretProvider.", copy.ClientSecretProvider == null ? nameof(ClientSecret) : nameof(ClientSecretProvider));
        Require(copy.UserAgent, nameof(UserAgent));
        if (!IsValidUserAgent(copy.UserAgent)) throw new ArgumentException("UserAgent must name your application and a technical contact in printable ASCII, e.g. \"YourAppName (admin@example.com)\".", nameof(UserAgent));
        CheckFlow(copy, use);
        copy.BaseAddress = NormalizeBaseAddress(copy.BaseAddress, copy.AllowInsecureBaseAddress);
        CheckTimeout(copy.AttemptTimeout, nameof(AttemptTimeout));
        CheckTimeout(copy.OperationTimeout, nameof(OperationTimeout));
        CheckDelay(copy.RetryBaseDelay, nameof(RetryBaseDelay));
        CheckDelay(copy.MaxRetryDelay, nameof(MaxRetryDelay));
        if (copy.MaxRetries < 0) throw new ArgumentException("MaxRetries must be zero or more.", nameof(MaxRetries));
        if (copy.ConnectionLifetime <= TimeSpan.Zero || copy.ConnectionLifetime.TotalMilliseconds > int.MaxValue) throw new ArgumentException("ConnectionLifetime must be greater than zero and at most int.MaxValue milliseconds.", nameof(ConnectionLifetime));
        if (copy.MaxConnectionsPerServer < 1) throw new ArgumentException("MaxConnectionsPerServer must be null or at least 1.", nameof(MaxConnectionsPerServer));
        return copy;
    }

    // The flow rules. A failure names the setting and never holds its value. Automatic keeps the checks of earlier versions.
    private static void CheckFlow(FakturoidContextOptions options, OptionsUse use) {
        var flow = options.OAuthFlow;
        if (!Enum.IsDefined(typeof(FakturoidOAuthFlow), flow)) throw new ArgumentException("OAuthFlow is not a defined value.", nameof(OAuthFlow));
        var hasToken = !string.IsNullOrEmpty(options.RefreshToken);
        switch (use) {
            case OptionsUse.Exchange:
                if (flow == FakturoidOAuthFlow.ClientCredentials) throw new ArgumentException("The Client Credentials Flow has no authorization code to exchange.", nameof(OAuthFlow));
                break;
            case OptionsUse.Revoke:
                if (flow == FakturoidOAuthFlow.ClientCredentials) throw new ArgumentException("The Client Credentials Flow has no refresh token to revoke.", nameof(OAuthFlow));
                Require(options.RefreshToken, nameof(RefreshToken));
                break;
            default:
                if (flow == FakturoidOAuthFlow.AuthorizationCode) Require(options.RefreshToken, nameof(RefreshToken));
                else if (flow == FakturoidOAuthFlow.ClientCredentials && hasToken) throw new ArgumentException("RefreshToken must be empty for the Client Credentials Flow.", nameof(RefreshToken));
                break;
        }
    }

    private static void Require(string value, string name) {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException(name + " is required.", name);
    }

    private static void CheckTimeout(TimeSpan value, string name) {
        if (value != Timeout.InfiniteTimeSpan && (value <= TimeSpan.Zero || value.TotalMilliseconds > int.MaxValue)) throw new ArgumentException(name + " must be greater than zero and at most int.MaxValue milliseconds, or Timeout.InfiniteTimeSpan.", name);
    }

    private static void CheckDelay(TimeSpan value, string name) {
        if (value < TimeSpan.Zero || value.TotalMilliseconds > int.MaxValue) throw new ArgumentException(name + " must be zero or more and at most int.MaxValue milliseconds.", name);
    }

    // One Random under a lock: the same code on both target frameworks (netstandard2.0 has no Random.Shared).
    private static double NextJitter() {
        lock (JitterSource) return JitterSource.NextDouble();
    }

    // Printable ASCII (no CR, LF or other control character, no non-ASCII letter), then "name (contact)": a name, then an e-mail address in parentheses.
    private static bool IsValidUserAgent(string value) {
        if (value.Any(c => c < ' ' || c > '~')) return false;
        var open = value.IndexOf('(');
        var close = value.LastIndexOf(')');
        return open > 0 && value.Substring(0, open).Trim().Length > 0 && close > open && IsEmailLike(value.Substring(open + 1, close - open - 1).Trim());
    }

    // Something@something.something without spaces or more parentheses: a technical contact, not a full address validation.
    private static bool IsEmailLike(string value) {
        var at = value.IndexOf('@');
        var dot = value.LastIndexOf('.');
        return at > 0 && dot > at + 1 && dot < value.Length - 1 && value.IndexOf('@', at + 1) < 0 && value.All(c => c != ' ' && c != '(' && c != ')');
    }

    private static Uri NormalizeBaseAddress(Uri value, bool allowInsecure) {
        const string Rule = "BaseAddress must be an absolute https URI without user info, query or fragment.";
        if (value == null || !value.IsAbsoluteUri) throw new ArgumentException(Rule, nameof(BaseAddress));
        var loopbackHttp = allowInsecure && value.Scheme == Uri.UriSchemeHttp && IPAddress.TryParse(value.DnsSafeHost, out var address) && IPAddress.IsLoopback(address);
        if ((value.Scheme != Uri.UriSchemeHttps && !loopbackHttp) || value.UserInfo.Length > 0 || value.Query.Length > 0 || value.Fragment.Length > 0) throw new ArgumentException(Rule, nameof(BaseAddress));

        // Without the slash, the last segment would be dropped when a relative URI is resolved against it.
        return value.AbsolutePath.EndsWith("/", StringComparison.Ordinal) ? value : new Uri(value.AbsoluteUri + "/");
    }

}

/// <summary>
/// What a checked copy of <see cref="FakturoidContextOptions"/> is used for.
/// </summary>
internal enum OptionsUse {
    Context,
    CurrentUser,
    Exchange,
    Revoke,
}
