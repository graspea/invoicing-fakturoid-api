using System.Text.Json;

namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Body of a webhook delivery.
/// </summary>
/// <remarks>Deliveries carry an Idempotency-Key header; deduplicate by it. Verify the Authorization header equals the webhook's <see cref="FakturoidWebhook.AuthHeader"/>.</remarks>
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
    /// Deserializes one resource object from <see cref="Body"/>, e.g. <c>GetBodyObject&lt;FakturoidInvoice&gt;("invoice")</c>.
    /// </summary>
    /// <typeparam name="T">The type to deserialize to.</typeparam>
    /// <param name="key">The name of the member of <see cref="Body"/>.</param>
    /// <returns>The deserialized object, or the default value when the member is missing or null.</returns>
    public T GetBodyObject<T>(string key) => this.Body.ValueKind == JsonValueKind.Object && this.Body.TryGetProperty(key, out var e) && e.ValueKind != JsonValueKind.Null
        ? e.Deserialize<T>(FakturoidJson.Options)
        : default;

}
