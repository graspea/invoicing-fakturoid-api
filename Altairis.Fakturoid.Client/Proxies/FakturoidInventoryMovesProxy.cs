namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with inventory moves.
/// </summary>
public class FakturoidInventoryMovesProxy : FakturoidEntityProxy {

    internal FakturoidInventoryMovesProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all inventory moves.
    /// </summary>
    /// <param name="since">List only moves created since certain date.</param>
    /// <param name="until">List only moves created until certain date.</param>
    /// <param name="updatedSince">List only moves updated since certain date.</param>
    /// <param name="updatedUntil">List only moves updated until certain date.</param>
    /// <param name="inventoryItemId">List only moves of the inventory item with this ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInventoryMove" /> instances.</returns>
    public Task<IEnumerable<FakturoidInventoryMove>> SelectAsync(DateTimeOffset? since = default, DateTimeOffset? until = default, DateTimeOffset? updatedSince = default, DateTimeOffset? updatedUntil = default, int? inventoryItemId = default, CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidInventoryMove>("inventory_moves.json", new { since = since, until = until, updated_since = updatedSince, updated_until = updatedUntil, inventory_item_id = inventoryItemId }, cancellationToken);

    /// <summary>
    /// Gets asynchronously paged list of inventory moves.
    /// </summary>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="since">List only moves created since certain date.</param>
    /// <param name="until">List only moves created until certain date.</param>
    /// <param name="updatedSince">List only moves updated since certain date.</param>
    /// <param name="updatedUntil">List only moves updated until certain date.</param>
    /// <param name="inventoryItemId">List only moves of the inventory item with this ID.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidInventoryMove" /> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public async Task<IEnumerable<FakturoidInventoryMove>> SelectAsync(int page, DateTimeOffset? since = default, DateTimeOffset? until = default, DateTimeOffset? updatedSince = default, DateTimeOffset? updatedUntil = default, int? inventoryItemId = default, CancellationToken cancellationToken = default) => page < 1 ? throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.") : await this.GetPagedEntitiesAsync<FakturoidInventoryMove>("inventory_moves.json", page, new { since = since, until = until, updated_since = updatedSince, updated_until = updatedUntil, inventory_item_id = inventoryItemId }, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Selects asynchronously single inventory move.
    /// </summary>
    /// <param name="inventoryItemId">The inventory item id.</param>
    /// <param name="id">The inventory move id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidInventoryMove"/> class.</returns>
    /// <exception cref="ArgumentOutOfRangeException">inventoryItemId;Value must be greater than zero.</exception>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task<FakturoidInventoryMove> SelectSingleAsync(int inventoryItemId, int id, CancellationToken cancellationToken = default) {
        if (inventoryItemId < 1) throw new ArgumentOutOfRangeException(nameof(inventoryItemId), "Value must be greater than zero.");
        if (id < 1) throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.");
        return this.GetSingleEntityAsync<FakturoidInventoryMove>($"inventory_items/{inventoryItemId}/inventory_moves/{id}.json", cancellationToken);
    }

    /// <summary>
    /// Creates asynchronously the specified new inventory move.
    /// </summary>
    /// <param name="inventoryItemId">The inventory item id.</param>
    /// <param name="move">The new inventory move.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created inventory move.</returns>
    /// <exception cref="ArgumentOutOfRangeException">inventoryItemId;Value must be greater than zero.</exception>
    /// <exception cref="ArgumentNullException">move</exception>
    public Task<int> CreateAsync(int inventoryItemId, FakturoidInventoryMove move, CancellationToken cancellationToken = default) {
        if (inventoryItemId < 1) throw new ArgumentOutOfRangeException(nameof(inventoryItemId), "Value must be greater than zero.");
        if (move == null) throw new ArgumentNullException(nameof(move));
        return this.CreateEntityAsync($"inventory_items/{inventoryItemId}/inventory_moves.json", move, cancellationToken);
    }

    /// <summary>
    /// Updates asynchronously the specified inventory move. The direction of an existing move cannot be changed.
    /// </summary>
    /// <param name="inventoryItemId">The inventory item id.</param>
    /// <param name="move">The inventory move to update; its <c>Id</c> selects the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidInventoryMove"/> class with modified entity.</returns>
    /// <exception cref="ArgumentOutOfRangeException">inventoryItemId or move.Id;Value must be greater than zero.</exception>
    /// <exception cref="ArgumentNullException">move</exception>
    public Task<FakturoidInventoryMove> UpdateAsync(int inventoryItemId, FakturoidInventoryMove move, CancellationToken cancellationToken = default) {
        if (inventoryItemId < 1) throw new ArgumentOutOfRangeException(nameof(inventoryItemId), "Value must be greater than zero.");
        if (move == null) throw new ArgumentNullException(nameof(move));
        if (move.Id < 1) throw new ArgumentOutOfRangeException(nameof(move), "Value must be greater than zero.");
        return this.UpdateSingleEntityAsync($"inventory_items/{inventoryItemId}/inventory_moves/{move.Id}.json", move, cancellationToken);
    }

    /// <summary>
    /// Deletes asynchronously the inventory move.
    /// </summary>
    /// <param name="inventoryItemId">The inventory item id.</param>
    /// <param name="id">The inventory move id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the deletion is done.</returns>
    /// <exception cref="ArgumentOutOfRangeException">inventoryItemId;Value must be greater than zero.</exception>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task DeleteAsync(int inventoryItemId, int id, CancellationToken cancellationToken = default) {
        if (inventoryItemId < 1) throw new ArgumentOutOfRangeException(nameof(inventoryItemId), "Value must be greater than zero.");
        if (id < 1) throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.");
        return this.DeleteSingleEntityAsync($"inventory_items/{inventoryItemId}/inventory_moves/{id}.json", cancellationToken);
    }

}
