namespace Altairis.Fakturoid.Client;

/// <summary>
/// Thrown when the OAuth token endpoint rejects the grant with the error code <c>invalid_grant</c>: the refresh token was revoked or is not valid, or the authorization code expired or was already used.
/// The connection cannot recover by retrying; the user has to authorize the application again.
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
