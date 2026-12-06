namespace Altairis.Fakturoid.Client.Proxies;

#region Enums

/// <summary>
/// Query status condition for listing invoices
/// </summary>
public enum InvoiceStatusCondition {
    /// <summary>
    /// Any status of invoice
    /// </summary>
    Any,
    /// <summary>
    /// Invoice is issued without being paid, sent, overdue or in any other state
    /// </summary>
    Open,
    /// <summary>
    /// Invoice was sent and is not overdue
    /// </summary>
    Sent,
    /// <summary>
    /// Invoice is overdue
    /// </summary>
    Overdue,
    /// <summary>
    /// Invoice is paid
    /// </summary>
    Paid,
    /// <summary>
    /// Invoice is cancelled (only for VAT-payers)
    /// </summary>
    Cancelled,
    /// <summary>
    /// Invoice can no longer be paid and is thus uncollectible
    /// </summary>
    Uncollectible
}

/// <summary>
/// Query invoice type condition for listing invoices.
/// </summary>
public enum InvoiceTypeCondition {
    /// <summary>
    /// Any type of invoice.
    /// </summary>
    Any,
    /// <summary>
    /// Regular invoice.
    /// </summary>
    Regular,
    /// <summary>
    /// Proforma invoice.
    /// </summary>
    Proforma,
    /// <summary>
    /// Correction invoice.
    /// </summary>
    Correction,
    /// <summary>
    /// Tax document invoice.
    /// </summary>
    TaxDocument,
    /// <summary>
    /// Only invoices (document_type=invoice).
    /// </summary>
    Invoice
}

#endregion

/// <summary>
/// Proxy class for working with invoices.
/// </summary>
public class FakturoidInvoicesProxy : FakturoidEntityProxy {

    internal FakturoidInvoicesProxy(FakturoidContext context) : base(context) { }


    /// <summary>
    /// Selects asynchronously a list of invoices based on the specified conditions.
    /// </summary>
    /// <param name="since">The date from which to start listing invoices.</param>
    /// <param name="until">The date until which to list invoices.</param>
    /// <param name="updatedSince">The date from which to start listing updated invoices.</param>
    /// <param name="updatedUntil">The date until which to list updated invoices.</param>
    /// <param name="subjectId">The ID of the subject (customer) to filter invoices.</param>
    /// <param name="customId">The custom ID to filter invoices.</param>
    /// <param name="number">The invoice number to filter invoices.</param>
    /// <param name="status">The status condition to filter invoices.</param>
    /// <param name="documentType">The document type condition to filter invoices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="FakturoidInvoice"/> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="subjectId"/> is less than 1.</exception>
    public Task<IEnumerable<FakturoidInvoice>> SelectAsync(DateTimeOffset? since = null,
                                                           DateTimeOffset? until = null,
                                                           DateTimeOffset? updatedSince = null,
                                                           DateTimeOffset? updatedUntil = null,
                                                           int? subjectId = null,
                                                           string customId = null,
                                                           string number = null,
                                                           InvoiceStatusCondition status = InvoiceStatusCondition.Any,
                                                           InvoiceTypeCondition documentType = InvoiceTypeCondition.Any, CancellationToken cancellationToken = default) {

        if (subjectId.HasValue && subjectId.Value < 1) throw new ArgumentOutOfRangeException(nameof(subjectId), "Value must be greater than zero.");

        // Get status string
        string statusString = null;
        switch (status) {
            case InvoiceStatusCondition.Open:
                statusString = "open";
                break;
            case InvoiceStatusCondition.Sent:
                statusString = "sent";
                break;
            case InvoiceStatusCondition.Overdue:
                statusString = "overdue";
                break;
            case InvoiceStatusCondition.Paid:
                statusString = "paid";
                break;
            case InvoiceStatusCondition.Cancelled:
                statusString = "cancelled";
                break;
            case InvoiceStatusCondition.Uncollectible:
                statusString = "uncollectible";
                break;
            case InvoiceStatusCondition.Any:
                break;
        }

        // Get document type string
        string documentTypeString = null;
        switch (documentType) {
            case InvoiceTypeCondition.Regular:
                documentTypeString = "regular";
                break;
            case InvoiceTypeCondition.Proforma:
                documentTypeString = "proforma";
                break;
            case InvoiceTypeCondition.Correction:
                documentTypeString = "correction";
                break;
            case InvoiceTypeCondition.TaxDocument:
                documentTypeString = "tax_document";
                break;
            case InvoiceTypeCondition.Invoice:
                documentTypeString = "invoice";
                break;
            case InvoiceTypeCondition.Any:
                break;
        }

        // Prepare query parameters
        var queryParams = new {
            since,
            until,
            updated_since = updatedSince,
            updated_until = updatedUntil,
            subject_id = subjectId.HasValue ? subjectId.Value.ToString() : null,
            custom_id = customId,
            number,
            status = statusString,
            document_type = documentTypeString
        };

        // Get entities
        return this.GetAllPagedEntitiesAsync<FakturoidInvoice>("invoices.json", queryParams, cancellationToken);
    }

    /// <summary>
    /// Selects asynchronously a paged list of invoices based on the specified conditions.
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <param name="since">The date from which to start listing invoices.</param>
    /// <param name="until">The date until which to list invoices.</param>
    /// <param name="updatedSince">The date from which to start listing updated invoices.</param>
    /// <param name="updatedUntil">The date until which to list updated invoices.</param>
    /// <param name="subjectId">The ID of the subject (customer) to filter invoices.</param>
    /// <param name="customId">The custom ID to filter invoices.</param>
    /// <param name="number">The invoice number to filter invoices.</param>
    /// <param name="status">The status condition to filter invoices.</param>
    /// <param name="documentType">The document type condition to filter invoices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="FakturoidInvoice"/> instances.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="subjectId"/> or <paramref name="page"/> is less than 1.</exception>
    public Task<IEnumerable<FakturoidInvoice>> SelectAsync(int page,
                                                           DateTimeOffset? since = null,
                                                           DateTimeOffset? until = null,
                                                           DateTimeOffset? updatedSince = null,
                                                           DateTimeOffset? updatedUntil = null,
                                                           int? subjectId = null,
                                                           string customId = null,
                                                           string number = null,
                                                           InvoiceStatusCondition status = InvoiceStatusCondition.Any,
                                                           InvoiceTypeCondition documentType = InvoiceTypeCondition.Any, CancellationToken cancellationToken = default) {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.");
        if (subjectId.HasValue && subjectId.Value < 1) throw new ArgumentOutOfRangeException(nameof(subjectId), "Value must be greater than zero.");

        // Get status string
        string statusString = null;
        switch (status) {
            case InvoiceStatusCondition.Open:
                statusString = "open";
                break;
            case InvoiceStatusCondition.Sent:
                statusString = "sent";
                break;
            case InvoiceStatusCondition.Overdue:
                statusString = "overdue";
                break;
            case InvoiceStatusCondition.Paid:
                statusString = "paid";
                break;
            case InvoiceStatusCondition.Cancelled:
                statusString = "cancelled";
                break;
            case InvoiceStatusCondition.Uncollectible:
                statusString = "uncollectible";
                break;
            case InvoiceStatusCondition.Any:
                break;
        }

        // Get document type string
        string documentTypeString = null;
        switch (documentType) {
            case InvoiceTypeCondition.Regular:
                documentTypeString = "regular";
                break;
            case InvoiceTypeCondition.Proforma:
                documentTypeString = "proforma";
                break;
            case InvoiceTypeCondition.Correction:
                documentTypeString = "correction";
                break;
            case InvoiceTypeCondition.TaxDocument:
                documentTypeString = "tax_document";
                break;
            case InvoiceTypeCondition.Invoice:
                documentTypeString = "invoice";
                break;
            case InvoiceTypeCondition.Any:
                break;
        }

        // Prepare query parameters
        var queryParams = new {
            since,
            until,
            updated_since = updatedSince,
            updated_until = updatedUntil,
            subject_id = subjectId.HasValue ? subjectId.Value.ToString() : null,
            custom_id = customId,
            number,
            status = statusString,
            document_type = documentTypeString
        };

        // Get entities
        return this.GetPagedEntitiesAsync<FakturoidInvoice>("invoices.json", page, queryParams, cancellationToken);
    }

    /// <summary>
    /// Searches asynchronously for invoices based on the specified query and/or tags.
    /// </summary>
    /// <param name="query">The search query string.</param>
    /// <param name="tags">Tags the invoices must have.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="FakturoidInvoice"/> instances that match the search.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="query"/> is null or whitespace and <paramref name="tags"/> is null or empty.</exception>
    public Task<IEnumerable<FakturoidInvoice>> SearchAsync(string query = null, IEnumerable<string> tags = null, CancellationToken cancellationToken = default) {
        if (string.IsNullOrWhiteSpace(query) && (tags == null || !tags.Any())) throw new ArgumentException("Specify query or tags.");

        // Get entities
        return this.GetAllPagedEntitiesAsync<FakturoidInvoice>("invoices/search.json", new { query = string.IsNullOrWhiteSpace(query) ? null : query, tags }, cancellationToken);
    }

    /// <summary>
    /// Searches asynchronously for invoices based on the specified query and/or tags.
    /// </summary>
    /// <param name="page">The page number.</param>
    /// <param name="query">The search query string.</param>
    /// <param name="tags">Tags the invoices must have.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="FakturoidInvoice"/> instances that match the search.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> is less than 1.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="query"/> is null or whitespace and <paramref name="tags"/> is null or empty.</exception>
    public Task<IEnumerable<FakturoidInvoice>> SearchAsync(int page, string query = null, IEnumerable<string> tags = null, CancellationToken cancellationToken = default) {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page), "Value must be greater than zero.");
        if (string.IsNullOrWhiteSpace(query) && (tags == null || !tags.Any())) throw new ArgumentException("Specify query or tags.");

        // Get entities
        return this.GetPagedEntitiesAsync<FakturoidInvoice>("invoices/search.json", page, new { query = string.IsNullOrWhiteSpace(query) ? null : query, tags }, cancellationToken);
    }

    /// <summary>
    /// Selects asynchronously single invoice with specified ID.
    /// </summary>
    /// <param name="id">The invoice id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// Instance of <see cref="FakturoidInvoice" /> class.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public async Task<FakturoidInvoice> SelectSingleAsync(int id, CancellationToken cancellationToken = default) => id < 1 ? throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.") : await this.GetSingleEntityAsync<FakturoidInvoice>($"invoices/{id}.json", cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Downloads the PDF representation of the specified invoice asynchronously.
    /// </summary>
    /// <param name="id">The ID of the invoice to download.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the PDF file as a byte array or <c>null</c>, if file is not ready yet. If file is not ready, try again in a second or two.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is less than 1.</exception>
    public Task<byte[]> DownloadPdfAsync(int id, CancellationToken cancellationToken = default) {
        if (id < 1) throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.");

        return this.DownloadBytesAsync($"invoices/{id}/download.pdf", cancellationToken);
    }

    /// <summary>
    /// Downloads the PDF representation of the specified invoice asynchronously into the destination stream, without holding it in memory.
    /// </summary>
    /// <param name="id">The ID of the invoice to download.</param>
    /// <param name="destination">The stream that receives the PDF; it is written to, never disposed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the PDF was written; false, with nothing written, when it is not ready yet (204 No Content). If it is not ready, try again in a second or two.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is less than 1.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="destination"/> is null.</exception>
    public Task<bool> DownloadPdfAsync(int id, Stream destination, CancellationToken cancellationToken = default) {
        if (id < 1) throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.");

        return this.DownloadAsync($"invoices/{id}/download.pdf", destination, cancellationToken);
    }

    /// <summary>
    /// Downloads the attachment for the specified invoice asynchronously.
    /// </summary>
    /// <param name="invoiceId">The ID of the invoice.</param>
    /// <param name="attachmentId">The ID of the attachment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the file bytes, or null when the file cannot be downloaded (204 No Content).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="invoiceId"/> or <paramref name="attachmentId"/> is less than 1.
    /// </exception>
    public Task<byte[]> DownloadAttachment(int invoiceId, int attachmentId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");
        if (attachmentId < 1) throw new ArgumentOutOfRangeException(nameof(attachmentId), "Value must be greater than zero.");

        return this.DownloadBytesAsync($"invoices/{invoiceId}/attachments/{attachmentId}/download", cancellationToken);
    }

    /// <summary>
    /// Downloads the attachment for the specified invoice asynchronously into the destination stream, without holding it in memory.
    /// </summary>
    /// <param name="invoiceId">The ID of the invoice.</param>
    /// <param name="attachmentId">The ID of the attachment.</param>
    /// <param name="destination">The stream that receives the file; it is written to, never disposed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the file was written; false, with nothing written, when it cannot be downloaded (204 No Content).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="invoiceId"/> or <paramref name="attachmentId"/> is less than 1.
    /// </exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="destination"/> is null.</exception>
    public Task<bool> DownloadAttachment(int invoiceId, int attachmentId, Stream destination, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");
        if (attachmentId < 1) throw new ArgumentOutOfRangeException(nameof(attachmentId), "Value must be greater than zero.");

        return this.DownloadAsync($"invoices/{invoiceId}/attachments/{attachmentId}/download", destination, cancellationToken);
    }

    /// <summary>
    /// Marks the specified invoice as sent asynchronously.
    /// </summary>
    /// <param name="invoiceId">The ID of the invoice to mark as sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> is less than 1.</exception>
    public Task MarkAsSent(int invoiceId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");

        return this.PostAsync($"invoices/{invoiceId}/fire.json?event=mark_as_sent", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Cancels the specified invoice asynchronously.
    /// </summary>
    /// <param name="invoiceId">The ID of the invoice to cancel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> is less than 1.</exception>
    public Task Cancel(int invoiceId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");

        return this.PostAsync($"invoices/{invoiceId}/fire.json?event=cancel", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Reverts the cancellation of the specified invoice asynchronously.
    /// </summary>
    /// <param name="invoiceId">The ID of the invoice to undo cancellation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> is less than 1.</exception>
    public Task UndoCancelAsync(int invoiceId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");

        return this.PostAsync($"invoices/{invoiceId}/fire.json?event=undo_cancel", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Locks the specified invoice asynchronously.
    /// </summary>
    /// <param name="invoiceId">The ID of the invoice to lock.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> is less than 1.</exception>
    public Task LockAsync(int invoiceId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");

        return this.PostAsync($"invoices/{invoiceId}/fire.json?event=lock", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Unlocks the specified invoice asynchronously.
    /// </summary>
    /// <param name="invoiceId">The ID of the invoice to unlock.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> is less than 1.</exception>
    public Task UnlockAsync(int invoiceId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");

        return this.PostAsync($"invoices/{invoiceId}/fire.json?event=unlock", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Marks the specified invoice as uncollectible asynchronously.
    /// </summary>
    /// <param name="invoiceId">The ID of the invoice to mark as uncollectible.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> is less than 1.</exception>
    public Task MarkAsUncollectibleAsync(int invoiceId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");

        return this.PostAsync($"invoices/{invoiceId}/fire.json?event=mark_as_uncollectible", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Reverts the uncollectible status of the specified invoice asynchronously.
    /// </summary>
    /// <param name="invoiceId">The ID of the invoice to undo uncollectible status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> is less than 1.</exception>
    public Task UndoUncollectibleAsync(int invoiceId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");

        return this.PostAsync($"invoices/{invoiceId}/fire.json?event=undo_uncollectible", cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Deletes asynchronously invoice with specified id.
    /// </summary>
    /// <param name="id">The contact id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">id;Value must be greater than zero.</exception>
    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) {
        if (id < 1) throw new ArgumentOutOfRangeException(nameof(id), "Value must be greater than zero.");

        return this.DeleteSingleEntityAsync(string.Format("invoices/{0}.json", id), cancellationToken);
    }

    /// <summary>
    /// Creates asynchronously the specified new invoice.
    /// </summary>
    /// <param name="entity">The new invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created invoice.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    public async Task<int> CreateAsync(FakturoidInvoice entity, CancellationToken cancellationToken = default) => entity == null ? throw new ArgumentNullException(nameof(entity)) : await this.CreateEntityAsync("invoices.json", entity, cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Updates asynchronously the specified invoice.
    /// </summary>
    /// <param name="entity">The invoice to update.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Instance of <see cref="FakturoidInvoice"/> class with modified entity.</returns>
    /// <exception cref="ArgumentNullException">entity</exception>
    /// <exception cref="ArgumentOutOfRangeException">entity.Id;Value must be greater than zero.</exception>
    public async Task<FakturoidInvoice> UpdateAsync(FakturoidInvoice entity, CancellationToken cancellationToken = default) {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        if (entity.Id < 1) throw new ArgumentOutOfRangeException(nameof(entity), "Value must be greater than zero.");
        return await this.UpdateSingleEntityAsync(string.Format("invoices/{0}.json", entity.Id), entity, cancellationToken).ConfigureAwait(false);
    }

}
