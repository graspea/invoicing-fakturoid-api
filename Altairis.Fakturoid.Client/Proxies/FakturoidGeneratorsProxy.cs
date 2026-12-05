namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with invoice generators (templates).
/// </summary>
public class FakturoidGeneratorsProxy : FakturoidEntityProxy {

    internal FakturoidGeneratorsProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all generator templates.
    /// </summary>
    /// <param name="since">List only records created since certain date.</param>
    /// <param name="updatedSince">List only records updated since certain date.</param>
    /// <param name="subjectId">List only records of the subject with this ID.</param>
    /// <returns>List of <see cref="FakturoidGenerator" /> instances.</returns>
    public Task<IEnumerable<FakturoidGenerator>> SelectAsync(DateTimeOffset? since = default, DateTimeOffset? updatedSince = default, int? subjectId = default) => this.GetAllPagedEntitiesAsync<FakturoidGenerator>("generators.json", new { since = since, updated_since = updatedSince, subject_id = subjectId });

    /// <summary>
    /// Gets asynchronously paged list of generator templates.
    /// </summary>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="since">List only records created since certain date.</param>
    /// <param name="updatedSince">List only records updated since certain date.</param>
    /// <param name="subjectId">List only records of the subject with this ID.</param>
    /// <returns>List of <see cref="FakturoidGenerator" /> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidGenerator>> SelectAsync(int page, DateTimeOffset? since = default, DateTimeOffset? updatedSince = default, int? subjectId = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidGenerator>("generators.json", page, new { since = since, updated_since = updatedSince, subject_id = subjectId });

    /// <summary>
    /// Creates asynchronously the specified new generator template.
    /// </summary>
    /// <param name="entity">The new generator template.</param>
    /// <returns>ID of newly created generator template.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    public async Task<int> CreateAsync(FakturoidGenerator entity) => entity == null ? throw new ArgumentNullException(nameof(entity)) : await this.CreateEntityAsync("generators.json", entity);

    /// <summary>
    /// Selects asynchronously single generator template with specified ID.
    /// </summary>
    /// <param name="id">The generator template id.</param>
    /// <returns>Instance of <see cref="FakturoidGenerator"/> class.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidGenerator> SelectSingleAsync(int id) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.GetSingleEntityAsync<FakturoidGenerator>($"generators/{id}.json");

    /// <summary>
    /// Updates asynchronously the specified generator template. Only the members that are not null are sent.
    /// </summary>
    /// <param name="entity">The generator template to update; its <c>Id</c> selects the record.</param>
    /// <returns>Instance of <see cref="FakturoidGenerator"/> class with modified entity.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    public async Task<FakturoidGenerator> UpdateAsync(FakturoidGenerator entity) => entity == null ? throw new ArgumentNullException(nameof(entity)) : await this.UpdateSingleEntityAsync($"generators/{entity.Id}.json", entity);

    /// <summary>
    /// Deletes asynchronously the generator template with specified id.
    /// </summary>
    /// <param name="id">The generator template id.</param>
    /// <returns>A task that completes when the deletion is done.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task DeleteAsync(int id) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.DeleteSingleEntityAsync($"generators/{id}.json");

}
