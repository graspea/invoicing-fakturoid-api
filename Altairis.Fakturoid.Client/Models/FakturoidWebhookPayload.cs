using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Body of a webhook delivery.
/// </summary>
/// <remarks>Deliveries carry an Idempotency-Key header; deduplicate by it. Verify the Authorization header against the webhook's <see cref="FakturoidWebhook.AuthHeader"/> with <see cref="VerifyAuthorizationHeader"/>.</remarks>
public class FakturoidWebhookPayload {

    /// <summary>
    /// Identifier of the webhook that was fired.
    /// </summary>
    public int WebhookId { get; set; }

    /// <summary>
    /// Name of the event, see <see cref="FakturoidWebhookEvents"/>.
    /// </summary>
    public string EventName { get; set; }

    /// <summary>
    /// Date and time of the event.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Event payload: resource objects keyed by name (invoice, expense, subject, payment, inbox_files {count}, ...).
    /// </summary>
    public JsonElement Body { get; set; }

    /// <summary>
    /// Parses the JSON body of a webhook delivery.
    /// </summary>
    /// <param name="json">The JSON text received.</param>
    /// <returns>The parsed <see cref="FakturoidWebhookPayload"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="json"/> is null.</exception>
    public static FakturoidWebhookPayload Parse(string json) => json == null
        ? throw new ArgumentNullException(nameof(json))
        : FakturoidJson.Deserialize<FakturoidWebhookPayload>(json);

    /// <summary>
    /// Checks the Authorization header of a webhook delivery against the webhook's <see cref="FakturoidWebhook.AuthHeader"/> in constant time.
    /// </summary>
    /// <param name="authorizationHeader">The value of the Authorization header received; null or empty gives false.</param>
    /// <param name="expectedAuthHeader">The <see cref="FakturoidWebhook.AuthHeader"/> the webhook was registered with, the whole value including any scheme such as <c>Bearer</c>.</param>
    /// <returns>True when both values are equal, character for character.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expectedAuthHeader"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="expectedAuthHeader"/> is empty or whitespace only; a webhook without the header cannot be verified.</exception>
    public static bool VerifyAuthorizationHeader(string authorizationHeader, string expectedAuthHeader) {
        if (expectedAuthHeader == null) throw new ArgumentNullException(nameof(expectedAuthHeader));
        if (string.IsNullOrWhiteSpace(expectedAuthHeader)) throw new ArgumentException("Value cannot be empty or whitespace only string.", nameof(expectedAuthHeader));
        if (string.IsNullOrEmpty(authorizationHeader)) return false;

        // Digests of equal length, so the comparison takes the same time whatever the length or the first difference of the values
        using var sha = SHA256.Create();
        return FixedTimeEquals(sha.ComputeHash(Encoding.UTF8.GetBytes(authorizationHeader)), sha.ComputeHash(Encoding.UTF8.GetBytes(expectedAuthHeader)));
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    private static bool FixedTimeEquals(byte[] left, byte[] right) {
        var difference = left.Length ^ right.Length;
        for (var i = 0; i < left.Length && i < right.Length; i++) difference |= left[i] ^ right[i];
        return difference == 0;
    }

    /// <summary>
    /// Deserializes one resource object from <see cref="Body"/>, e.g. <c>GetBodyObject&lt;FakturoidInvoice&gt;("invoice")</c>.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="key">The name of the member of <see cref="Body"/>.</param>
    /// <returns>The deserialized object, or the default value when the member is missing or null.</returns>
    public T GetBodyObject<T>(string key) => this.Body.ValueKind == JsonValueKind.Object && this.Body.TryGetProperty(key, out var e) && e.ValueKind != JsonValueKind.Null
        ? e.Deserialize<T>(FakturoidJson.Options)
        : default;

}
