using System.Globalization;
using System.Net;
using System.Text.Json;

namespace Graspea.Fakturoid.Client;

/// <summary>
/// The exception representing error returned by Fakturoid API.
/// </summary>
public class FakturoidException : Exception {

    #region Required by exception infrastructure

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidException"/> class.
    /// </summary>
    public FakturoidException() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public FakturoidException(string message)
        : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidException"/> class.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <param name="args">The args.</param>
    public FakturoidException(string format, params object[] args)
        : base(string.Format(format, args)) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidException"/> class.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified.</param>
    public FakturoidException(string message, Exception innerException)
        : base(message, innerException) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidException"/> class.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <param name="innerException">The inner exception.</param>
    /// <param name="args">The args.</param>
    public FakturoidException(string format, Exception innerException, params object[] args)
        : base(string.Format(format, args), innerException) { }

    #endregion

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidException"/> class from an unsuccessful response.
    /// </summary>
    /// <param name="statusCode">The status code of the response.</param>
    /// <param name="responseHeaders">A copy of the response and content headers, keyed case-insensitively; null for none.</param>
    /// <param name="responseBody">The response body, already read; may be null.</param>
    internal FakturoidException(HttpStatusCode statusCode, IReadOnlyDictionary<string, IReadOnlyList<string>> responseHeaders, string responseBody)
        : base(string.Format(CultureInfo.InvariantCulture, "API returned HTTP error {0} {1}", (int)statusCode, Enum.GetName(typeof(HttpStatusCode), statusCode))) {

        this.StatusCode = statusCode;
        if (responseHeaders != null) this.ResponseHeaders = responseHeaders;
        this.Populate(responseBody);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidException"/> class for a response that cannot be used, without its headers and body.
    /// </summary>
    /// <param name="statusCode">The status code of the response.</param>
    /// <param name="message">The message; it must not contain anything from the response.</param>
    internal FakturoidException(HttpStatusCode statusCode, string message)
        : base(message) {

        this.StatusCode = statusCode;
        this.Populate(null);
    }

    /// <summary>
    /// Creates the exception for an unsuccessful response.
    /// </summary>
    /// <param name="statusCode">The status code of the response.</param>
    /// <param name="responseHeaders">A copy of the response and content headers, keyed case-insensitively.</param>
    /// <param name="responseBody">The response body, already read; may be null.</param>
    /// <param name="tokenEndpoint">True for a response of the token endpoint, where the error code <c>invalid_grant</c> gives <see cref="FakturoidInvalidGrantException"/>.</param>
    /// <param name="now">The current time, for a Retry-After date.</param>
    /// <param name="sentSecrets">The secrets the library sent with the request (client secret, refresh token, authorization code), for an OAuth endpoint (also when all are blank); null for any other endpoint.</param>
    /// <returns>A <see cref="FakturoidRateLimitException"/> for HTTP 429, a <see cref="FakturoidInvalidGrantException"/> for a rejected grant, otherwise a <see cref="FakturoidException"/>.</returns>
    internal static FakturoidException Create(HttpStatusCode statusCode, IReadOnlyDictionary<string, IReadOnlyList<string>> responseHeaders, string responseBody, bool tokenEndpoint, DateTimeOffset now, IReadOnlyList<string> sentSecrets = null) {
        FakturoidException result;
        if ((int)statusCode == 429) {
            result = new FakturoidRateLimitException(statusCode, responseHeaders, responseBody, now);
        } else {
            var exception = new FakturoidException(statusCode, responseHeaders, responseBody);
            result = tokenEndpoint && string.Equals(exception.ErrorCode, "invalid_grant", StringComparison.Ordinal)
                ? new FakturoidInvalidGrantException(statusCode, responseHeaders, responseBody)
                : exception;
        }
        result.Mask(sentSecrets);
        return result;
    }

    internal const string Masked = "***";

    private static readonly System.Text.RegularExpressions.Regex SafeErrorCode = new System.Text.RegularExpressions.Regex("^[A-Za-z0-9_.-]{1,64}\\z", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    /// <summary>
    /// Applies the rule for an error answer of an OAuth endpoint: the body and the errors are dropped, the code and the description are kept only when they hold none of the secrets the library sent.
    /// </summary>
    /// <param name="secrets">The secrets the library sent; null, empty and white-space values are ignored.</param>
    private void Mask(IReadOnlyList<string> secrets) {
        if (secrets == null) return;
        var list = new List<string>(secrets.Count);
        foreach (var secret in secrets) if (!string.IsNullOrWhiteSpace(secret)) list.Add(secret);

        this.ResponseBody = null;
        this.Errors = new List<KeyValuePair<string, string>>();

        if (this.ErrorCode != null && (!SafeErrorCode.IsMatch(this.ErrorCode) || HoldsSecret(this.ErrorCode, list))) this.ErrorCode = null;

        if (!string.IsNullOrEmpty(this.ErrorDescription)) {
            var description = this.ErrorDescription;
            list.Sort((x, y) => y.Length.CompareTo(x.Length)); // The longest first, so a secret that contains another one is masked whole
            foreach (var secret in list) description = description.Replace(secret, Masked);
            this.ErrorDescription = HoldsSecret(description, list) ? Masked : description;
        }

        if (this.ResponseHeaders is Dictionary<string, IReadOnlyList<string>> headers) {
            foreach (var name in new List<string>(headers.Keys)) {
                if (HoldsSecret(name, list)) { headers.Remove(name); continue; }
                var values = headers[name];
                var cleaned = new List<string>(values.Count);
                foreach (var value in values) cleaned.Add(HoldsSecret(value, list) ? Masked : value);
                headers[name] = cleaned;
            }
        }
    }

    /// <summary>
    /// True when a sent secret occurs in the text as it is or after percent-decoding (<see cref="Uri.UnescapeDataString(string)"/>, any hex case). Nothing else is looked for: no JSON, no base64 of a secret alone, no double encoding. Any failure counts as a secret held.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="sentSecrets">The secrets the library sent, no empty or white-space value.</param>
    internal static bool HoldsSecret(string text, IReadOnlyList<string> sentSecrets) {
        if (string.IsNullOrEmpty(text) || sentSecrets == null || sentSecrets.Count == 0) return false;
#pragma warning disable CA1031 // Do not catch general exception types
        try {
            var unescaped = Uri.UnescapeDataString(text);
            foreach (var secret in sentSecrets) {
                if (string.IsNullOrWhiteSpace(secret)) continue;
                if (text.Contains(secret) || unescaped.Contains(secret)) return true;
            }
            return false;
        } catch (Exception) {
            return true;
        }
#pragma warning restore CA1031 // Do not catch general exception types
    }

    /// <summary>
    /// Gets the HTTP status code of the response.
    /// </summary>
    /// <value>
    /// The status code, or null when the exception was not built from a response.
    /// </value>
    public HttpStatusCode? StatusCode { get; }

    /// <summary>
    /// Gets or sets whether this is a 200 answer of the token endpoint without a usable token; the observer classifies it as <c>unusable_token</c>.
    /// </summary>
    internal bool UnusableToken { get; set; }

    /// <summary>
    /// Gets a copy of the response and content headers, keyed case-insensitively.
    /// For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) a value that holds a secret the library sent, as it is or percent-encoded, is replaced whole with <c>***</c>, and a header whose name holds one is left out. See <see cref="ResponseBody"/>.
    /// </summary>
    /// <value>
    /// The headers; empty when the exception was not built from a response. Never null.
    /// </value>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> ResponseHeaders { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the HTTP response body as string. It is the server's text: it can repeat values you sent.
    /// For an error answer of an OAuth endpoint (token request, authorization-code exchange, revoke) this property is always null, because the raw answer can repeat what the library sent (client secret, refresh token, authorization code). <see cref="ErrorCode"/> and <see cref="ErrorDescription"/> stay for diagnostics.
    /// For every other endpoint it is the raw body.
    /// </summary>
    /// <value>
    /// The response body as string; null for an error answer of an OAuth endpoint.
    /// </value>
    public string ResponseBody { get; private set; }

    /// <summary>
    /// Gets the errors returned by Fakturoid API.
    /// </summary>
    /// <value>
    /// The list of errors returned by Fakturoid API, one entry per attribute and message. Never null. Empty for an error answer of an OAuth endpoint, as for <see cref="ResponseBody"/>.
    /// </value>
    public IEnumerable<KeyValuePair<string, string>> Errors { get; private set; } = new List<KeyValuePair<string, string>>();

    /// <summary>
    /// Gets the error code from an <c>{ "error": ..., "error_description": ... }</c> response body, e.g. <c>document_locked</c>.
    /// </summary>
    /// <value>
    /// The error code, or null when the body has no such attribute. For an error answer of an OAuth endpoint it is kept only when it has 1 to 64 letters, digits, underscores, dots or hyphens and holds no secret the library sent; otherwise it is null.
    /// </value>
    public string ErrorCode { get; private set; }

    /// <summary>
    /// Gets the error description from an <c>{ "error": ..., "error_description": ... }</c> response body.
    /// </summary>
    /// <value>
    /// The error description, or null when the body has no such attribute. For an error answer of an OAuth endpoint every occurrence of a secret the library sent is replaced with <c>***</c>; when the text still holds a secret after percent-decoding, the whole value is <c>***</c>.
    /// </value>
    public string ErrorDescription { get; private set; }

    /// <summary>
    /// Gets a message that describes the current exception, including the error description returned by the API when there is one.
    /// </summary>
    /// <value>
    /// The error message.
    /// </value>
    public override string Message => this.ErrorDescription == null ? base.Message : base.Message + ": " + this.ErrorDescription;

    /// <summary>
    /// Populates the exception properties from the response body.
    /// </summary>
    /// <param name="body">The response body; may be null or empty.</param>
    private void Populate(string body) {
        this.ResponseBody = body;
        var errors = new List<KeyValuePair<string, string>>();
        this.Errors = errors;
        if (string.IsNullOrWhiteSpace(body)) return;

        try {
            using var document = JsonDocument.Parse(body);
            if (document.RootElement.ValueKind != JsonValueKind.Object) return;

            foreach (var member in document.RootElement.EnumerateObject()) {
                if (member.NameEquals("errors") && member.Value.ValueKind == JsonValueKind.Object) {
                    foreach (var attribute in member.Value.EnumerateObject()) {
                        if (attribute.Value.ValueKind == JsonValueKind.Array) {
                            foreach (var item in attribute.Value.EnumerateArray()) {
                                errors.Add(new KeyValuePair<string, string>(attribute.Name, ElementToString(item)));
                            }
                        } else {
                            errors.Add(new KeyValuePair<string, string>(attribute.Name, ElementToString(attribute.Value)));
                        }
                    }
                } else if (member.NameEquals("error") && member.Value.ValueKind == JsonValueKind.String) {
                    this.ErrorCode = member.Value.GetString();
                } else if (member.NameEquals("error_description") && member.Value.ValueKind == JsonValueKind.String) {
                    this.ErrorDescription = member.Value.GetString();
                }
            }
#pragma warning disable CA1031 // Do not catch general exception types
        } catch (Exception ex) {
            // Deserialization failed
            if (this.StatusCode == (HttpStatusCode)422) {
                errors.Add(new KeyValuePair<string, string>("json_parse_on_client_failed", "Error while parsing received body: " + ex.Message));
            }
        }
#pragma warning restore CA1031 // Do not catch general exception types
    }

    private static string ElementToString(JsonElement element) => element.ValueKind == JsonValueKind.String ? element.GetString() : element.GetRawText();

}
