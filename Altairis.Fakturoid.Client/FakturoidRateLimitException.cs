namespace Altairis.Fakturoid.Client;

/// <summary>
/// Thrown when the API answers 429 Too Many Requests. The quota and window come from the rate-limit headers (e.g. 400 requests per 60 s); wait <see cref="RemainingInterval"/> seconds before retrying.
/// </summary>
public class FakturoidRateLimitException : FakturoidException {

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidRateLimitException"/> class.
    /// </summary>
    /// <param name="response">The HTTP response to get exception information from.</param>
    /// <param name="responseBody">The response body, already read; may be null.</param>
    internal FakturoidRateLimitException(HttpResponseMessage response, string responseBody)
        : base(response, responseBody) {

        this.RateLimit = FakturoidRateLimit.FromHeaders(response.Headers);
    }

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
    /// Gets the number of seconds until the window resets; wait this long before retrying.
    /// </summary>
    /// <value>
    /// The seconds until reset, or null when unknown.
    /// </value>
    public int? RemainingInterval => this.RateLimit?.RemainingInterval;

}
