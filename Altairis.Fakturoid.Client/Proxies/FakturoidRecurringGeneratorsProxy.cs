using System.Globalization;

namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with recurring invoice generators.
/// </summary>
public class FakturoidRecurringGeneratorsProxy : FakturoidEntityProxy {

    internal FakturoidRecurringGeneratorsProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all recurring generators.
    /// </summary>
    /// <param name="since">List only records created since certain date.</param>
    /// <param name="updatedSince">List only records updated since certain date.</param>
    /// <param name="subjectId">List only records of the subject with this ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidRecurringGenerator" /> instances.</returns>
    public Task<IEnumerable<FakturoidRecurringGenerator>> SelectAsync(DateTimeOffset? since = default, DateTimeOffset? updatedSince = default, int? subjectId = default, CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidRecurringGenerator>("recurring_generators.json", new { since = since, updated_since = updatedSince, subject_id = subjectId }, cancellationToken);

    /// <summary>
    /// Gets asynchronously paged list of recurring generators.
    /// </summary>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="since">List only records created since certain date.</param>
    /// <param name="updatedSince">List only records updated since certain date.</param>
    /// <param name="subjectId">List only records of the subject with this ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidRecurringGenerator" /> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidRecurringGenerator>> SelectAsync(int page, DateTimeOffset? since = default, DateTimeOffset? updatedSince = default, int? subjectId = default, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidRecurringGenerator>("recurring_generators.json", page, new { since = since, updated_since = updatedSince, subject_id = subjectId }, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Creates asynchronously the specified new recurring generator.
    /// </summary>
    /// <param name="entity">The new recurring generator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created recurring generator.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    public async Task<int> CreateAsync(FakturoidRecurringGenerator entity, CancellationToken cancellationToken = default) => entity == null ? throw new ArgumentNullException(nameof(entity)) : await this.CreateEntityAsync("recurring_generators.json", entity, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Selects asynchronously single recurring generator with specified ID.
    /// </summary>
    /// <param name="id">The recurring generator id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidRecurringGenerator"/> class.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidRecurringGenerator> SelectSingleAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.GetSingleEntityAsync<FakturoidRecurringGenerator>($"recurring_generators/{id}.json", cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Updates asynchronously the specified recurring generator. Only the members that are not null are sent.
    /// </summary>
    /// <param name="entity">The recurring generator to update; its <c>Id</c> selects the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidRecurringGenerator"/> class with modified entity.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    /// <exception cref="ArgumentOutOfRangeException">entity.Id;Value must be greater than zero.</exception>
    public async Task<FakturoidRecurringGenerator> UpdateAsync(FakturoidRecurringGenerator entity, CancellationToken cancellationToken = default) {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (entity.Id < 1) throw new ArgumentOutOfRangeException(nameof(entity), "Value must be greater than zero.");
        return await this.UpdateSingleEntityAsync($"recurring_generators/{entity.Id}.json", entity, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes asynchronously the recurring generator with specified id.
    /// </summary>
    /// <param name="id">The recurring generator id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the deletion is done.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.DeleteSingleEntityAsync($"recurring_generators/{id}.json", cancellationToken);

    /// <summary>
    /// Pauses asynchronously the recurring generator. Pausing an already paused or finished generator results in HTTP 422.
    /// </summary>
    /// <param name="id">The recurring generator id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidRecurringGenerator"/> class with modified entity.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidRecurringGenerator> PauseAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.PatchAsync<FakturoidRecurringGenerator>($"recurring_generators/{id}/pause.json", cancellationToken: cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Activates asynchronously the paused recurring generator.
    /// </summary>
    /// <param name="id">The recurring generator id.</param>
    /// <param name="nextOccurrenceOn">Date of the next invoice. When null, the generator chooses it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidRecurringGenerator"/> class with modified entity.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidRecurringGenerator> ActivateAsync(int id, DateTime? nextOccurrenceOn = null, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.PatchAsync<FakturoidRecurringGenerator>($"recurring_generators/{id}/activate.json", nextOccurrenceOn.HasValue ? new { next_occurrence_on = nextOccurrenceOn.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) } : null, cancellationToken).ConfigureAwait(false);

}
