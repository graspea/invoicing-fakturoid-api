using System.Text.Json.Serialization;

namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Retail price of an inventory item in a currency other than the account currency.
/// </summary>
public class FakturoidRetailPrice {

    /// <summary>
    /// Unique identifier in Fakturoid. Send it back to update or delete the price.
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Retail price per unit. Required.
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// Currency code (3 characters). Required.
    /// </summary>
    public string Currency { get; set; }

    /// <summary>
    /// Date and time of price creation.
    /// </summary>
    [FakturoidReadOnly]
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Date and time of last price update.
    /// </summary>
    [FakturoidReadOnly]
    public DateTimeOffset UpdatedAt { get; set; }

    /// <summary>
    /// Set to true together with <see cref="Id" /> to delete the price.
    /// </summary>
    [JsonPropertyName("_destroy")]
    public bool? Destroy { get; set; }

}
