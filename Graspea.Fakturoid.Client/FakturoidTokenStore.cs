using System.Runtime.ExceptionServices;

namespace Graspea.Fakturoid.Client;

/// <summary>
/// The outcome of getting an access token for one attempt: a token, a failure of the token request (an error status, no response or the attempt timeout),
/// or, between a leader and its waiters only, <see cref="Abandoned"/>.
/// </summary>
internal sealed class FakturoidTokenResult {
    internal static readonly FakturoidTokenResult Abandoned = new(null, null, false);

    private FakturoidTokenResult(FakturoidCachedAccessToken token, Exception failure, bool keepCopy, string rotatedRefreshToken = null) {
        this.Token = token;
        this.RotatedRefreshToken = rotatedRefreshToken;
        this.Failure = failure;
        this.FailureInfo = failure == null ? null : ExceptionDispatchInfo.Capture(failure);
        this.KeepCopy = keepCopy;
    }

    internal FakturoidTokenResult(FakturoidCachedAccessToken token, bool keepCopy = true, string rotatedRefreshToken = null) : this(token, null, keepCopy, rotatedRefreshToken) { }

    internal FakturoidTokenResult(Exception failure) : this(null, failure, false) { }

    internal FakturoidCachedAccessToken Token { get; }

    /// <summary>
    /// Gets the refresh token a refresh_token grant answered with when it is not blank and differs from the one sent; only between the token request and its leader.
    /// The store takes it out before the result is shared, so the callers that wait never see it.
    /// </summary>
    internal string RotatedRefreshToken { get; }

    internal Exception Failure { get; }

    /// <summary>
    /// Gets the failure captured once, so that every caller that waited for it throws it with its original stack trace and adds only its own frames.
    /// </summary>
    internal ExceptionDispatchInfo FailureInfo { get; }

    /// <summary>
    /// Whether the store keeps the token: always without a cache; with a cache only after one of its calls threw, as the fail-open copy.
    /// </summary>
    internal bool KeepCopy { get; }
}

/// <summary>
/// The access tokens of the process, one entry per credential key, never per account, context or client. Without a supplied cache the entries hold the tokens;
/// with one they hold only the token request in flight, the refused token and, after a cache call threw, a fail-open copy that is read after the cache, never before it.
/// One token request at a time per key: the first caller leads it and the others wait for its result.
/// </summary>
internal static class FakturoidTokenStore {
    private static readonly TimeSpan RefreshMargin = TimeSpan.FromMinutes(5);
    private static readonly object Gate = new();
    private static readonly Dictionary<string, Entry> Entries = new(StringComparer.Ordinal);

    /// <summary>
    /// Gets a token for one attempt: from the cache, else from the store, else from the token request in flight for the key, else from a new one this caller leads.
    /// </summary>
    /// <param name="pipeline">The pipeline of the caller, for its settings and its token request.</param>
    /// <param name="key">The credential key.</param>
    /// <param name="secret">The client secret the key was computed from.</param>
    /// <param name="refused">The access token the API refused in this operation, never accepted again; or null.</param>
    /// <param name="client">The client of the operation.</param>
    /// <param name="operation">The operation token.</param>
    /// <returns>The token, or the failure of the token request.</returns>
    internal static async Task<FakturoidTokenResult> AcquireAsync(FakturoidPipeline pipeline, string key, string secret, string refused, HttpClient client, CancellationToken operation) {
        var options = pipeline.Options;
        while (true) {
            operation.ThrowIfCancellationRequested();
            var cached = options.AccessTokenCache == null ? null : (await CacheGetAsync(options.AccessTokenCache, key, options.Observer, operation).ConfigureAwait(false)).Token;
            Entry entry;
            TaskCompletionSource<FakturoidTokenResult> lead = null;
            Task<FakturoidTokenResult> flight;
            lock (Gate) {
                var now = options.UtcNow();
                Entries.TryGetValue(key, out entry);
                if (IsUsable(cached, now) && !IsRefused(cached, entry, refused)) return new FakturoidTokenResult(cached);
                // The copy of a context without a cache is the token; a context with one reads only the fail-open copy
                if (entry != null && (options.AccessTokenCache == null || entry.FailOpenCopy) && IsUsable(entry.Token, now) && !IsRefused(entry.Token, entry, refused)) return new FakturoidTokenResult(entry.Token);
                if (entry == null) entry = Add(key, now);
                if (entry.Flight == null) {
                    lead = new TaskCompletionSource<FakturoidTokenResult>(TaskCreationOptions.RunContinuationsAsynchronously);
                    entry.Flight = lead.Task;
                }
                flight = entry.Flight;
            }

            if (lead != null) return await LeadAsync(pipeline, key, secret, refused, client, entry, lead, operation).ConfigureAwait(false);

            // A waiter: its own cancellation or deadline ends only its own wait; when the leader gave up, one of the waiters leads the next request.
            var result = await FakturoidPipeline.WithCancellation(flight, operation).ConfigureAwait(false);
            if (result != FakturoidTokenResult.Abandoned) return result;
        }
    }

    /// <summary>
    /// Marks the token the API refused, so that no caller of the process takes it again, forgets it, and removes it from the cache while the entry still holds it.
    /// </summary>
    internal static async Task InvalidateAsync(FakturoidPipeline pipeline, string key, string accessToken, CancellationToken operation) {
        var options = pipeline.Options;
        lock (Gate) {
            if (!Entries.TryGetValue(key, out var entry)) entry = Add(key, options.UtcNow());
            entry.Refused = accessToken;
            if (entry.Token != null && entry.Token.AccessToken == accessToken) entry.Token = null;
        }
        if (options.AccessTokenCache != null) await CacheRemoveAsync(options.AccessTokenCache, key, accessToken, options.Observer, operation).ConfigureAwait(false);
    }

    /// <summary>
    /// Forgets the token of the key, in the store and in the cache; after the refresh token was revoked.
    /// </summary>
    internal static async Task ForgetAsync(FakturoidPipeline pipeline, string key, CancellationToken cancellationToken) {
        var cache = pipeline.Options.AccessTokenCache;
        var observer = pipeline.Options.Observer;
        lock (Gate) {
            if (Entries.TryGetValue(key, out var entry)) entry.Token = null;
        }
        if (cache == null) return;
        var cached = (await CacheGetAsync(cache, key, observer, cancellationToken).ConfigureAwait(false)).Token;
        if (cached?.AccessToken != null) await CacheRemoveAsync(cache, key, cached.AccessToken, observer, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<FakturoidTokenResult> LeadAsync(FakturoidPipeline pipeline, string key, string secret, string refused, HttpClient client, Entry entry, TaskCompletionSource<FakturoidTokenResult> lead, CancellationToken operation) {
        var rotated = new string[1];
        var result = await LeadRequestAsync(pipeline, key, secret, refused, client, entry, lead, rotated, operation).ConfigureAwait(false);

        // The access token is published and the flight is released: the waiters never wait for the function, and a function that calls the library cannot deadlock.
        // When the leader was cancelled before this point, the function is not called and the refresh token is lost.
        var handler = pipeline.Options.OnRefreshTokenRotated;
        if (rotated[0] != null && handler != null && result.Token != null) {
            await HandOverAsync(handler, new FakturoidRefreshTokenRotation(pipeline.Options.RefreshToken, rotated[0]), operation).ConfigureAwait(false);
            operation.ThrowIfCancellationRequested(); // A cancel during a function that completed at once still ends the call; without a hand-over the behaviour is the one of 3.4
        }
        return result;
    }

    // The function runs on the token of the operation; a cancel or the operation time during it ends the call as usual, and its result is then not awaited.
    // Its failure ends only this call (the wrapper is not retried), and the access token stays in use.
#pragma warning disable CA1031 // Do not catch general exception types
    private static async Task HandOverAsync(Func<FakturoidRefreshTokenRotation, CancellationToken, Task> handler, FakturoidRefreshTokenRotation rotation, CancellationToken operation) {
        try {
            var task = handler(rotation, operation);
            if (task != null) await FakturoidPipeline.WithCancellation(Completed(task), operation).ConfigureAwait(false);
        } catch (Exception ex) when (!operation.IsCancellationRequested) {
            throw new FakturoidRefreshTokenHandoverException(ex);
        }
    }
#pragma warning restore CA1031 // Do not catch general exception types

    private static async Task<bool> Completed(Task task) {
        await task.ConfigureAwait(false);
        return true;
    }

    private static async Task<FakturoidTokenResult> LeadRequestAsync(FakturoidPipeline pipeline, string key, string secret, string refused, HttpClient client, Entry entry, TaskCompletionSource<FakturoidTokenResult> lead, string[] rotated, CancellationToken operation) {
        var options = pipeline.Options;
        var cache = options.AccessTokenCache;
        var result = FakturoidTokenResult.Abandoned;
        var requested = false;
        try {
            var cacheFailed = false;
            if (cache != null) {
                // Another process, or a request that ended a moment ago, may have stored a token.
                var (cached, failed) = await CacheGetAsync(cache, key, options.Observer, operation).ConfigureAwait(false);
                cacheFailed = failed;
                if (IsUsable(cached, options.UtcNow()) && !IsRefused(cached, entry, refused)) {
                    FakturoidEventSource.Log.TokenAcquired(Flow(options), "cache", (long)(cached.ExpiresAt - options.UtcNow()).TotalSeconds);
                    return result = new FakturoidTokenResult(cached, keepCopy: false);
                }
            }

            result = await pipeline.RequestAccessTokenAsync(client, secret, operation).ConfigureAwait(false);
            requested = true;
            if (result.RotatedRefreshToken != null) {
                rotated[0] = result.RotatedRefreshToken;
                result = new FakturoidTokenResult(result.Token, result.KeepCopy);
            }
            if (result.Token == null || cache == null) return result;

            // Set before the cache is written, so that a token obtained is published even when the leader is cancelled now.
            var copy = result.Token;
            var setFailed = !await CacheSetAsync(cache, key, new FakturoidCachedAccessToken { AccessToken = copy.AccessToken, TokenType = copy.TokenType, ExpiresAt = copy.ExpiresAt }, options.Observer, operation).ConfigureAwait(false);
            return result = new FakturoidTokenResult(copy, keepCopy: cacheFailed || setFailed);
        } finally {
            lock (Gate) {
                entry.Flight = null;
                if (result.Token != null) {
                    if (result.KeepCopy) {
                        entry.Token = result.Token;
                        entry.FailOpenCopy = cache != null;
                    } else if (entry.FailOpenCopy) {
                        entry.Token = null;
                        entry.FailOpenCopy = false;
                    }

                    // The endpoint issued the marked token again: it is valid, and later calls may take it
                    if (requested && result.Token.AccessToken == entry.Refused) entry.Refused = null;
                }
            }
            lead.SetResult(result);
        }
    }

    internal static string Flow(FakturoidContextOptions options) => string.IsNullOrEmpty(options.RefreshToken) ? "cc" : "rt";

    private static bool IsUsable(FakturoidCachedAccessToken token, DateTimeOffset now) => token != null && !string.IsNullOrEmpty(token.AccessToken) && !string.IsNullOrEmpty(token.TokenType) && token.ExpiresAt - now > RefreshMargin; // A difference, so that an entry with any ExpiresAt is safe

    private static bool IsRefused(FakturoidCachedAccessToken token, Entry entry, string refused) => token.AccessToken == refused || token.AccessToken == entry?.Refused;

    // Called under the gate. Before a new entry is added, idle entries without a usable token go, refused markers included.
    private static Entry Add(string key, DateTimeOffset now) {
        foreach (var idle in Entries.Where(e => e.Value.Flight == null && !IsUsable(e.Value.Token, now)).Select(e => e.Key).ToList()) Entries.Remove(idle);
        var entry = new Entry();
        Entries.Add(key, entry);
        return entry;
    }

    // The cache fails open: an exception of the implementation is a miss on read and is ignored on write and remove, unless the operation token is cancelled; then it ends the call.
#pragma warning disable CA1031 // Do not catch general exception types
    private static async Task<(FakturoidCachedAccessToken Token, bool Failed)> CacheGetAsync(IFakturoidAccessTokenCache cache, string key, FakturoidObserver observer, CancellationToken cancellationToken) {
        try {
            return (await cache.GetAsync(key, cancellationToken).ConfigureAwait(false), false);
        } catch (Exception ex) when (!cancellationToken.IsCancellationRequested) {
            FakturoidEventSource.Log.TokenCacheFailed("get", ex.GetType().Name);
            Observe(observer, "get", ex);
            return (null, true);
        }
    }

    private static async Task<bool> CacheSetAsync(IFakturoidAccessTokenCache cache, string key, FakturoidCachedAccessToken token, FakturoidObserver observer, CancellationToken cancellationToken) {
        try {
            await cache.SetAsync(key, token, cancellationToken).ConfigureAwait(false);
            return true;
        } catch (Exception ex) when (!cancellationToken.IsCancellationRequested) {
            FakturoidEventSource.Log.TokenCacheFailed("set", ex.GetType().Name);
            Observe(observer, "set", ex);
            return false;
        }
    }

    private static async Task CacheRemoveAsync(IFakturoidAccessTokenCache cache, string key, string accessToken, FakturoidObserver observer, CancellationToken cancellationToken) {
        try {
            await cache.RemoveAsync(key, accessToken, cancellationToken).ConfigureAwait(false);
        } catch (Exception ex) when (!cancellationToken.IsCancellationRequested) {
            FakturoidEventSource.Log.TokenCacheFailed("remove", ex.GetType().Name);
            Observe(observer, "remove", ex);
        }
    }
#pragma warning restore CA1031 // Do not catch general exception types

    private static void Observe(FakturoidObserver observer, string operation, Exception failure) {
        if (observer != null) FakturoidObserverGuard.TokenCacheFailed(observer, new FakturoidTokenCacheFailure(operation, failure.GetType().FullName));
    }

    /// <summary>
    /// The state of one credential key; changed under the gate only.
    /// </summary>
    private sealed class Entry {
        internal FakturoidCachedAccessToken Token;
        internal string Refused;
        internal bool FailOpenCopy; // The Token is a fail-open copy kept for contexts with a cache
        internal Task<FakturoidTokenResult> Flight;
    }
}
