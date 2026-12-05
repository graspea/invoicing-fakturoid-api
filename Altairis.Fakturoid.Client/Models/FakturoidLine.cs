using System.Text.Json.Serialization;

namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Invoice line.
/// </summary>
public class FakturoidLine {
    /// <summary>
    /// Unique identifier in Fakturoid.
    /// Send back to update this line; omit to add a new line.
    /// </summary>
    public int? Id { get; set; }

    /// <summary>
    /// Line name.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Quantity.
    /// Default: 1
    /// </summary>
    public decimal? Quantity { get; set; }

    /// <summary>
    /// Unit name.
    /// </summary>
    public string UnitName { get; set; }

    /// <summary>
    /// Unit price.
    /// Required on create.
    /// </summary>
    public decimal? UnitPrice { get; set; }

    /// <summary>
    /// VAT rate.
    /// Default: 0
    /// </summary>
    public decimal? VatRate { get; set; }

    /// <summary>
    /// Unit price without VAT.
    /// </summary>
    [FakturoidReadOnly]
    public decimal UnitPriceWithoutVat { get; set; }

    /// <summary>
    /// Unit price including VAT.
    /// </summary>
    [FakturoidReadOnly]
    public decimal UnitPriceWithVat { get; set; }

    /// <summary>
    /// Total price without VAT.
    /// </summary>
    [FakturoidReadOnly]
    public decimal TotalPriceWithoutVat { get; set; }

    /// <summary>
    /// Total VAT.
    /// </summary>
    [FakturoidReadOnly]
    public decimal TotalVat { get; set; }

    /// <summary>
    /// Total price without VAT in account currency.
    /// </summary>
    [FakturoidReadOnly]
    public decimal NativeTotalPriceWithoutVat { get; set; }

    /// <summary>
    /// Total VAT in account currency.
    /// </summary>
    [FakturoidReadOnly]
    public decimal NativeTotalVat { get; set; }

    /// <summary>
    /// ID of the related inventory item.
    /// </summary>
    public int? InventoryItemId { get; set; }

    /// <summary>
    /// Stock Keeping Unit (SKU).
    /// </summary>
    public string Sku { get; set; }

    /// <summary>
    /// Inventory information (remove = null).
    /// </summary>
    [FakturoidReadOnly]
    public FakturoidInventory Inventory { get; set; }

    /// <summary>
    /// Set true together with Id to delete the line.
    /// </summary>
    [JsonPropertyName("_destroy")]
    public bool? Destroy { get; set; }
}
