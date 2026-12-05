using System.Text.Json.Serialization;

namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Invoice data.
/// </summary>
/// <remarks>
/// Once an EET sale exists, number, currency, exchange_rate, vat_price_mode, round_total, transferred_tax_liability, oss, document_type, eet, eet_store, eet_cash_register, the deducted tax documents and the lines (adding, removing, quantity, vat_rate, price) cannot change (422) and the invoice cannot be deleted (403 document_locked).
/// </remarks>
public class FakturoidInvoice {
    /// <summary>
    /// Unique identifier in Fakturoid.
    /// </summary>
    [FakturoidReadOnly]
    public int Id { get; set; }

    /// <summary>
    /// Identifier in your application.
    /// </summary>
    public string CustomId { get; set; }

    /// <summary>
    /// Type of document.
    /// Values: partial_proforma, proforma, correction, tax_document, final_invoice, invoice
    /// </summary>
    [FakturoidCreateOnly]
    public string DocumentType { get; set; }

    /// <summary>
    /// What to issue after a proforma is paid.
    /// Values: final_invoice_paid, final_invoice, tax_document, none
    /// </summary>
    public string ProformaFollowupDocument { get; set; }

    /// <summary>
    /// Required only when creating a final invoice from tax documents.
    /// </summary>
    public List<int> TaxDocumentIds { get; set; }

    /// <summary>
    /// ID of the invoice being corrected.
    /// </summary>
    public int? CorrectionId { get; set; }

    /// <summary>
    /// Document number.
    /// </summary>
    public string Number { get; set; }

    /// <summary>
    /// ID of a number format.
    /// </summary>
    [FakturoidCreateOnly]
    public int? NumberFormatId { get; set; }

    /// <summary>
    /// Variable symbol.
    /// </summary>
    public string VariableSymbol { get; set; }

    /// <summary>
    /// Name of your company.
    /// </summary>
    [FakturoidReadOnly]
    public string YourName { get; set; }

    /// <summary>
    /// Your address street.
    /// </summary>
    [FakturoidReadOnly]
    public string YourStreet { get; set; }

    /// <summary>
    /// Your address city.
    /// </summary>
    [FakturoidReadOnly]
    public string YourCity { get; set; }

    /// <summary>
    /// Your address postal code.
    /// </summary>
    [FakturoidReadOnly]
    public string YourZip { get; set; }

    /// <summary>
    /// Your address country (ISO code).
    /// </summary>
    [FakturoidReadOnly]
    public string YourCountry { get; set; }

    /// <summary>
    /// Your registration number (IČO).
    /// </summary>
    [FakturoidReadOnly]
    public string YourRegistrationNo { get; set; }

    /// <summary>
    /// Your VAT number (DIČ).
    /// </summary>
    [FakturoidReadOnly]
    public string YourVatNo { get; set; }

    /// <summary>
    /// Your SK DIČ (only for Slovakia, does not start with country code).
    /// </summary>
    [FakturoidReadOnly]
    public string YourLocalVatNo { get; set; }

    /// <summary>
    /// Subject company name.
    /// </summary>
    public string ClientName { get; set; }

    /// <summary>
    /// Subject address street.
    /// </summary>
    public string ClientStreet { get; set; }

    /// <summary>
    /// Subject address city.
    /// </summary>
    public string ClientCity { get; set; }

    /// <summary>
    /// Subject address postal code.
    /// </summary>
    public string ClientZip { get; set; }

    /// <summary>
    /// Subject address country (ISO code).
    /// </summary>
    public string ClientCountry { get; set; }

    /// <summary>
    /// Enable delivery address.
    /// </summary>
    public bool? ClientHasDeliveryAddress { get; set; }

    /// <summary>
    /// Subject company delivery name.
    /// </summary>
    public string ClientDeliveryName { get; set; }

    /// <summary>
    /// Subject delivery address street.
    /// </summary>
    public string ClientDeliveryStreet { get; set; }

    /// <summary>
    /// Subject delivery address city.
    /// </summary>
    public string ClientDeliveryCity { get; set; }

    /// <summary>
    /// Subject delivery address postal code.
    /// </summary>
    public string ClientDeliveryZip { get; set; }

    /// <summary>
    /// Subject delivery address country (ISO code).
    /// </summary>
    public string ClientDeliveryCountry { get; set; }

    /// <summary>
    /// Subject registration number.
    /// </summary>
    public string ClientRegistrationNo { get; set; }

    /// <summary>
    /// Subject VAT number.
    /// </summary>
    public string ClientVatNo { get; set; }

    /// <summary>
    /// Subject SK DIČ (only for Slovakia, does not start with country code).
    /// </summary>
    public string ClientLocalVatNo { get; set; }

    /// <summary>
    /// Subject ID.
    /// </summary>
    public int? SubjectId { get; set; }

    /// <summary>
    /// Subject identifier in your application.
    /// </summary>
    public string SubjectCustomId { get; set; }

    /// <summary>
    /// Generator ID from which the document was generated.
    /// </summary>
    [FakturoidReadOnly]
    public int? GeneratorId { get; set; }

    /// <summary>
    /// ID of related document.
    /// </summary>
    public int? RelatedId { get; set; }

    /// <summary>
    /// Enable PayPal payment button on invoice.
    /// </summary>
    public bool? Paypal { get; set; }

    /// <summary>
    /// Enable GoPay payment button on invoice.
    /// </summary>
    public bool? Gopay { get; set; }

    /// <summary>
    /// Token string for the webinvoice URL.
    /// </summary>
    [FakturoidReadOnly]
    public string Token { get; set; }

    /// <summary>
    /// Current state of the document.
    /// Values: open, sent, overdue, paid, cancelled, uncollectible
    /// </summary>
    [FakturoidReadOnly]
    public string Status { get; set; }

    /// <summary>
    /// Order number in your application.
    /// </summary>
    public string OrderNumber { get; set; }

    /// <summary>
    /// Date of issue.
    /// The caller passes the local calendar date; the time and the DateTimeKind are ignored.
    /// </summary>
    [JsonConverter(typeof(FakturoidDateConverter))]
    public DateTime? IssuedOn { get; set; }

    /// <summary>
    /// Chargeable event date.
    /// Date, format yyyy-MM-dd.
    /// </summary>
    public string TaxableFulfillmentDue { get; set; }

    /// <summary>
    /// Number of days until the invoice becomes overdue.
    /// </summary>
    public int? Due { get; set; }

    /// <summary>
    /// Date when the invoice becomes overdue.
    /// </summary>
    [FakturoidReadOnly]
    public DateTime DueOn { get; set; }

    /// <summary>
    /// Date and time of sending the document via email.
    /// </summary>
    [FakturoidReadOnly]
    public DateTime? SentAt { get; set; }

    /// <summary>
    /// Date when the document was marked as paid.
    /// </summary>
    [FakturoidReadOnly]
    public DateTime? PaidOn { get; set; }

    /// <summary>
    /// Date and time of sending a reminder.
    /// </summary>
    [FakturoidReadOnly]
    public DateTime? ReminderSentAt { get; set; }

    /// <summary>
    /// Date and time of sending the last reminder.
    /// </summary>
    [FakturoidReadOnly]
    public DateTime? LastReminderSentAt { get; set; }

    /// <summary>
    /// Date and time of sending the due date reminder.
    /// </summary>
    [FakturoidReadOnly]
    public DateTime? DueDateReminderSentAt { get; set; }

    /// <summary>
    /// Date and time when the invoice was cancelled (only for non-VAT-payers).
    /// </summary>
    [FakturoidReadOnly]
    public DateTime? CancelledAt { get; set; }

    /// <summary>
    /// Date and time when an invoice was marked as uncollectible.
    /// </summary>
    [FakturoidReadOnly]
    public DateTime? UncollectibleAt { get; set; }

    /// <summary>
    /// Date and time when the document was locked.
    /// </summary>
    [FakturoidReadOnly]
    public DateTime? LockedAt { get; set; }

    /// <summary>
    /// Date when the client visited the webinvoice.
    /// </summary>
    [FakturoidReadOnly]
    public DateTime? WebinvoiceSeenOn { get; set; }

    /// <summary>
    /// Text before lines.
    /// </summary>
    public string Note { get; set; }

    /// <summary>
    /// Invoice footer.
    /// </summary>
    public string FooterNote { get; set; }

    /// <summary>
    /// Private note.
    /// </summary>
    public string PrivateNote { get; set; }

    /// <summary>
    /// List of tags.
    /// </summary>
    public List<string> Tags { get; set; }

    /// <summary>
    /// Bank account ID (used only on create action).
    /// </summary>
    [FakturoidCreateOnly]
    public int? BankAccountId { get; set; }

    /// <summary>
    /// Bank account number.
    /// </summary>
    public string BankAccount { get; set; }

    /// <summary>
    /// IBAN.
    /// </summary>
    public string Iban { get; set; }

    /// <summary>
    /// BIC (for SWIFT payments).
    /// </summary>
    public string SwiftBic { get; set; }

    /// <summary>
    /// Controls IBAN visibility on the document webinvoice and PDF.
    /// Values: automatically, always
    /// </summary>
    public string IbanVisibility { get; set; }

    /// <summary>
    /// Show „Do not pay, …“ on document webinvoice and PDF.
    /// </summary>
    public bool? ShowAlreadyPaidNoteInPdf { get; set; }

    /// <summary>
    /// Payment method.
    /// Values: bank, cash, cod, card, paypal, custom
    /// </summary>
    public string PaymentMethod { get; set; }

    /// <summary>
    /// Custom payment method.
    /// </summary>
    public string CustomPaymentMethod { get; set; }

    /// <summary>
    /// Hide bank account on webinvoice and PDF.
    /// </summary>
    public bool? HideBankAccount { get; set; }

    /// <summary>
    /// Invoice visual theme.
    /// Values: solaris, aurora, phoenix, orion, lyra, vega
    /// Default: Inherit from account settings
    /// </summary>
    public string Theme { get; set; }

    /// <summary>
    /// Show QR payment code on webinvoice and PDF.
    /// Default: Inherit from account settings
    /// </summary>
    public bool? QrPayment { get; set; }

    /// <summary>
    /// Currency ISO code.
    /// </summary>
    public string Currency { get; set; }

    /// <summary>
    /// Exchange rate (required if document currency differs from account currency).
    /// </summary>
    public decimal? ExchangeRate { get; set; }

    /// <summary>
    /// Language of the document.
    /// Values: cz, sk, en, de, fr, it, es, ru, pl, hu, ro
    /// </summary>
    public string Language { get; set; }

    /// <summary>
    /// Use reverse charge.
    /// </summary>
    public bool? TransferredTaxLiability { get; set; }

    /// <summary>
    /// Supply code for statement about invoices in reverse charge.
    /// </summary>
    public string SupplyCode { get; set; }

    /// <summary>
    /// Use OSS mode.
    /// Values: disabled, service, goods
    /// </summary>
    public string Oss { get; set; }

    /// <summary>
    /// Calculate VAT from base or final amount.
    /// Values: without_vat, from_total_with_vat
    /// </summary>
    public string VatPriceMode { get; set; }

    /// <summary>
    /// Round total amount (VAT included).
    /// </summary>
    public bool? RoundTotal { get; set; }

    /// <summary>
    /// Record the invoice as a sale in EET 2.0 (Czech electronic sales records).
    /// Null = not sent: the invoice inherits from its proforma or corrected document, else the account's invoice_eet.
    /// Cannot be set to false once a sale exists (422). Before 1 Jan 2027 the production environment stores false.
    /// If a sale cannot be created, the API saves the invoice without error and with eet false; check Eet and EetRecords in the response.
    /// </summary>
    public bool? Eet { get; set; }

    /// <summary>
    /// EET unit number (evidenční jednotka, as registered in DIS+), 1-999999999.
    /// Null in a response = account default.
    /// </summary>
    public int? EetStore { get; set; }

    /// <summary>
    /// EET cash register id, max 20 chars [A-Za-z0-9 .,:;/#-_].
    /// Null in a response = account default.
    /// </summary>
    public string EetCashRegister { get; set; }

    /// <summary>
    /// Total without VAT.
    /// </summary>
    [FakturoidReadOnly]
    public decimal? Subtotal { get; set; }

    /// <summary>
    /// Total with VAT.
    /// </summary>
    [FakturoidReadOnly]
    public decimal? Total { get; set; }

    /// <summary>
    /// Total without VAT in the account currency.
    /// </summary>
    [FakturoidReadOnly]
    public decimal? NativeSubtotal { get; set; }

    /// <summary>
    /// Total with VAT in the account currency.
    /// </summary>
    [FakturoidReadOnly]
    public decimal? NativeTotal { get; set; }

    /// <summary>
    /// Rounding adjustment (difference caused by rounding the total amount).
    /// </summary>
    [FakturoidReadOnly]
    public decimal? RoundingAdjustment { get; set; }

    /// <summary>
    /// Remaining amount to pay (VAT included).
    /// </summary>
    [FakturoidReadOnly]
    public decimal? RemainingAmount { get; set; }

    /// <summary>
    /// Remaining amount to pay in the account currency (VAT included).
    /// </summary>
    [FakturoidReadOnly]
    public decimal? RemainingNativeAmount { get; set; }

    /// <summary>
    /// EET sale records of the invoice.
    /// Every GET request counts against the API limit; prefer the invoice_eet_status_changed webhook to polling this list.
    /// </summary>
    [FakturoidReadOnly]
    public List<FakturoidEetRecord> EetRecords { get; set; }

    /// <summary>
    /// List of lines to invoice.
    /// </summary>
    public List<FakturoidLine> Lines { get; set; }

    /// <summary>
    /// VAT rates summary.
    /// </summary>
    [FakturoidReadOnly]
    public List<FakturoidVatRateSummary> VatRatesSummary { get; set; }

    /// <summary>
    /// List of paid advances (if final invoice).
    /// </summary>
    [FakturoidReadOnly]
    public List<FakturoidInvoicePaidAdvance> PaidAdvances { get; set; }

    /// <summary>
    /// List of payments.
    /// </summary>
    [FakturoidReadOnly]
    public List<FakturoidInvoicePayment> Payments { get; set; }

    /// <summary>
    /// List of attachments.
    /// Only attachments with <see cref="FakturoidAttachment.DataUrl"/> are uploaded. To add files to an existing document, assign a new list holding only the new attachments; do not append to the list read from the API.
    /// </summary>
    public List<FakturoidAttachment> Attachments { get; set; }

    /// <summary>
    /// Serializes the attachments only when at least one holds a DataUrl.
    /// Only attachments with DataUrl are uploaded; to add files to an existing invoice assign a list holding only the new attachments.
    /// </summary>
    internal bool ShouldSerializeAttachments() => this.Attachments != null && this.Attachments.Any(a => a.DataUrl != null);

    /// <summary>
    /// Document HTML web address.
    /// </summary>
    [FakturoidReadOnly]
    public string HtmlUrl { get; set; }

    /// <summary>
    /// Webinvoice web address.
    /// </summary>
    [FakturoidReadOnly]
    public string PublicHtmlUrl { get; set; }

    /// <summary>
    /// Document API address.
    /// </summary>
    [FakturoidReadOnly]
    public string Url { get; set; }

    /// <summary>
    /// PDF download address.
    /// </summary>
    [FakturoidReadOnly]
    public string PdfUrl { get; set; }

    /// <summary>
    /// Subject API address.
    /// </summary>
    [FakturoidReadOnly]
    public string SubjectUrl { get; set; }

    /// <summary>
    /// Date and time of document creation.
    /// </summary>
    [FakturoidReadOnly]
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Date and time of last document update.
    /// </summary>
    [FakturoidReadOnly]
    public DateTimeOffset UpdatedAt { get; set; }
}