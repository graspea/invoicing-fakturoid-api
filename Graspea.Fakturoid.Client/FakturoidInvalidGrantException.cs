namespace Graspea.Fakturoid.Client;

/// <summary>
/// Thrown when the OAuth token endpoint answers <c>invalid_grant</c>. The library does not retry it.
/// Fakturoid does not document which situations produce it.
/// </summary>
public class FakturoidInvalidGrantException : FakturoidException {

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidInvalidGrantException"/> class.
    /// </summary>
    /// <param name="statusCode">The status code of the response.</param>
    /// <param name="responseHeaders">A copy of the response and content headers, keyed case-insensitively; null for none.</param>
    /// <param name="responseBody">The response body, already read; may be null.</param>
    internal FakturoidInvalidGrantException(System.Net.HttpStatusCode statusCode, IReadOnlyDictionary<string, IReadOnlyList<string>> responseHeaders, string responseBody)
        : base(statusCode, responseHeaders, responseBody) { }

}
