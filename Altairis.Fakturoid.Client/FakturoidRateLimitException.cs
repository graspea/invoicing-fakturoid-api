using System.Net.Http.Headers;

namespace Altairis.Fakturoid.Client;

/// <summary>
/// Thrown when the API answers 429 Too Many Requests and the library does not retry: <see cref="FakturoidContextOptions.MaxRetries"/> is used up,
/// or the wait the server asks for (<see cref="RetryAfter"/>) is longer than <see cref="FakturoidContextOptions.MaxRetryDelay"/> or the time left of the call.
/// The quota and window come from the rate-limit headers (e.g. 400 requests per 60 s).
/// </summary>
public class FakturoidRateLimitException : FakturoidException {

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidRateLimitException"/> class.
    /// </summary>
    /// <param name="statusCode">The status code of the response.</param>
    /// <param name="responseHeaders">A copy of the response and content headers, keyed case-insensitively; null for none.</param>
    /// <param name="responseBody">The response body, already read; may be null.</param>
    /// <param name="now">The current time, for a Retry-After date.</param>
    internal FakturoidRateLimitException(System.Net.HttpStatusCode statusCode, IReadOnlyDictionary<string, IReadOnlyList<string>> responseHeaders, string responseBody, DateTimeOffset now)
        : base(statusCode, responseHeaders, responseBody) {

        this.RateLimit = FakturoidRateLimit.FromHeaders(this.ResponseHeaders);
        var header = GetRetryAfter(this.ResponseHeaders, now);
        this.RetryAfterFromHeader = header != null;
        this.RetryAfter = header ?? (this.RemainingInterval is int seconds ? TimeSpan.FromSeconds(Math.Max(0, seconds)) : null);
    }

    /// <summary>
    /// Gets whether <see cref="RetryAfter"/> comes from the Retry-After header (true) or from the reset time of the rate limit (false); for the observer's delay source.
    /// </summary>
    internal bool RetryAfterFromHeader { get; }

    /// <summary>
    /// Gets the wait the server asked for before the next request: the Retry-After header (seconds or a date), else the reset time of the rate limit.
    /// </summary>
    /// <value>
    /// The wait, or null when the response carried neither header.
    /// </value>
    public TimeSpan? RetryAfter { get; private set; }

    /// <summary>
    /// Gets the rate-limit state reported with the response.
    /// </summary>
    /// <value>
    /// The rate-limit state, or null when the response carried no rate-limit headers.
    /// </value>
    public FakturoidRateLimit RateLimit { get; private set; }

    /// <summary>
    /// Gets the maximum number of requests per window.
    /// </summary>
    /// <value>
    /// The quota, or null when unknown.
    /// </value>
    public int? PolicyQuantity => this.RateLimit?.PolicyQuantity;

    /// <summary>
    /// Gets the length of the window in seconds.
    /// </summary>
    /// <value>
    /// The window length in seconds, or null when unknown.
    /// </value>
    public int? PolicyInterval => this.RateLimit?.PolicyInterval;

    /// <summary>
    /// Gets the number of requests left in the current window.
    /// </summary>
    /// <value>
    /// The remaining requests, or null when unknown.
    /// </value>
    public int? RemainingQuantity => this.RateLimit?.RemainingQuantity;

    /// <summary>
    /// Gets the number of seconds until the window resets.
    /// </summary>
    /// <value>
    /// The seconds until reset, or null when unknown.
    /// </value>
    public int? RemainingInterval => this.RateLimit?.RemainingInterval;

    /// <summary>
    /// Reads the Retry-After header: a number of seconds or an HTTP date.
    /// </summary>
    /// <param name="headers">The response headers, keyed case-insensitively.</param>
    /// <param name="now">The current time, for a date.</param>
    /// <returns>The wait, zero for a date in the past, or null when the header is missing or not valid.</returns>
    internal static TimeSpan? GetRetryAfter(IReadOnlyDictionary<string, IReadOnlyList<string>> headers, DateTimeOffset now) {
        if (!headers.TryGetValue("Retry-After", out var values) || values.Count == 0 || !RetryConditionHeaderValue.TryParse(values[0], out var value)) return null;
        var wait = value.Delta ?? (value.Date.Value - now);
        return wait < TimeSpan.Zero ? TimeSpan.Zero : wait;
    }

}
