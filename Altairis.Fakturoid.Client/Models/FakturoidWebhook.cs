namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Webhook
/// </summary>
public class FakturoidWebhook {

    /// <summary>
    /// Unique identifier in Fakturoid
    /// </summary>
    [FakturoidReadOnly]
    public int Id { get; set; }

    /// <summary>
    /// URL of webhook endpoint
    /// </summary>
    public string WebhookUrl { get; set; }

    /// <summary>
    /// Value sent as the Authorization header of every delivery
    /// </summary>
    public string AuthHeader { get; set; }

    /// <summary>
    /// Send webhook?
    /// </summary>
    public bool? Active { get; set; }

    /// <summary>
    /// List of events when webhook is fired. Event names, see <see cref="FakturoidWebhookEvents"/>.
    /// </summary>
    public List<string> Events { get; set; }

    /// <summary>
    /// Webhook API address
    /// </summary>
    [FakturoidReadOnly]
    public string Url { get; set; }

    /// <summary>
    /// Identifier for the failed-deliveries endpoint
    /// </summary>
    [FakturoidReadOnly]
    public Guid? FailedDeliveriesUuid { get; set; }

    /// <summary>
    /// Date and time of webhook creation
    /// </summary>
    [FakturoidReadOnly]
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Date and time of last webhook update
    /// </summary>
    [FakturoidReadOnly]
    public DateTimeOffset UpdatedAt { get; set; }

}
