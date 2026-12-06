namespace Graspea.Fakturoid.Client.Models;

/// <summary>
/// Values of <see cref="FakturoidUser.AllowedScope"/> and <see cref="FakturoidUserAccount.AllowedScope"/> as Fakturoid's API documentation lists them.
/// Treat the list as not exhaustive: handle a value that is not listed here.
/// </summary>
public static class FakturoidAllowedScopes {

    /// <summary>
    /// Value <c>invoices</c>.
    /// </summary>
    public const string Invoices = "invoices";

    /// <summary>
    /// Value <c>expenses</c>.
    /// </summary>
    public const string Expenses = "expenses";

    /// <summary>
    /// Value <c>reports</c>.
    /// </summary>
    public const string Reports = "reports";
}
