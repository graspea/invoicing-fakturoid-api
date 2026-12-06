namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for sending messages related to invoices
/// </summary>
public class FakturoidInvoiceMessageProxy : FakturoidEntityProxy {

    internal FakturoidInvoiceMessageProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Sends message to the invoice's subject
    /// </summary>
    /// <param name="invoiceId">Identification of the invoice</param>
    /// <param name="message">Optional message, <see href="https://www.fakturoid.cz/api/v3/invoice-messages"/></param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="invoiceId"/> is less than 1.</exception>
    public Task SendAsync(int invoiceId, FakturoidInvoiceMessage message = null, CancellationToken cancellationToken = default) {
        if (invoiceId < 1) throw new ArgumentOutOfRangeException(nameof(invoiceId), "Value must be greater than zero.");

        return this.PostAsync($"invoices/{invoiceId}/message.json", message ?? new FakturoidInvoiceMessage(), cancellationToken);
    }

}
