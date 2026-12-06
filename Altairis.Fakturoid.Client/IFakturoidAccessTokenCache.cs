namespace Altairis.Fakturoid.Client;

/// <summary>
/// Stores OAuth access tokens outside a <see cref="FakturoidContext"/>, so that contexts and processes share them instead of each requesting its own.
/// Implement it over your store (memory, a database, Redis, or memory in front of one of them) and set it as <see cref="FakturoidContextOptions.AccessTokenCache"/>.
/// Implementations must be safe for concurrent calls.
/// </summary>
/// <remarks>
/// <see cref="GetAsync"/> runs before every attempt, and the library keeps no token of its own in front of it; keep a memory layer in front of a store across the network.
/// The keys are opaque and contain no secret in clear. The values are bearer tokens: protect the store accordingly.
/// The cache is an optimization: when a method throws, the library works as without a cache, unless the cancellation token it passed is cancelled; then the exception ends the call.
/// Failures are reported on the event source <c>Graspea-Fakturoid-Client</c> by their type only; log the details in your implementation.
/// </remarks>
public interface IFakturoidAccessTokenCache {

    /// <summary>
    /// Gets the token stored under the key.
    /// </summary>
    /// <param name="key">The cache key.</param>
    /// <param name="cancellationToken">The cancellation token of the caller's operation.</param>
    /// <returns>The stored token, or null when there is none.</returns>
    Task<FakturoidCachedAccessToken> GetAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores the token under the key, replacing any previous one. Keep it no longer than until <see cref="FakturoidCachedAccessToken.ExpiresAt"/>.
    /// </summary>
    /// <param name="key">The cache key.</param>
    /// <param name="token">The token to store.</param>
    /// <param name="cancellationToken">The cancellation token of the caller's operation.</param>
    /// <returns>A task that completes when the token is stored.</returns>
    Task SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the entry under the key, but only while it still holds the given access token, so that a newer token stored by another context or process stays.
    /// Called after the API refuses the token (HTTP 401) and after the refresh token is revoked.
    /// </summary>
    /// <param name="key">The cache key.</param>
    /// <param name="accessToken">The access token to remove.</param>
    /// <param name="cancellationToken">The cancellation token of the caller's operation.</param>
    /// <returns>A task that completes when the token is removed.</returns>
    Task RemoveAsync(string key, string accessToken, CancellationToken cancellationToken = default);

}
