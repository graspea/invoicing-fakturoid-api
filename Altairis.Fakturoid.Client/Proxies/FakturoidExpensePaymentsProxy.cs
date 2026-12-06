namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with expense payments.
/// </summary>
public class FakturoidExpensePaymentsProxy : FakturoidEntityProxy {

    internal FakturoidExpensePaymentsProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Creates asynchronously a payment of the expense.
    /// </summary>
    /// <param name="expenseId">The expense id.</param>
    /// <param name="payment">The new payment. If omitted, Fakturoid applies its defaults (the remaining amount to pay).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>ID of newly created payment.</returns>
    /// <exception cref="ArgumentOutOfRangeException">expenseId;Value must be greater than zero.</exception>
    public async Task<int> CreateAsync(int expenseId, FakturoidExpensePayment payment = null, CancellationToken cancellationToken = default) => expenseId < 1 ? throw new ArgumentOutOfRangeException(nameof(expenseId), "Value must be greater than zero.") : await this.CreateEntityAsync($"expenses/{expenseId}/payments.json", payment ?? new FakturoidExpensePayment(), cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Deletes asynchronously a payment of the expense.
    /// </summary>
    /// <param name="expenseId">The expense id.</param>
    /// <param name="paymentId">The payment id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentOutOfRangeException">expenseId or paymentId;Value must be greater than zero.</exception>
    public Task DeleteAsync(int expenseId, int paymentId, CancellationToken cancellationToken = default) {
        if (expenseId < 1) throw new ArgumentOutOfRangeException(nameof(expenseId), "Value must be greater than zero.");
        if (paymentId < 1) throw new ArgumentOutOfRangeException(nameof(paymentId), "Value must be greater than zero.");

        return this.DeleteSingleEntityAsync($"expenses/{expenseId}/payments/{paymentId}.json", cancellationToken);
    }

}
