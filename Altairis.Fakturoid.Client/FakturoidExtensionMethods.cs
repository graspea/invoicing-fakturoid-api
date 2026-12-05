using System.Text;
using System.Text.Json;

namespace Altairis.Fakturoid.Client;

internal static class FakturoidExtensionMethods {

    /// <summary>
    /// Creates JSON request content. A null value gives empty content.
    /// </summary>
    public static HttpContent FakturoidJsonContent(object value, JsonSerializerOptions options) {
        if (value == null) return new StringContent(string.Empty);
        var json = JsonSerializer.Serialize(value, value.GetType(), options);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    /// <summary>
    /// Reads and deserializes the response body using <see cref="FakturoidJson.Options"/>.
    /// </summary>
    public static async Task<T> FakturoidReadAsAsync<T>(this HttpContent content) {
        var json = await content.ReadAsStringAsync();
        return FakturoidJson.Deserialize<T>(json);
    }

    /// <summary>
    /// Throws <see cref="FakturoidException"/> (or <see cref="FakturoidRateLimitException"/>) when the response is not successful.
    /// </summary>
    public static async Task EnsureFakturoidSuccessAsync(this HttpResponseMessage r) {
        if (r == null) throw new ArgumentNullException(nameof(r));
        if (r.IsSuccessStatusCode) return;

        throw await FakturoidException.CreateAsync(r);
    }

}
