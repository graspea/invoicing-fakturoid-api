namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with inventory items.
/// </summary>
public class FakturoidInventoryItemsProxy : FakturoidEntityProxy {

    internal FakturoidInventoryItemsProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all inventory items.
    /// </summary>
    /// <param name="since">List only items created since certain date.</param>
    /// <param name="until">List only items created until certain date.</param>
    /// <param name="updatedSince">List only items updated since certain date.</param>
    /// <param name="updatedUntil">List only items updated until certain date.</param>
    /// <param name="articleNumber">List only items with this article number.</param>
    /// <param name="sku">List only items with this SKU.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInventoryItem" /> instances.</returns>
    public Task<IEnumerable<FakturoidInventoryItem>> SelectAsync(DateTimeOffset? since = default, DateTimeOffset? until = default, DateTimeOffset? updatedSince = default, DateTimeOffset? updatedUntil = default, string articleNumber = null, string sku = null, CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidInventoryItem>("inventory_items.json", new { since = since, until = until, updated_since = updatedSince, updated_until = updatedUntil, article_number = articleNumber, sku = sku }, cancellationToken);

    /// <summary>
    /// Gets asynchronously paged list of inventory items.
    /// </summary>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="since">List only items created since certain date.</param>
    /// <param name="until">List only items created until certain date.</param>
    /// <param name="updatedSince">List only items updated since certain date.</param>
    /// <param name="updatedUntil">List only items updated until certain date.</param>
    /// <param name="articleNumber">List only items with this article number.</param>
    /// <param name="sku">List only items with this SKU.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInventoryItem" /> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidInventoryItem>> SelectAsync(int page, DateTimeOffset? since = default, DateTimeOffset? until = default, DateTimeOffset? updatedSince = default, DateTimeOffset? updatedUntil = default, string articleNumber = null, string sku = null, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidInventoryItem>("inventory_items.json", page, new { since = since, until = until, updated_since = updatedSince, updated_until = updatedUntil, article_number = articleNumber, sku = sku }, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Gets asynchronously list of all archived inventory items.
    /// </summary>
    /// <param name="since">List only items created since certain date.</param>
    /// <param name="until">List only items created until certain date.</param>
    /// <param name="updatedSince">List only items updated since certain date.</param>
    /// <param name="updatedUntil">List only items updated until certain date.</param>
    /// <param name="articleNumber">List only items with this article number.</param>
    /// <param name="sku">List only items with this SKU.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInventoryItem" /> instances.</returns>
    public Task<IEnumerable<FakturoidInventoryItem>> SelectArchivedAsync(DateTimeOffset? since = default, DateTimeOffset? until = default, DateTimeOffset? updatedSince = default, DateTimeOffset? updatedUntil = default, string articleNumber = null, string sku = null, CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidInventoryItem>("inventory_items/archived.json", new { since = since, until = until, updated_since = updatedSince, updated_until = updatedUntil, article_number = articleNumber, sku = sku }, cancellationToken);

    /// <summary>
    /// Gets asynchronously paged list of archived inventory items.
    /// </summary>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="since">List only items created since certain date.</param>
    /// <param name="until">List only items created until certain date.</param>
    /// <param name="updatedSince">List only items updated since certain date.</param>
    /// <param name="updatedUntil">List only items updated until certain date.</param>
    /// <param name="articleNumber">List only items with this article number.</param>
    /// <param name="sku">List only items with this SKU.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInventoryItem" /> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidInventoryItem>> SelectArchivedAsync(int page, DateTimeOffset? since = default, DateTimeOffset? until = default, DateTimeOffset? updatedSince = default, DateTimeOffset? updatedUntil = default, string articleNumber = null, string sku = null, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidInventoryItem>("inventory_items/archived.json", page, new { since = since, until = until, updated_since = updatedSince, updated_until = updatedUntil, article_number = articleNumber, sku = sku }, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Gets asynchronously all inventory items whose quantity is below the minimum quantity.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInventoryItem" /> instances.</returns>
    public Task<IEnumerable<FakturoidInventoryItem>> SelectLowQuantityAsync(CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidInventoryItem>("inventory_items/low_quantity.json", cancellationToken: cancellationToken);

    /// <summary>
    /// Gets asynchronously one page of inventory items whose quantity is below the minimum quantity.
    /// </summary>
    /// <param name="page">Page number (1-based).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInventoryItem" /> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidInventoryItem>> SelectLowQuantityAsync(int page, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidInventoryItem>("inventory_items/low_quantity.json", page, cancellationToken: cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Searches asynchronously all inventory items.
    /// </summary>
    /// <param name="query">Search string.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Collection of search results.</returns>
    /// <exception cref="ArgumentNullException">query</exception>
    public Task<IEnumerable<FakturoidInventoryItem>> SearchAsync(string query, CancellationToken cancellationToken = default) => string.IsNullOrWhiteSpace(query) ? throw new ArgumentNullException(nameof(query)) : this.GetAllPagedEntitiesAsync<FakturoidInventoryItem>("inventory_items/search.json", new { query }, cancellationToken);

    /// <summary>
    /// Searches asynchronously all inventory items with pagination.
    /// </summary>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="query">Search string.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Collection of search results.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    /// <exception cref="ArgumentNullException">query</exception>
    public async Task<IEnumerable<FakturoidInventoryItem>> SearchAsync(int page, string query, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : string.IsNullOrWhiteSpace(query) ? throw new ArgumentNullException(nameof(query)) : await this.GetPagedEntitiesAsync<FakturoidInventoryItem>("inventory_items/search.json", page, new { query }, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Creates asynchronously the specified new inventory item.
    /// </summary>
    /// <param name="entity">The new inventory item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created inventory item.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    public async Task<int> CreateAsync(FakturoidInventoryItem entity, CancellationToken cancellationToken = default) => entity == null ? throw new ArgumentNullException(nameof(entity)) : await this.CreateEntityAsync("inventory_items.json", entity, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Selects asynchronously single inventory item with specified ID.
    /// </summary>
    /// <param name="id">The inventory item id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidInventoryItem"/> class.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidInventoryItem> SelectSingleAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.GetSingleEntityAsync<FakturoidInventoryItem>($"inventory_items/{id}.json", cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Updates asynchronously the specified inventory item. Only the members that are not null are sent.
    /// </summary>
    /// <param name="entity">The inventory item to update; its <c>Id</c> selects the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidInventoryItem"/> class with modified entity.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    /// <exception cref="ArgumentOutOfRangeException">entity.Id;Value must be greater than zero.</exception>
    public async Task<FakturoidInventoryItem> UpdateAsync(FakturoidInventoryItem entity, CancellationToken cancellationToken = default) {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (entity.Id < 1) throw new ArgumentOutOfRangeException(nameof(entity), "Value must be greater than zero.");
        return await this.UpdateSingleEntityAsync($"inventory_items/{entity.Id}.json", entity, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes asynchronously the inventory item with specified id.
    /// </summary>
    /// <param name="id">The inventory item id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the deletion is done.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.DeleteSingleEntityAsync($"inventory_items/{id}.json", cancellationToken);

    /// <summary>
    /// Archives asynchronously the inventory item.
    /// </summary>
    /// <param name="id">The inventory item id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidInventoryItem"/> class with modified entity.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidInventoryItem> ArchiveAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.PostAsync<FakturoidInventoryItem>($"inventory_items/{id}/archive.json", cancellationToken: cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Unarchives asynchronously the inventory item.
    /// </summary>
    /// <param name="id">The inventory item id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidInventoryItem"/> class with modified entity.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidInventoryItem> UnarchiveAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.PostAsync<FakturoidInventoryItem>($"inventory_items/{id}/unarchive.json", cancellationToken: cancellationToken).ConfigureAwait(false);

}
