namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Access token returned by the OAuth 2 token endpoint.
/// </summary>
public class FakturoidAccessToken {

    /// <summary>
    /// Gets or sets the access token.
    /// </summary>
    public string AccessToken { get; set; }

    /// <summary>
    /// Gets or sets the type of the token.
    /// </summary>
    public string TokenType { get; set; }

    /// <summary>
    /// Gets or sets the expiration time in seconds.
    /// </summary>
    public int ExpiresIn { get; set; }

    /// <summary>
    /// Gets or sets the refresh token. Returned only by the authorization-code exchange; refresh does not rotate it.
    /// </summary>
    public string RefreshToken { get; set; }

}
