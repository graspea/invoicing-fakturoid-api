using System.Runtime.Serialization;
using System.Text.Json;

namespace Altairis.Fakturoid.Client;

/// <summary>
/// The exception representing error returned by Fakturoid API.
/// </summary>
[Serializable]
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
    /// Initializes a new instance of the <see cref="FakturoidException"/> class.
    /// </summary>
    /// <param name="response">The HTTP response to get exception information from.</param>
    public FakturoidException(HttpResponseMessage response)
        : base(string.Format("API returned HTTP error {0} {1}",
            (int)response.StatusCode,
            Enum.GetName(typeof(System.Net.HttpStatusCode), response.StatusCode))) {

        this.Response = response;
        this.Populate(response.Content == null ? null : response.Content.ReadAsStringAsync().Result);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidException"/> class from an already read response body.
    /// </summary>
    /// <param name="response">The HTTP response to get exception information from.</param>
    /// <param name="responseBody">The response body, already read; may be null.</param>
    internal FakturoidException(HttpResponseMessage response, string responseBody)
        : base(string.Format("API returned HTTP error {0} {1}",
            (int)response.StatusCode,
            Enum.GetName(typeof(System.Net.HttpStatusCode), response.StatusCode))) {

        this.Response = response;
        this.Populate(responseBody);
    }

    /// <summary>
    /// Creates the exception for an unsuccessful response, reading its body asynchronously.
    /// </summary>
    /// <param name="response">The unsuccessful HTTP response.</param>
    /// <returns>A <see cref="FakturoidRateLimitException"/> for HTTP 429, otherwise a <see cref="FakturoidException"/>.</returns>
    internal static async Task<FakturoidException> CreateAsync(HttpResponseMessage response) {
        var body = response.Content == null ? null : await response.Content.ReadAsStringAsync();
        return (int)response.StatusCode == 429 ? new FakturoidRateLimitException(response, body) : new FakturoidException(response, body);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidException"/> class.
    /// </summary>
    /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
    /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
    protected FakturoidException(SerializationInfo info, StreamingContext context)
        : base(info, context) {

        this.Response = (HttpResponseMessage)info.GetValue("Response", typeof(HttpResponseMessage));
        this.Populate(this.Response?.Content == null ? null : this.Response.Content.ReadAsStringAsync().Result);
    }

    /// <summary>
    /// Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception.
    /// </summary>
    /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
    /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
    /// <PermissionSet>
    ///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Read="*AllFiles*" PathDiscovery="*AllFiles*" />
    ///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="SerializationFormatter" />
    /// </PermissionSet>
    public override void GetObjectData(SerializationInfo info, StreamingContext context) {
        base.GetObjectData(info, context);

        info.AddValue("Response", this.Response);
    }

    /// <summary>
    /// Gets or sets the related HTTP response object.
    /// </summary>
    /// <value>
    /// The HTTP response.
    /// </value>
    public HttpResponseMessage Response { get; private set; }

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
    public IEnumerable<KeyValuePair<string, string>> Errors { get; private set; }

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
            if (this.Response != null && (int)this.Response.StatusCode == 422) {
                errors.Add(new KeyValuePair<string, string>("json_parse_on_client_failed", "Error while parsing received body: " + ex.Message));
            }
        }
#pragma warning restore CA1031 // Do not catch general exception types
    }

    private static string ElementToString(JsonElement element) => element.ValueKind == JsonValueKind.String ? element.GetString() : element.GetRawText();

}
