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
        return FromValues(headers.TryGetValues("X-RateLimit-Policy", out var policy) ? policy : null, headers.TryGetValues("X-RateLimit", out var remaining) ? remaining : null);
    }

    /// <summary>
    /// Reads the rate-limit headers from a copy of the response headers.
    /// </summary>
    /// <param name="headers">The headers, keyed case-insensitively.</param>
    /// <returns>The rate-limit state, or null when neither header is present.</returns>
    internal static FakturoidRateLimit FromHeaders(IReadOnlyDictionary<string, IReadOnlyList<string>> headers) {
        if (headers == null) return null;
        return FromValues(headers.TryGetValue("X-RateLimit-Policy", out var policy) ? policy : null, headers.TryGetValue("X-RateLimit", out var remaining) ? remaining : null);
    }

    private static FakturoidRateLimit FromValues(IEnumerable<string> policy, IEnumerable<string> remaining) {
        if (policy == null && remaining == null) return null;

        var result = new FakturoidRateLimit();
        if (policy != null) {
            result.PolicyQuantity = ReadValue(policy, "q");
            result.PolicyInterval = ReadValue(policy, "w");
        }
        if (remaining != null) {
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
