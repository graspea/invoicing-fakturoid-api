namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for invoice payments
/// </summary>
public class FakturoidInvoicePaymentsProxy : FakturoidEntityProxy {

    internal FakturoidInvoicePaymentsProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Create payment for the invoice
    /// </summary>
    /// <param name="invoiceId">Identification of the invoice</param>
    /// <param name="payment"><see href="https://www.fakturoid.cz/api/v3/invoice-payments"/></param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created payment.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> is less than 1.</exception>
    public Task<int> CreateAsync(int invoiceId, FakturoidInvoicePayment payment = null, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");

        return this.CreateEntityAsync($"invoices/{invoiceId}/payments.json", payment ?? new FakturoidInvoicePayment(), cancellationToken);
    }

    /// <summary>
    /// Delete payment for the invoice
    /// </summary>
    /// <param name="invoiceId">Identification of the invoice</param>
    /// <param name="paymentId">Identification of the payment</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> or <paramref name="paymentId"/> is less than 1.</exception>
    public Task DeleteAsync(int invoiceId, int paymentId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");
        if (paymentId < 1) throw new ArgumentOutOfRangeException(nameof(paymentId), "Value must be greater than zero.");

        return this.DeleteSingleEntityAsync($"invoices/{invoiceId}/payments/{paymentId}.json", cancellationToken);
    }

    /// <summary>
    /// Issues a tax document for a payment on a proforma; returns the payment with tax_document_id. Also used for EET partial payments.
    /// </summary>
    /// <param name="invoiceId">Identification of the invoice</param>
    /// <param name="paymentId">Identification of the payment</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment, with its tax document ID.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> or <paramref name="paymentId"/> is less than 1.</exception>
    public Task<FakturoidInvoicePayment> CreateTaxDocumentAsync(int invoiceId, int paymentId, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");
        if (paymentId < 1) throw new ArgumentOutOfRangeException(nameof(paymentId), "Value must be greater than zero.");

        return this.PostAsync<FakturoidInvoicePayment>($"invoices/{invoiceId}/payments/{paymentId}/create_tax_document.json", cancellationToken: cancellationToken);
    }

}
