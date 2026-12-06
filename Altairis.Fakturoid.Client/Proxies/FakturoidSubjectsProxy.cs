namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with subjects/contacts.
/// </summary>
public class FakturoidSubjectsProxy : FakturoidEntityProxy {

    internal FakturoidSubjectsProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all subjects.
    /// </summary>
    /// <param name="customId">The custom identifier used for filtering.</param>
    /// <param name="createdSince">List only subjects created since certain date.</param>
    /// <param name="updatedSince">List only subjects updated since certain date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// List of <see cref="FakturoidSubject" /> instances.
    /// </returns>
    public Task<IEnumerable<FakturoidSubject>> SelectAsync(DateTime? createdSince = default, DateTimeOffset? updatedSince = default, string customId = null, CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidSubject>("subjects.json", new { since = createdSince, updated_since = updatedSince, custom_id = customId }, cancellationToken);

    /// <summary>
    /// Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note.
    /// </summary>
    /// <param name="query">Search string.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Collection of search results.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public Task<IEnumerable<FakturoidSubject>> SearchAsync(string query, CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidSubject>("subjects/search.json", new { query }, cancellationToken);

    /// <summary>
    /// Searches asynchronously all Subjects in Name, Full name, Email, Email copy, Registration number, VAT number and Private note with pagination.
    /// </summary>
    /// <param name="query">Search string.</param>
    /// <param name="page">The page number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Collection of search results.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidSubject>> SearchAsync(int page, string query, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidSubject>("subjects/search.json", page, new { query }, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Gets asynchronously paged list of subjects
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <param name="createdSince">List only subjects created since certain date.</param>
    /// <param name="updatedSince">List only subjects updated since certain date.</param>
    /// <param name="customId">The custom identifier used for filtering.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidSubject"/> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidSubject>> SelectAsync(int page, DateTime? createdSince = default, DateTimeOffset? updatedSince = default, string customId = null, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidSubject>("subjects.json", page, new { since = createdSince, updated_since = updatedSince, custom_id = customId }, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Selects asynchronously single subject with specified ID.
    /// </summary>
    /// <param name="id">The subject id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidSubject"/> class.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidSubject> SelectSingleAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.GetSingleEntityAsync<FakturoidSubject>(string.Format("subjects/{0}.json", id), cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Creates asynchronously the specified new subject.
    /// </summary>
    /// <param name="entity">The new subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created subject.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    public async Task<int> CreateAsync(FakturoidSubject entity, CancellationToken cancellationToken = default) => entity == null ? throw new ArgumentNullException(nameof(entity)) : await this.CreateEntityAsync("subjects.json", entity, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Updates asynchronously the specified subject.
    /// </summary>
    /// <param name="entity">The subject to update.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidSubject"/> class with modified entity.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    /// <exception cref="ArgumentOutOfRangeException">entity.Id;Value must be greater than zero.</exception>
    public async Task<FakturoidSubject> UpdateAsync(FakturoidSubject entity, CancellationToken cancellationToken = default) {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (entity.Id < 1) throw new ArgumentOutOfRangeException(nameof(entity), "Value must be greater than zero.");
        return await this.UpdateSingleEntityAsync(string.Format("subjects/{0}.json", entity.Id), entity, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes asynchronously with specified id.
    /// </summary>
    /// <param name="id">The contact id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.DeleteSingleEntityAsync(string.Format("subjects/{0}.json", id), cancellationToken);

}
