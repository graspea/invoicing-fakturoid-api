namespace Graspea.Fakturoid.Client.Models;

/// <summary>
/// Values of <see cref="FakturoidUser.Permission"/> and <see cref="FakturoidUserAccount.Permission"/> that appear in the examples of Fakturoid's API documentation.
/// The list is not exhaustive: the API values of other permission levels are not documented. Compare ordinally and handle a value that is not listed here.
/// </summary>
public static class FakturoidUserPermissions {

    /// <summary>
    /// Value <c>owner</c>.
    /// </summary>
    public const string Owner = "owner";

    /// <summary>
    /// Value <c>read</c>.
    /// </summary>
    public const string Read = "read";
}
