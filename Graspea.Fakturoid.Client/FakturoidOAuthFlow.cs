namespace Graspea.Fakturoid.Client;

/// <summary>
/// The OAuth 2 flow of <see cref="FakturoidContextOptions.OAuthFlow"/>.
/// </summary>
public enum FakturoidOAuthFlow {
    /// <summary>
    /// Chosen from <see cref="FakturoidContextOptions.RefreshToken"/>: a refresh token selects the Authorization Code Flow, none (null or empty) the Client Credentials Flow.
    /// This is the behaviour of earlier versions.
    /// </summary>
    Automatic = 0,

    /// <summary>
    /// The Client Credentials Flow. A refresh token is an error.
    /// </summary>
    ClientCredentials = 1,

    /// <summary>
    /// The Authorization Code Flow. A missing refresh token is an error, except for <see cref="FakturoidContext.ExchangeAuthorizationCodeAsync"/>, which obtains one.
    /// </summary>
    AuthorizationCode = 2,
}
