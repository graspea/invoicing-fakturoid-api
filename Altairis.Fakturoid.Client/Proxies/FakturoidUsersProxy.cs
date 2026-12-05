namespace Altairis.Fakturoid.Client.Proxies;

/// <summary>
/// Proxy class for working with users.
/// </summary>
public class FakturoidUsersProxy : FakturoidEntityProxy {

    internal FakturoidUsersProxy(FakturoidContext context) : base(context) { }

    /// <summary>
    /// Gets asynchronously list of all users of the account.
    /// </summary>
    /// <returns>List of <see cref="FakturoidUser"/> instances.</returns>
    public Task<IEnumerable<FakturoidUser>> SelectAsync() => this.GetUnpagedEntitiesAsync<FakturoidUser>("users.json");

    /// <summary>
    /// Gets asynchronously the current user, across accounts.
    /// </summary>
    /// <returns>The current <see cref="FakturoidUser"/>.</returns>
    public Task<FakturoidUser> SelectCurrentAsync() => this.GetSingleEntityAsync<FakturoidUser>("https://app.fakturoid.cz/api/v3/user.json");

}
