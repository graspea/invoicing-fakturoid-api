using System.Text;

namespace Altairis.Fakturoid.Client;

/// <summary>
/// Derives the low-cardinality name of an operation from its method and URI: <c>GET invoices/{id}.json</c>. Only the literal segments the library itself sends
/// are kept; any other segment is a placeholder, so no entity ID, slug or free value reaches a name, and the query string never does.
/// </summary>
internal static class FakturoidOperationName {
    internal const string TokenOnly = "GetAccessToken";
    private const string Id = "{id}";
    private const string Uuid = "{uuid}";
    private const string Value = "{value}";
    private const string Account = "{account}";

    // The literal segments of the paths the built-in proxies and the pipeline send.
    private static readonly HashSet<string> Literals = new(StringComparer.Ordinal) {
        "account", "activate", "archive", "archived", "attachments", "bank_accounts", "create_tax_document", "download", "events", "expenses", "failed_deliveries",
        "fire", "generators", "inbox_files", "inventory_items", "inventory_moves", "invoices", "low_quantity", "message", "number_formats", "paid", "pause", "payments",
        "recurring_generators", "search", "send_to_ocr", "subjects", "todos", "toggle_completion", "unarchive", "user", "users", "webhooks",
        "accounts", "oauth", "token", "revoke",
    };

    // The event actions of fire.json that the library sends.
    private static readonly HashSet<string> Events = new(StringComparer.Ordinal) {
        "lock", "unlock", "cancel", "undo_cancel", "mark_as_sent", "mark_as_uncollectible", "undo_uncollectible",
    };

    /// <summary>
    /// Builds the name of an operation.
    /// </summary>
    /// <param name="method">The HTTP method.</param>
    /// <param name="target">The absolute URI of the request.</param>
    /// <param name="baseAddress">The base address of the API.</param>
    /// <param name="requestBase">The account base address for a context, the base address for a static call.</param>
    /// <returns>The method, a space and the path template.</returns>
    internal static string Create(string method, Uri target, Uri baseAddress, Uri requestBase) => method + " " + Template(target, baseAddress, requestBase);

    /// <summary>
    /// Builds the path template of a URI, without the query.
    /// </summary>
    internal static string Template(Uri target, Uri baseAddress, Uri requestBase) {
        var path = target.AbsolutePath;
        var relative = Relative(path, requestBase.AbsolutePath) ?? Relative(path, baseAddress.AbsolutePath) ?? path.TrimStart('/');
        var builder = new StringBuilder(relative.Length);
        var previous = (string)null;
        foreach (var segment in relative.Split('/')) {
            if (segment.Length == 0) continue;
            var mapped = previous == "accounts" ? Account : Map(segment);
            if (builder.Length > 0) builder.Append('/');
            builder.Append(mapped);
            previous = mapped;
        }
        return builder.ToString();
    }

    /// <summary>
    /// Gets the event action of a <c>fire.json</c> request: a known one, <c>{value}</c> for any other; null when the URI is not a <c>fire.json</c> request or has no <c>event</c> parameter.
    /// </summary>
    internal static string Event(Uri target) {
        if (!target.AbsolutePath.EndsWith("/fire.json", StringComparison.Ordinal)) return null;
        var query = target.Query;
        if (query.Length < 2) return null;
        foreach (var pair in query.Substring(1).Split('&')) {
            var equals = pair.IndexOf('=');
            if (equals < 0 || !string.Equals(pair.Substring(0, equals), "event", StringComparison.Ordinal)) continue;
            var value = Uri.UnescapeDataString(pair.Substring(equals + 1));
            return Events.Contains(value) ? value : Value;
        }
        return null;
    }

    private static string Relative(string path, string prefix) => path.StartsWith(prefix, StringComparison.Ordinal) ? path.Substring(prefix.Length) : null;

    private static string Map(string segment) {
        var suffix = segment.EndsWith(".json", StringComparison.Ordinal) ? ".json" : segment.EndsWith(".pdf", StringComparison.Ordinal) ? ".pdf" : string.Empty;
        var stem = segment.Substring(0, segment.Length - suffix.Length);
        if (stem.Length == 0) return Value + suffix;
        if (IsDigits(stem)) return Id + suffix;
        if (Guid.TryParse(stem, out _)) return Uuid + suffix;
        return (Literals.Contains(stem) ? stem : Value) + suffix;
    }

    private static bool IsDigits(string value) {
        foreach (var c in value) {
            if (c < '0' || c > '9') return false;
        }
        return true;
    }
}
