namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class form working with bank accounts
/// </summary>
public class FakturoidBankAccountsProxy : FakturoidEntityProxy {

    internal FakturoidBankAccountsProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all bank accounts.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidBankAccount"/> instances.</returns>
    public Task<IEnumerable<FakturoidBankAccount>> SelectAsync(CancellationToken cancellationToken = default) => this.GetUnpagedEntitiesAsync<FakturoidBankAccount>("bank_accounts.json", cancellationToken: cancellationToken);

}
