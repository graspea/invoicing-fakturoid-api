namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with users.
/// </summary>
public class FakturoidUsersProxy : FakturoidEntityProxy {

    internal FakturoidUsersProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all users of the account.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>List of <see cref="FakturoidUser"/> instances.</returns>
    public Task<IEnumerable<FakturoidUser>> SelectAsync(CancellationToken cancellationToken = default) => this.GetUnpagedEntitiesAsync<FakturoidUser>("users.json", cancellationToken: cancellationToken);

    /// <summary>
    /// Gets asynchronously the current user, across accounts.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The current <see cref="FakturoidUser"/>.</returns>
    public Task<FakturoidUser> SelectCurrentAsync(CancellationToken cancellationToken = default) => this.GetSingleEntityAsync<FakturoidUser>("../../user.json", cancellationToken); // user.json is at the API root, two levels above the account

}
