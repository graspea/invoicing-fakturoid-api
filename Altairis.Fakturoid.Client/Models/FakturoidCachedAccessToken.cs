namespace Altairis.Fakturoid.Client.Models;

/// <summary>
/// Access token as kept in an <see cref="IFakturoidAccessTokenCache"/>. A plain data class: serialize it with any serializer.
/// </summary>
public class FakturoidCachedAccessToken {

    /// <summary>
    /// Gets or sets the access token.
    /// </summary>
    public string AccessToken { get; set; }

    /// <summary>
    /// Gets or sets the type of the token (<c>Bearer</c>).
    /// </summary>
    public string TokenType { get; set; }

    /// <summary>
    /// Gets or sets the time (UTC) when the token expires, as the server reported it. Use it as the absolute expiration of the cache entry;
    /// the library asks for a new token five minutes before it.
    /// </summary>
    public DateTimeOffset ExpiresAt { get; set; }

}
