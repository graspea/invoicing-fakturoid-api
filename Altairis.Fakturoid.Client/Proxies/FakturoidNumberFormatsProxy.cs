namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with number formats
/// </summary>
public class FakturoidNumberFormatsProxy : FakturoidEntityProxy {

    internal FakturoidNumberFormatsProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all number formats.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidNumberFormat"/> instances.</returns>
    public Task<IEnumerable<FakturoidNumberFormat>> SelectAsync(CancellationToken cancellationToken = default) => this.GetUnpagedEntitiesAsync<FakturoidNumberFormat>("number_formats/invoices.json", cancellationToken: cancellationToken);

}
