namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Names of events that can trigger a webhook.
/// </summary>
public static class FakturoidWebhookEvents {

    /// <summary>
    /// Event <c>invoice_created</c>.
    /// </summary>
    public const string InvoiceCreated = "invoice_created";

    /// <summary>
    /// Event <c>invoice_updated</c>.
    /// </summary>
    public const string InvoiceUpdated = "invoice_updated";

    /// <summary>
    /// Event <c>invoice_removed</c>.
    /// </summary>
    public const string InvoiceRemoved = "invoice_removed";

    /// <summary>
    /// Event <c>invoice_restored</c>.
    /// </summary>
    public const string InvoiceRestored = "invoice_restored";

    /// <summary>
    /// Event <c>invoice_overdue</c>.
    /// </summary>
    public const string InvoiceOverdue = "invoice_overdue";

    /// <summary>
    /// Event <c>invoice_paid</c>.
    /// </summary>
    public const string InvoicePaid = "invoice_paid";

    /// <summary>
    /// Event <c>invoice_payment_added</c>.
    /// </summary>
    public const string InvoicePaymentAdded = "invoice_payment_added";

    /// <summary>
    /// Event <c>invoice_payment_removed</c>.
    /// </summary>
    public const string InvoicePaymentRemoved = "invoice_payment_removed";

    /// <summary>
    /// Event <c>invoice_sent</c>.
    /// </summary>
    public const string InvoiceSent = "invoice_sent";

    /// <summary>
    /// Event <c>invoice_locked</c>.
    /// </summary>
    public const string InvoiceLocked = "invoice_locked";

    /// <summary>
    /// Event <c>invoice_unlocked</c>.
    /// </summary>
    public const string InvoiceUnlocked = "invoice_unlocked";

    /// <summary>
    /// Event <c>invoice_cancelled</c>.
    /// </summary>
    public const string InvoiceCancelled = "invoice_cancelled";

    /// <summary>
    /// Event <c>invoice_cancellation_removed</c>.
    /// </summary>
    public const string InvoiceCancellationRemoved = "invoice_cancellation_removed";

    /// <summary>
    /// Event <c>invoice_uncollectible</c>.
    /// </summary>
    public const string InvoiceUncollectible = "invoice_uncollectible";

    /// <summary>
    /// Event <c>invoice_uncollectible_removed</c>.
    /// </summary>
    public const string InvoiceUncollectibleRemoved = "invoice_uncollectible_removed";

    /// <summary>
    /// EET 2.0 sale state changed (not sent when the sale is created); body.invoice is the full invoice.
    /// </summary>
    public const string InvoiceEetStatusChanged = "invoice_eet_status_changed";

    /// <summary>
    /// Event <c>generator_created</c>.
    /// </summary>
    public const string GeneratorCreated = "generator_created";

    /// <summary>
    /// Event <c>generator_updated</c>.
    /// </summary>
    public const string GeneratorUpdated = "generator_updated";

    /// <summary>
    /// Event <c>generator_removed</c>.
    /// </summary>
    public const string GeneratorRemoved = "generator_removed";

    /// <summary>
    /// Event <c>generator_restored</c>.
    /// </summary>
    public const string GeneratorRestored = "generator_restored";

    /// <summary>
    /// Event <c>recurring_generator_created</c>.
    /// </summary>
    public const string RecurringGeneratorCreated = "recurring_generator_created";

    /// <summary>
    /// Event <c>recurring_generator_updated</c>.
    /// </summary>
    public const string RecurringGeneratorUpdated = "recurring_generator_updated";

    /// <summary>
    /// Event <c>recurring_generator_removed</c>.
    /// </summary>
    public const string RecurringGeneratorRemoved = "recurring_generator_removed";

    /// <summary>
    /// Event <c>recurring_generator_restored</c>.
    /// </summary>
    public const string RecurringGeneratorRestored = "recurring_generator_restored";

    /// <summary>
    /// Event <c>recurring_generator_invoice_created</c>.
    /// </summary>
    public const string RecurringGeneratorInvoiceCreated = "recurring_generator_invoice_created";

    /// <summary>
    /// Event <c>recurring_generator_paused</c>.
    /// </summary>
    public const string RecurringGeneratorPaused = "recurring_generator_paused";

    /// <summary>
    /// Event <c>expense_created</c>.
    /// </summary>
    public const string ExpenseCreated = "expense_created";

    /// <summary>
    /// Event <c>expense_updated</c>.
    /// </summary>
    public const string ExpenseUpdated = "expense_updated";

    /// <summary>
    /// Event <c>expense_removed</c>.
    /// </summary>
    public const string ExpenseRemoved = "expense_removed";

    /// <summary>
    /// Event <c>expense_restored</c>.
    /// </summary>
    public const string ExpenseRestored = "expense_restored";

    /// <summary>
    /// Event <c>expense_overdue</c>.
    /// </summary>
    public const string ExpenseOverdue = "expense_overdue";

    /// <summary>
    /// Event <c>expense_paid</c>.
    /// </summary>
    public const string ExpensePaid = "expense_paid";

    /// <summary>
    /// Event <c>expense_payment_added</c>.
    /// </summary>
    public const string ExpensePaymentAdded = "expense_payment_added";

    /// <summary>
    /// Event <c>expense_payment_removed</c>.
    /// </summary>
    public const string ExpensePaymentRemoved = "expense_payment_removed";

    /// <summary>
    /// Event <c>expense_locked</c>.
    /// </summary>
    public const string ExpenseLocked = "expense_locked";

    /// <summary>
    /// Event <c>expense_unlocked</c>.
    /// </summary>
    public const string ExpenseUnlocked = "expense_unlocked";

    /// <summary>
    /// Event <c>inbox_file_created</c>.
    /// </summary>
    public const string InboxFileCreated = "inbox_file_created";

    /// <summary>
    /// Event <c>inbox_file_updated</c>.
    /// </summary>
    public const string InboxFileUpdated = "inbox_file_updated";

    /// <summary>
    /// Event <c>inbox_file_removed</c>.
    /// </summary>
    public const string InboxFileRemoved = "inbox_file_removed";

    /// <summary>
    /// Event <c>inbox_file_removed_all</c>.
    /// </summary>
    public const string InboxFileRemovedAll = "inbox_file_removed_all";

    /// <summary>
    /// Event <c>inbox_file_ocr_processing_failed</c>.
    /// </summary>
    public const string InboxFileOcrProcessingFailed = "inbox_file_ocr_processing_failed";

    /// <summary>
    /// Event <c>inbox_file_ocr_processing_rejected</c>.
    /// </summary>
    public const string InboxFileOcrProcessingRejected = "inbox_file_ocr_processing_rejected";

    /// <summary>
    /// Event <c>inbox_file_ocr_processed</c>.
    /// </summary>
    public const string InboxFileOcrProcessed = "inbox_file_ocr_processed";

    /// <summary>
    /// Event <c>inventory_item_created</c>.
    /// </summary>
    public const string InventoryItemCreated = "inventory_item_created";

    /// <summary>
    /// Event <c>inventory_item_updated</c>.
    /// </summary>
    public const string InventoryItemUpdated = "inventory_item_updated";

    /// <summary>
    /// Event <c>inventory_item_removed</c>.
    /// </summary>
    public const string InventoryItemRemoved = "inventory_item_removed";

    /// <summary>
    /// Event <c>inventory_item_archived</c>.
    /// </summary>
    public const string InventoryItemArchived = "inventory_item_archived";

    /// <summary>
    /// Event <c>inventory_item_unarchived</c>.
    /// </summary>
    public const string InventoryItemUnarchived = "inventory_item_unarchived";

    /// <summary>
    /// Event <c>inventory_move_created</c>.
    /// </summary>
    public const string InventoryMoveCreated = "inventory_move_created";

    /// <summary>
    /// Event <c>inventory_move_updated</c>.
    /// </summary>
    public const string InventoryMoveUpdated = "inventory_move_updated";

    /// <summary>
    /// Event <c>inventory_move_removed</c>.
    /// </summary>
    public const string InventoryMoveRemoved = "inventory_move_removed";

    /// <summary>
    /// Event <c>subject_created</c>.
    /// </summary>
    public const string SubjectCreated = "subject_created";

    /// <summary>
    /// Event <c>subject_updated</c>.
    /// </summary>
    public const string SubjectUpdated = "subject_updated";

    /// <summary>
    /// Event <c>subject_removed</c>.
    /// </summary>
    public const string SubjectRemoved = "subject_removed";
}
