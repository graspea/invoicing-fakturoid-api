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
    /// <returns>A <see cref="FakturoidRateLimitException"/> for HTTP 429, a <see cref="FakturoidInvalidGrantException"/> for a rejected grant, otherwise a <see cref="FakturoidException"/>.</returns>
    internal static FakturoidException Create(HttpStatusCode statusCode, IReadOnlyDictionary<string, IReadOnlyList<string>> responseHeaders, string responseBody, bool tokenEndpoint, DateTimeOffset now) {
        if ((int)statusCode == 429) return new FakturoidRateLimitException(statusCode, responseHeaders, responseBody, now);

        var exception = new FakturoidException(statusCode, responseHeaders, responseBody);
        return tokenEndpoint && string.Equals(exception.ErrorCode, "invalid_grant", StringComparison.Ordinal)
            ? new FakturoidInvalidGrantException(statusCode, responseHeaders, responseBody)
            : exception;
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
    /// </summary>
    /// <value>
    /// The headers; empty when the exception was not built from a response. Never null.
    /// </value>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> ResponseHeaders { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the HTTP response body as string.
    /// </summary>
    /// <value>
    /// The response body as string.
    /// </value>
    public string ResponseBody { get; private set; }

    /// <summary>
    /// Gets the errors returned by Fakturoid API.
    /// </summary>
    /// <value>
    /// The list of errors returned by Fakturoid API, one entry per attribute and message. Never null.
    /// </value>
    public IEnumerable<KeyValuePair<string, string>> Errors { get; private set; } = new List<KeyValuePair<string, string>>();

    /// <summary>
    /// Gets the error code from an <c>{ "error": ..., "error_description": ... }</c> response body, e.g. <c>document_locked</c>.
    /// </summary>
    /// <value>
    /// The error code, or null when the body has no such attribute.
    /// </value>
    public string ErrorCode { get; private set; }

    /// <summary>
    /// Gets the error description from an <c>{ "error": ..., "error_description": ... }</c> response body.
    /// </summary>
    /// <value>
    /// The error description, or null when the body has no such attribute.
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
