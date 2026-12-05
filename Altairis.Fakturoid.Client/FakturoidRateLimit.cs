using System.Globalization;
using System.Net.Http.Headers;

namespace Altairis.Fakturoid.Client;

/// <summary>
/// Rate-limit state reported by the API in the X-RateLimit-Policy and X-RateLimit response headers.
/// </summary>
public sealed class FakturoidRateLimit {

    /// <summary>
    /// Gets the maximum number of requests per window (<c>q</c> of the X-RateLimit-Policy header).
    /// </summary>
    /// <value>
    /// The quota, or null when the header was not present.
    /// </value>
    public int? PolicyQuantity { get; private set; }

    /// <summary>
    /// Gets the length of the window in seconds (<c>w</c> of the X-RateLimit-Policy header).
    /// </summary>
    /// <value>
    /// The window length in seconds, or null when the header was not present.
    /// </value>
    public int? PolicyInterval { get; private set; }

    /// <summary>
    /// Gets the number of requests left in the current window (<c>r</c> of the X-RateLimit header).
    /// </summary>
    /// <value>
    /// The remaining requests, or null when the header was not present.
    /// </value>
    public int? RemainingQuantity { get; private set; }

    /// <summary>
    /// Gets the number of seconds until the current window resets (<c>t</c> of the X-RateLimit header).
    /// </summary>
    /// <value>
    /// The seconds until reset, or null when the header was not present.
    /// </value>
    public int? RemainingInterval { get; private set; }

    /// <summary>
    /// Reads the rate-limit headers of a response.
    /// </summary>
    /// <param name="headers">The response headers.</param>
    /// <returns>The rate-limit state, or null when neither header is present.</returns>
    internal static FakturoidRateLimit FromHeaders(HttpResponseHeaders headers) {
        if (headers == null) return null;
        var hasPolicy = headers.TryGetValues("X-RateLimit-Policy", out var policy);
        var hasRemaining = headers.TryGetValues("X-RateLimit", out var remaining);
        if (!hasPolicy && !hasRemaining) return null;

        var result = new FakturoidRateLimit();
        if (hasPolicy) {
            result.PolicyQuantity = ReadValue(policy, "q");
            result.PolicyInterval = ReadValue(policy, "w");
        }
        if (hasRemaining) {
            result.RemainingQuantity = ReadValue(remaining, "r");
            result.RemainingInterval = ReadValue(remaining, "t");
        }
        return result;
    }

    private static int? ReadValue(IEnumerable<string> values, string key) {
        foreach (var token in string.Join(";", values).Split(';')) {
            var parts = token.Split(new[] { '=' }, 2);
            if (parts.Length != 2 || !string.Equals(parts[0].Trim(), key, StringComparison.OrdinalIgnoreCase)) continue;
            if (int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)) return number;
        }
        return null;
    }

}
