namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with webhooks.
/// </summary>
public class FakturoidWebhooksProxy : FakturoidEntityProxy {

    internal FakturoidWebhooksProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all webhooks.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidWebhook"/> instances.</returns>
    public Task<IEnumerable<FakturoidWebhook>> SelectAsync(CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidWebhook>("webhooks.json", cancellationToken: cancellationToken);

    /// <summary>
    /// Gets asynchronously paged list of webhooks, paged by 40.
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidWebhook"/> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidWebhook>> SelectAsync(int page, CancellationToken cancellationToken = default) => page < 1
        ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.")
        : await this.GetPagedEntitiesAsync<FakturoidWebhook>("webhooks.json", page, cancellationToken: cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Gets asynchronously single webhook.
    /// </summary>
    /// <param name="id">The webhook ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The <see cref="FakturoidWebhook"/> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidWebhook> SelectSingleAsync(int id, CancellationToken cancellationToken = default) => id < 1
        ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.")
        : await this.GetSingleEntityAsync<FakturoidWebhook>($"webhooks/{id}.json", cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Creates asynchronously new webhook.
    /// </summary>
    /// <param name="entity">The webhook to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ID of the new webhook.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    public async Task<int> CreateAsync(FakturoidWebhook entity, CancellationToken cancellationToken = default) => entity == null
        ? throw new ArgumentNullException(nameof(entity))
        : await this.CreateEntityAsync("webhooks.json", entity, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Updates asynchronously existing webhook.
    /// </summary>
    /// <param name="entity">The webhook to update. Its <see cref="FakturoidWebhook.Id"/> selects the webhook.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated <see cref="FakturoidWebhook"/> instance.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    /// <exception cref="ArgumentOutOfRangeException">entity.Id;Value must be greater than zero.</exception>
    public async Task<FakturoidWebhook> UpdateAsync(FakturoidWebhook entity, CancellationToken cancellationToken = default) {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (entity.Id < 1) throw new ArgumentOutOfRangeException(nameof(entity), "Value must be greater than zero.");
        return await this.UpdateSingleEntityAsync($"webhooks/{entity.Id}.json", entity, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes asynchronously webhook.
    /// </summary>
    /// <param name="id">The webhook ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default) {
        if (id < 1) throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.");
        await this.DeleteSingleEntityAsync($"webhooks/{id}.json", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets asynchronously list of failed deliveries of a webhook.
    /// </summary>
    /// <param name="failedDeliveriesUuid">The <see cref="FakturoidWebhook.FailedDeliveriesUuid"/> of the webhook.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidWebhookFailedDelivery"/> instances.</returns>
    public Task<IEnumerable<FakturoidWebhookFailedDelivery>> SelectFailedDeliveriesAsync(Guid failedDeliveriesUuid, CancellationToken cancellationToken = default) => this.GetUnpagedEntitiesAsync<FakturoidWebhookFailedDelivery>($"webhooks/{failedDeliveriesUuid:D}/failed_deliveries.json", cancellationToken: cancellationToken);

}
