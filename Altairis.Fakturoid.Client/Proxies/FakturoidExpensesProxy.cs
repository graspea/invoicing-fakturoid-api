namespace Altairis.Fakturoid.Client.Proxies;

#region Enums

/// <summary>
/// Query status condition for listing expenses
/// </summary>
public enum ExpenseStatusCondition {
    /// <summary>
    /// Any status of expense
    /// </summary>
    Any,
    /// <summary>
    /// Expense is open
    /// </summary>
    Open,
    /// <summary>
    /// Expense is overdue
    /// </summary>
    Overdue,
    /// <summary>
    /// Expense is paid
    /// </summary>
    Paid
}

/// <summary>
/// Query document type condition for listing expenses
/// </summary>
public enum ExpenseTypeCondition {
    /// <summary>
    /// Any type of expense document
    /// </summary>
    Any,
    /// <summary>
    /// Invoice
    /// </summary>
    Invoice,
    /// <summary>
    /// Bill (receipt)
    /// </summary>
    Bill,
    /// <summary>
    /// Other document
    /// </summary>
    Other
}

#endregion

/// <summary>
/// Proxy class for working with expenses.
/// </summary>
public class FakturoidExpensesProxy : FakturoidEntityProxy {

    internal FakturoidExpensesProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all expenses.
    /// </summary>
    /// <param name="since">List only expenses created since certain date.</param>
    /// <param name="until">List only expenses created until certain date.</param>
    /// <param name="updatedSince">List only expenses updated since certain date.</param>
    /// <param name="updatedUntil">List only expenses updated until certain date.</param>
    /// <param name="subjectId">List only expenses of the subject with this ID.</param>
    /// <param name="customId">The custom identifier used for filtering.</param>
    /// <param name="number">The expense number used for filtering.</param>
    /// <param name="variableSymbol">The variable symbol used for filtering.</param>
    /// <param name="status">List only expenses with this status.</param>
    /// <param name="documentType">List only expenses of this document type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidExpense"/> instances.</returns>
    public Task<IEnumerable<FakturoidExpense>> SelectAsync(DateTimeOffset? since = null, DateTimeOffset? until = null, DateTimeOffset? updatedSince = null, DateTimeOffset? updatedUntil = null, int? subjectId = null, string customId = null, string number = null, string variableSymbol = null, ExpenseStatusCondition status = ExpenseStatusCondition.Any, ExpenseTypeCondition documentType = ExpenseTypeCondition.Any, CancellationToken cancellationToken = default) => this.GetAllPagedEntitiesAsync<FakturoidExpense>("expenses.json", new {
        since,
        until,
        updated_since = updatedSince,
        updated_until = updatedUntil,
        subject_id = subjectId,
        custom_id = customId,
        number,
        variable_symbol = variableSymbol,
        status = status == ExpenseStatusCondition.Any ? null : status.ToString().ToLowerInvariant(),
        document_type = documentType == ExpenseTypeCondition.Any ? null : documentType.ToString().ToLowerInvariant()
    }, cancellationToken);

    /// <summary>
    /// Gets asynchronously paged list of expenses.
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <param name="since">List only expenses created since certain date.</param>
    /// <param name="until">List only expenses created until certain date.</param>
    /// <param name="updatedSince">List only expenses updated since certain date.</param>
    /// <param name="updatedUntil">List only expenses updated until certain date.</param>
    /// <param name="subjectId">List only expenses of the subject with this ID.</param>
    /// <param name="customId">The custom identifier used for filtering.</param>
    /// <param name="number">The expense number used for filtering.</param>
    /// <param name="variableSymbol">The variable symbol used for filtering.</param>
    /// <param name="status">List only expenses with this status.</param>
    /// <param name="documentType">List only expenses of this document type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidExpense"/> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    public Task<IEnumerable<FakturoidExpense>> SelectAsync(int page, DateTimeOffset? since = null, DateTimeOffset? until = null, DateTimeOffset? updatedSince = null, DateTimeOffset? updatedUntil = null, int? subjectId = null, string customId = null, string number = null, string variableSymbol = null, ExpenseStatusCondition status = ExpenseStatusCondition.Any, ExpenseTypeCondition documentType = ExpenseTypeCondition.Any, CancellationToken cancellationToken = default) {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.");

        return this.GetPagedEntitiesAsync<FakturoidExpense>("expenses.json", page, new {
            since,
            until,
            updated_since = updatedSince,
            updated_until = updatedUntil,
            subject_id = subjectId,
            custom_id = customId,
            number,
            variable_symbol = variableSymbol,
            status = status == ExpenseStatusCondition.Any ? null : status.ToString().ToLowerInvariant(),
            document_type = documentType == ExpenseTypeCondition.Any ? null : documentType.ToString().ToLowerInvariant()
        }, cancellationToken);
    }

    /// <summary>
    /// Searches asynchronously all expenses by query and/or tags.
    /// </summary>
    /// <param name="query">Search string.</param>
    /// <param name="tags">List only expenses having these tags.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Collection of search results.</returns>
    /// <exception cref="ArgumentException">Specify query or tags.</exception>
    public Task<IEnumerable<FakturoidExpense>> SearchAsync(string query = null, IEnumerable<string> tags = null, CancellationToken cancellationToken = default) {
        if (string.IsNullOrWhiteSpace(query) && (tags == null || !tags.Any())) throw new ArgumentException("Specify query or tags.");
        if (string.IsNullOrWhiteSpace(query)) query = null;

        return this.GetAllPagedEntitiesAsync<FakturoidExpense>("expenses/search.json", new { query, tags }, cancellationToken);
    }

    /// <summary>
    /// Searches asynchronously expenses by query and/or tags with pagination.
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <param name="query">Search string.</param>
    /// <param name="tags">List only expenses having these tags.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Collection of search results.</returns>
    /// <exception cref="ArgumentOutOfRangeException">page;Value must be greater than zero.</exception>
    /// <exception cref="ArgumentException">Specify query or tags.</exception>
    public Task<IEnumerable<FakturoidExpense>> SearchAsync(int page, string query = null, IEnumerable<string> tags = null, CancellationToken cancellationToken = default) {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.");
        if (string.IsNullOrWhiteSpace(query) && (tags == null || !tags.Any())) throw new ArgumentException("Specify query or tags.");
        if (string.IsNullOrWhiteSpace(query)) query = null;

        return this.GetPagedEntitiesAsync<FakturoidExpense>("expenses/search.json", page, new { query, tags }, cancellationToken);
    }

    /// <summary>
    /// Selects asynchronously single expense with specified ID.
    /// </summary>
    /// <param name="id">The expense id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidExpense"/> class.</returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidExpense> SelectSingleAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.GetSingleEntityAsync<FakturoidExpense>($"expenses/{id}.json", cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Downloads asynchronously an attachment of the expense.
    /// </summary>
    /// <param name="expenseId">The expense id.</param>
    /// <param name="attachmentId">The attachment id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file as a byte array, or <c>null</c> if the API answers with no content.</returns>
    /// <exception cref="ArgumentOutOfRangeException">expenseId or attachmentId;Value must be greater than zero.</exception>
    public async Task<byte[]> DownloadAttachmentAsync(int expenseId, int attachmentId, CancellationToken cancellationToken = default) {
        if (expenseId < 1) throw new ArgumentOutOfRangeException(nameof(expenseId), "Value must be greater than zero.");
        if (attachmentId < 1) throw new ArgumentOutOfRangeException(nameof(attachmentId), "Value must be greater than zero.");

        return await this.DownloadBytesAsync($"expenses/{expenseId}/attachments/{attachmentId}/download", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Downloads asynchronously an attachment of the expense into the destination stream, without holding it in memory.
    /// </summary>
    /// <param name="expenseId">The expense id.</param>
    /// <param name="attachmentId">The attachment id.</param>
    /// <param name="destination">The stream that receives the file; it is written to, never disposed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the file was written; false, with nothing written, when the API answers with no content.</returns>
    /// <exception cref="ArgumentOutOfRangeException">expenseId or attachmentId;Value must be greater than zero.</exception>
    /// <exception cref="ArgumentNullException">destination</exception>
    public async Task<bool> DownloadAttachmentAsync(int expenseId, int attachmentId, Stream destination, CancellationToken cancellationToken = default) {
        if (expenseId < 1) throw new ArgumentOutOfRangeException(nameof(expenseId), "Value must be greater than zero.");
        if (attachmentId < 1) throw new ArgumentOutOfRangeException(nameof(attachmentId), "Value must be greater than zero.");

        return await this.DownloadAsync($"expenses/{expenseId}/attachments/{attachmentId}/download", destination, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Locks asynchronously the expense.
    /// </summary>
    /// <param name="id">The expense id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task LockAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.PostAsync($"expenses/{id}/fire.json?event=lock", cancellationToken: cancellationToken);

    /// <summary>
    /// Unlocks asynchronously the expense.
    /// </summary>
    /// <param name="id">The expense id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task UnlockAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.PostAsync($"expenses/{id}/fire.json?event=unlock", cancellationToken: cancellationToken);

    /// <summary>
    /// Creates asynchronously the specified new expense.
    /// </summary>
    /// <param name="entity">The new expense.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created expense.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    public async Task<int> CreateAsync(FakturoidExpense entity, CancellationToken cancellationToken = default) => entity == null ? throw new ArgumentNullException(nameof(entity)) : await this.CreateEntityAsync("expenses.json", entity, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Updates asynchronously the specified expense.
    /// </summary>
    /// <param name="entity">The expense to update.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidExpense"/> class with modified entity.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    /// <exception cref="ArgumentOutOfRangeException">entity.Id;Value must be greater than zero.</exception>
    public async Task<FakturoidExpense> UpdateAsync(FakturoidExpense entity, CancellationToken cancellationToken = default) {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (entity.Id < 1) throw new ArgumentOutOfRangeException(nameof(entity), "Value must be greater than zero.");
        return await this.UpdateSingleEntityAsync($"expenses/{entity.Id}.json", entity, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes asynchronously the expense with specified id.
    /// </summary>
    /// <param name="id">The expense id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : this.DeleteSingleEntityAsync($"expenses/{id}.json", cancellationToken);

}
