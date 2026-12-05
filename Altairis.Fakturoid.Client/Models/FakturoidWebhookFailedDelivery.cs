namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Webhook delivery that failed.
/// </summary>
public class FakturoidWebhookFailedDelivery {

    /// <summary>
    /// Unique identifier in Fakturoid.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Name of the event, see <see cref="FakturoidWebhookEvents"/>.
    /// </summary>
    public string EventName { get; set; }

    /// <summary>
    /// Idempotency key of the delivery.
    /// </summary>
    public string IdempotencyKey { get; set; }

    /// <summary>
    /// URL the delivery was sent to.
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// Payload of the delivery.
    /// </summary>
    public FakturoidWebhookPayload Body { get; set; }

    /// <summary>
    /// Date and time of creation.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Date and time of last update.
    /// </summary>
    public DateTimeOffset UpdatedAt { get; set; }

    /// <summary>
    /// Delivery attempts.
    /// </summary>
    public List<FakturoidWebhookDeliveryAttempt> Deliveries { get; set; }

}

/// <summary>
/// One attempt to deliver a webhook.
/// </summary>
public class FakturoidWebhookDeliveryAttempt {

    /// <summary>
    /// Unique identifier in Fakturoid.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identifier of the request.
    /// </summary>
    public string RequestId { get; set; }

    /// <summary>
    /// Response status, e.g. "ssl_error" or an HTTP status.
    /// </summary>
    public string ResponseStatus { get; set; }

    /// <summary>
    /// Content type of the response.
    /// </summary>
    public string ResponseContentType { get; set; }

    /// <summary>
    /// Body of the response.
    /// </summary>
    public string ResponseBody { get; set; }

    /// <summary>
    /// Date and time the attempt started.
    /// </summary>
    public DateTimeOffset? StartedAt { get; set; }

    /// <summary>
    /// Date and time the attempt finished.
    /// </summary>
    public DateTimeOffset? FinishedAt { get; set; }

    /// <summary>
    /// Date and time of creation.
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }

}
