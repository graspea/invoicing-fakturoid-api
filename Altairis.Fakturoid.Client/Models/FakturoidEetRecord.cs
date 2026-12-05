namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// EET sale record of an invoice.
/// </summary>
public class FakturoidEetRecord {
    /// <summary>
    /// Unique identifier in Fakturoid.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// VAT number the sale was recorded for.
    /// </summary>
    public string VatNo { get; set; }

    /// <summary>
    /// Document number.
    /// </summary>
    public string Number { get; set; }

    /// <summary>
    /// EET unit number (evidenční jednotka, as registered in DIS+).
    /// </summary>
    public int? Store { get; set; }

    /// <summary>
    /// EET cash register id.
    /// </summary>
    public string CashRegister { get; set; }

    /// <summary>
    /// Time of the sale: the moment the invoice with eet true was saved.
    /// </summary>
    public DateTimeOffset? PaidAt { get; set; }

    /// <summary>
    /// Amount of the sale. The API sends it as a string; it is negative for a cancellation or correction.
    /// </summary>
    public decimal? Total { get; set; }

    /// <summary>
    /// State of the sale.
    /// Values: waiting, waiting_for_certificate, recorded, failed
    /// Legacy EET 1.0: waiting, pkp, fik
    /// </summary>
    public string Status { get; set; }

    /// <summary>
    /// Confirmation code (POK).
    /// </summary>
    public string Pok { get; set; }

    /// <summary>
    /// Date and time the POK was received.
    /// </summary>
    public DateTimeOffset? PokReceivedAt { get; set; }

    /// <summary>
    /// EET error code: -1 and 8 temporary (still waiting), 4 invalid signature (waiting_for_certificate), others permanent (failed).
    /// </summary>
    public int? ErrorCode { get; set; }

    /// <summary>
    /// EET error text.
    /// </summary>
    public string ErrorText { get; set; }

    /// <summary>
    /// Date and time the sale was rejected.
    /// </summary>
    public DateTimeOffset? RejectedAt { get; set; }

    /// <summary>
    /// Date and time the sale was finished.
    /// </summary>
    public DateTimeOffset? FinishedAt { get; set; }

    /// <summary>
    /// EET warnings.
    /// </summary>
    public List<FakturoidEetWarning> Warnings { get; set; }

    /// <summary>
    /// Number of attempts to send the sale.
    /// </summary>
    public int? Attempts { get; set; }

    /// <summary>
    /// Date and time of the last attempt.
    /// </summary>
    public DateTimeOffset? LastAttemptAt { get; set; }

    /// <summary>
    /// UUID of the last attempt.
    /// </summary>
    public string LastUuid { get; set; }

    /// <summary>
    /// True for the EET playground; the POK ends with -ff.
    /// </summary>
    public bool? Playground { get; set; }

    /// <summary>
    /// Fiscal identification code (EET 1.0 only).
    /// </summary>
    public string Fik { get; set; }

    /// <summary>
    /// Security code of the taxpayer (EET 1.0 only).
    /// </summary>
    public string Bkp { get; set; }

    /// <summary>
    /// Signature code of the taxpayer (EET 1.0 only).
    /// </summary>
    public string Pkp { get; set; }

    /// <summary>
    /// Date and time the FIK was received (EET 1.0 only).
    /// </summary>
    public DateTimeOffset? FikReceivedAt { get; set; }

    /// <summary>
    /// Base amount not subject to VAT (EET 1.0 only).
    /// </summary>
    public decimal? VatBase0 { get; set; }

    /// <summary>
    /// Base amount for the basic VAT rate (EET 1.0 only).
    /// </summary>
    public decimal? VatBase1 { get; set; }

    /// <summary>
    /// Base amount for the first lowered VAT rate (EET 1.0 only).
    /// </summary>
    public decimal? VatBase2 { get; set; }

    /// <summary>
    /// Base amount for the second lowered VAT rate (EET 1.0 only).
    /// </summary>
    public decimal? VatBase3 { get; set; }

    /// <summary>
    /// VAT amount for the basic VAT rate (EET 1.0 only).
    /// </summary>
    public decimal? Vat1 { get; set; }

    /// <summary>
    /// VAT amount for the first lowered VAT rate (EET 1.0 only).
    /// </summary>
    public decimal? Vat2 { get; set; }

    /// <summary>
    /// VAT amount for the second lowered VAT rate (EET 1.0 only).
    /// </summary>
    public decimal? Vat3 { get; set; }

    /// <summary>
    /// True when the payment was recorded outside Fakturoid and the codes were supplied through the API (EET 1.0 only).
    /// </summary>
    public bool? External { get; set; }

    /// <summary>
    /// ID of the invoice the sale belongs to.
    /// </summary>
    public int? InvoiceId { get; set; }

    /// <summary>
    /// Date and time of record creation.
    /// </summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>
    /// Date and time of last record update.
    /// </summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}

/// <summary>
/// EET warning (codes 1, 4, 5, 6).
/// </summary>
public class FakturoidEetWarning {
    /// <summary>
    /// Warning code: 1, 4, 5 or 6.
    /// </summary>
    public int? Code { get; set; }

    /// <summary>
    /// Warning text.
    /// </summary>
    public string Text { get; set; }
}
