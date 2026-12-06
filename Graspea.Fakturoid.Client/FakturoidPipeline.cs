using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Graspea.Fakturoid.Client;

/// <summary>
/// Gives the HTTP client for one operation; the lease, when there is one, is disposed when the operation ends.
/// </summary>
/// <param name="lease">The lease to dispose at the end of the operation, or null.</param>
/// <returns>The client.</returns>
internal delegate HttpClient FakturoidTransport(out IDisposable lease);

/// <summary>
/// A successful response, already read and disposed.
/// </summary>
internal readonly struct FakturoidResponse {
    internal FakturoidResponse(HttpStatusCode statusCode, Uri location, string body) {
        this.StatusCode = statusCode;
        this.Location = location;
        this.Body = body;
        this.Token = null;
    }

    internal FakturoidResponse(FakturoidCachedAccessToken token) {
        this.StatusCode = HttpStatusCode.OK;
        this.Location = null;
        this.Body = null;
        this.Token = token;
    }

    internal HttpStatusCode StatusCode { get; }

    internal Uri Location { get; }

    internal string Body { get; }

    /// <summary>
    /// Gets the access token of a call that only gets a token; null for a request.
    /// </summary>
    internal FakturoidCachedAccessToken Token { get; }
}

/// <summary>
/// Sends the requests of one context or one static call. Every attempt builds a new request from the settings: an absolute URI under the base address,
/// and Authorization, Accept and User-Agent on the message, with the access token read right before it. The client it gets is never changed,
/// and no <see cref="HttpResponseMessage"/> leaves it. Timeouts use linked token sources, never HttpClient.Timeout; failed attempts are retried
/// by the rules of <see cref="FakturoidContextOptions.MaxRetries"/>, and an HTTP 401 is resent once with a new access token.
/// </summary>
internal sealed class FakturoidPipeline {
    internal const string TokenPath = "oauth/token";
    internal const string RevokePath = "oauth/revoke";
    internal const string UnusableTokenMessage = "The token endpoint returned a response without a usable access token.";
    private const string GrantClientCredentials = "client_credentials";
    private const string GrantRefreshToken = "refresh_token";
    private const int BufferSize = 81920;
    private const int MaxErrorBodyLength = 1024 * 1024;

    private readonly FakturoidTransport transport;
    private readonly bool suppliedClient; // The client is the caller's, so an unexplained cancellation is its Timeout
    private readonly Uri requestBase; // The account for a context, the API root for a static call
    private readonly Uri tokenUri;
    private Credential credential; // Replaced as a whole when the client secret changes
    private volatile FakturoidRateLimit rateLimit;

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidPipeline"/> class.
    /// </summary>
    /// <param name="options">The checked settings (<see cref="FakturoidContextOptions.Validate"/>); without an account name, relative URIs start at the API root.</param>
    /// <param name="transport">The transport.</param>
    /// <param name="suppliedClient">True when the clients come from the caller (an HttpClient or a factory), false for the clients the library built, whose Timeout is infinite.</param>
    internal FakturoidPipeline(FakturoidContextOptions options, FakturoidTransport transport, bool suppliedClient) {
        this.Options = options;
        this.transport = transport;
        this.suppliedClient = suppliedClient;
        this.requestBase = options.AccountName == null ? options.BaseAddress : new Uri(options.BaseAddress, "accounts/" + Uri.EscapeDataString(options.AccountName) + "/");
        this.tokenUri = new Uri(options.BaseAddress, TokenPath);
    }

    /// <summary>
    /// Gets the checked settings.
    /// </summary>
    internal FakturoidContextOptions Options { get; }

    /// <summary>
    /// Gets the rate-limit state of the most recent response that carried it; last writer wins.
    /// </summary>
    internal FakturoidRateLimit RateLimit => this.rateLimit;

    /// <summary>
    /// A transport that always gives the same client and has no lease.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <returns>The transport.</returns>
    internal static FakturoidTransport Fixed(HttpClient client) => (out IDisposable lease) => {
        lease = null;
        return client;
    };

    /// <summary>
    /// Sends an API request with the access token and returns the successful response, its body buffered.
    /// </summary>
    /// <param name="method">The HTTP method.</param>
    /// <param name="uri">The URI, relative to the account (to the API root for a static call), or absolute under the base address.</param>
    /// <param name="json">The JSON body: null sends no content, an empty string empty content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The successful response.</returns>
    /// <exception cref="ArgumentException">The URI is outside the base address.</exception>
    /// <exception cref="FakturoidException">The server rejected the request or the token request.</exception>
    /// <exception cref="TimeoutException">The request ran out of time.</exception>
    internal Task<FakturoidResponse> SendAsync(HttpMethod method, string uri, string json, CancellationToken cancellationToken)
        => this.RunAsync(method, this.Resolve(uri), json, bearer: true, destination: null, cancellationToken);

    /// <summary>
    /// Sends an API request like <see cref="SendAsync(HttpMethod, string, string, CancellationToken)"/> and reads the result inside the operation,
    /// so that an observer sees a failure of the reading as the failure of the operation. A caller without an observer sends and reads in its own frame instead
    /// (<see cref="FakturoidContextOptions.Observer"/> is null): that path has the shape, and the allocations, it had before the observer existed.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="method">The HTTP method.</param>
    /// <param name="uri">The URI, as for <see cref="SendAsync(HttpMethod, string, string, CancellationToken)"/>.</param>
    /// <param name="json">The JSON body, as for <see cref="SendAsync(HttpMethod, string, string, CancellationToken)"/>.</param>
    /// <param name="read">Reads the successful response.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What <paramref name="read"/> returns.</returns>
    /// <exception cref="ArgumentException">The URI is outside the base address.</exception>
    /// <exception cref="FakturoidException">The server rejected the request or the token request.</exception>
    /// <exception cref="TimeoutException">The request ran out of time.</exception>
    internal async Task<T> SendAsync<T>(HttpMethod method, string uri, string json, Func<FakturoidResponse, T> read, CancellationToken cancellationToken) {
        var target = this.Resolve(uri); // A URI outside the base address is a bug of the caller, not an operation
        cancellationToken.ThrowIfCancellationRequested();
        var scope = this.OpenScope(method, target, tokenOnly: false, cancellationToken);
        try {
            var response = await this.RunCoreAsync(method, target, json, bearer: true, destination: null, cancellationToken, scope).ConfigureAwait(false);
            return read(response);
        } catch (Exception ex) when (scope?.Record(ex) == true) {
            throw; // Never reached: the filter only records
        } finally {
            scope?.End();
        }
    }

    /// <summary>
    /// Downloads binary content with the access token into the destination, without buffering it.
    /// </summary>
    /// <param name="uri">The URI, as for <see cref="SendAsync"/>.</param>
    /// <param name="destination">The stream that receives the content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the content was copied, false when the server answers 204 No Content.</returns>
    internal async Task<bool> DownloadAsync(string uri, Stream destination, CancellationToken cancellationToken) {
        if (destination == null) throw new ArgumentNullException(nameof(destination));
        var response = await this.RunAsync(HttpMethod.Get, this.Resolve(uri), null, bearer: true, destination, cancellationToken).ConfigureAwait(false);
        return response.StatusCode != HttpStatusCode.NoContent;
    }

    /// <summary>
    /// Exchanges an authorization code at the token endpoint with the client credentials (Basic).
    /// </summary>
    /// <param name="body">The body, serialized as JSON.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tokens.</returns>
    /// <exception cref="FakturoidInvalidGrantException">The token endpoint answered <c>invalid_grant</c>.</exception>
    /// <exception cref="FakturoidException">The server rejected the request, or its answer holds no usable token.</exception>
    internal async Task<FakturoidAccessToken> ExchangeAuthorizationCodeAsync(object body, CancellationToken cancellationToken) {
        var json = JsonSerializer.Serialize(body, FakturoidJson.Options);
        cancellationToken.ThrowIfCancellationRequested();
        var scope = this.OpenScope(HttpMethod.Post, this.tokenUri, tokenOnly: false, cancellationToken);
        try {
            var response = await this.RunCoreAsync(HttpMethod.Post, this.tokenUri, json, bearer: false, destination: null, cancellationToken, scope).ConfigureAwait(false);
            var token = ReadToken(response.Body);
            if (token != null) return token;
            var failure = new FakturoidException(response.StatusCode, UnusableTokenMessage) { UnusableToken = true };
            FakturoidEventSource.Log.RequestFailed(HttpMethod.Post.Method, this.EventPath(this.tokenUri), 1, FakturoidEventSource.Reason(failure));
            throw failure;
        } catch (Exception ex) when (scope?.Record(ex) == true) {
            throw; // Never reached: the filter only records
        } finally {
            scope?.End();
        }
    }

    /// <summary>
    /// Revokes the refresh token with the client credentials (Basic), then forgets its access token, in the store and in the cache.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the token is revoked.</returns>
    internal async Task RevokeRefreshTokenAsync(CancellationToken cancellationToken) {
        var json = JsonSerializer.Serialize(new { token = this.Options.RefreshToken }, FakturoidJson.Options);
        var target = new Uri(this.Options.BaseAddress, RevokePath);
        cancellationToken.ThrowIfCancellationRequested();
        var scope = this.OpenScope(HttpMethod.Post, target, tokenOnly: false, cancellationToken);
        try {
            await this.RunCoreAsync(HttpMethod.Post, target, json, bearer: false, destination: null, cancellationToken, scope).ConfigureAwait(false);

            // The server deleted the access token together with the refresh token.
            // It has the time and the cancellation of a call of its own, and ends like one.
            using var operation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            operation.CancelAfter(this.Options.OperationTimeout);
            try {
                await FakturoidTokenStore.ForgetAsync(this, this.GetCredential().Key, operation.Token).ConfigureAwait(false);
            } catch (Exception ex) {
                var stopped = this.Stopped(ex, operation, cancellationToken);
                if (stopped == null) throw;
                scope?.Stopped(stopped);
                throw stopped;
            }
        } catch (Exception ex) when (scope?.Record(ex) == true) {
            throw; // Never reached: the filter only records
        } finally {
            scope?.End();
        }
    }

    /// <summary>
    /// Gets a valid access token, as an API request would before its attempt, with the retries of a read (GET).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access token.</returns>
    internal async ValueTask<FakturoidCachedAccessToken> GetAccessTokenAsync(CancellationToken cancellationToken) {
        var response = await this.RunAsync(HttpMethod.Get, this.tokenUri, null, bearer: true, destination: null, cancellationToken, tokenOnly: true).ConfigureAwait(false);
        return response.Token;
    }

    /// <summary>
    /// Sends one token request for the token store: client credentials (Basic), with an attempt timeout of its own.
    /// </summary>
    /// <param name="client">The client of the operation that leads the request.</param>
    /// <param name="secret">The client secret.</param>
    /// <param name="operation">The operation token of the leader.</param>
    /// <returns>The token, or the failure: an error status, an answer without a usable token, no response, or the attempt timeout.</returns>
    /// <exception cref="Exception">The leader was cancelled or ran out of time, or anything that is not a failure of the request; the request is then abandoned.</exception>
    internal async Task<FakturoidTokenResult> RequestAccessTokenAsync(HttpClient client, string secret, CancellationToken operation) {
        var options = this.Options;
        var refreshToken = options.RefreshToken;
        var flow = FakturoidTokenStore.Flow(options);
        object body = string.IsNullOrEmpty(refreshToken) ? new { grant_type = GrantClientCredentials } : new { grant_type = GrantRefreshToken, refresh_token = refreshToken };
        var log = FakturoidEventSource.Log;
        var tokenPath = this.EventPath(this.tokenUri);
        using var attempt = CancellationTokenSource.CreateLinkedTokenSource(operation);
        HttpResponseMessage response = null;

        // The observer of the leader's pipeline: the waiters of the same token request see none.
        var observer = options.Observer;
        var observed = observer == null ? null : new FakturoidTokenRequest(string.IsNullOrEmpty(refreshToken) ? GrantClientCredentials : GrantRefreshToken);
        var observedState = observer == null ? null : FakturoidObserverGuard.TokenRequestStarting(observer, observed);
        var finished = false; // False at the end means the leader was cancelled or ran out of time: the request is abandoned
        try {
            var tokenJson = JsonSerializer.Serialize(body, FakturoidJson.Options);
            using var request = this.CreateRequest(HttpMethod.Post, this.tokenUri, tokenJson, this.Basic(secret));
            log.RequestStart(request.Method.Method, tokenPath, 1);
            var watch = Stopwatch.StartNew();
            attempt.CancelAfter(options.AttemptTimeout);
            response = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead, attempt.Token).ConfigureAwait(false);
            log.RequestStop(request.Method.Method, tokenPath, 1, (int)response.StatusCode, watch.ElapsedMilliseconds);
            if (observed != null) observed.StatusCode = (int)response.StatusCode;
            var text = await ReadBufferedStringAsync(response.Content).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode) {
                var rejected = FakturoidException.Create(response.StatusCode, CopyHeaders(response), text, tokenEndpoint: true, options.UtcNow(), SentSecrets(tokenJson, secret, this.Basic(secret).Parameter));
                if (observed != null) observed.ErrorType = FakturoidOperationScope.ErrorTypeOf(rejected);
                finished = true;
                return new FakturoidTokenResult(rejected);
            }

            // A successful answer holds tokens: when it cannot be used, nothing of it goes into the exception.
            var token = ReadToken(text);
            if (token == null) {
                var unusable = new FakturoidException(response.StatusCode, UnusableTokenMessage) { UnusableToken = true };
                if (observed != null) observed.ErrorType = FakturoidOperationScope.UnusableToken;
                finished = true;
                return new FakturoidTokenResult(unusable);
            }
            log.TokenAcquired(flow, "endpoint", token.ExpiresIn);
            finished = true;

            // Only a refresh_token grant can rotate; the value never leaves this method except in the result for the leader
            var rotated = !string.IsNullOrEmpty(refreshToken) && !string.IsNullOrWhiteSpace(token.RefreshToken) && !string.Equals(token.RefreshToken, refreshToken, StringComparison.Ordinal) ? token.RefreshToken : null;
            if (observed != null) observed.RefreshTokenRotated = rotated != null;
            return new FakturoidTokenResult(new FakturoidCachedAccessToken { AccessToken = token.AccessToken, TokenType = token.TokenType, ExpiresAt = options.UtcNow().AddSeconds(token.ExpiresIn) }, keepCopy: true, rotatedRefreshToken: rotated);
        } catch (Exception ex) when (!operation.IsCancellationRequested) {
            // An exception the library does not classify is rethrown: it is a failure of the request, not an abandonment, although the store tells its waiters to lead again.
            finished = true;
            var failure = this.Classify(ex, attempt);
            if (observed != null) observed.ErrorType = FakturoidOperationScope.ErrorTypeOf(failure ?? ex);
            if (failure == null) throw;
            return new FakturoidTokenResult(failure);
        } finally {
            response?.Dispose();
            if (observed != null) {
                observed.Abandoned = !finished;
                FakturoidObserverGuard.TokenRequestEnded(observer, observed, observedState);
            }
        }
    }

    /// <summary>
    /// Runs one operation: with an observer in a scope of its own, which is opened after the pre-cancel check and ended on every exit; without one, as it always did.
    /// </summary>
    private Task<FakturoidResponse> RunAsync(HttpMethod method, Uri target, string json, bool bearer, Stream destination, CancellationToken cancellationToken, bool tokenOnly = false)
        => this.Options.Observer == null
            ? this.RunCoreAsync(method, target, json, bearer, destination, cancellationToken, scope: null, tokenOnly)
            : this.RunObservedAsync(method, target, json, bearer, destination, cancellationToken, tokenOnly);

    // The hooks are called here, in an async method of their own: an ambient value they set (Activity.Current) is in effect for the awaits below and gone when this method returns.
    private async Task<FakturoidResponse> RunObservedAsync(HttpMethod method, Uri target, string json, bool bearer, Stream destination, CancellationToken cancellationToken, bool tokenOnly = false) {
        cancellationToken.ThrowIfCancellationRequested();
        var scope = this.OpenScope(method, target, tokenOnly, cancellationToken);
        try {
            return await this.RunCoreAsync(method, target, json, bearer, destination, cancellationToken, scope, tokenOnly).ConfigureAwait(false);
        } catch (Exception ex) when (scope?.Record(ex) == true) {
            throw; // Never reached: the filter only records
        } finally {
            scope?.End();
        }
    }

    // The path of the event source: the operation template (invoices/{id}.json), never the account name or a record ID
    private string EventPath(Uri target) => FakturoidOperationName.Template(target, this.Options.BaseAddress, this.requestBase);

    // The secrets the library sent to the token or the revoke endpoint: the client secret (also as the Basic value) and the code, the token or the refresh token in the JSON body
    private static string[] SentSecrets(string json, string clientSecret, string basicParameter) {
        var secrets = new List<string> { clientSecret, basicParameter };
        if (!string.IsNullOrEmpty(json)) {
            try {
                using var document = JsonDocument.Parse(json);
                if (document.RootElement.ValueKind == JsonValueKind.Object) {
                    foreach (var member in document.RootElement.EnumerateObject()) {
                        if (member.Value.ValueKind == JsonValueKind.String && (member.NameEquals("code") || member.NameEquals("token") || member.NameEquals("refresh_token"))) secrets.Add(member.Value.GetString());
                    }
                }
#pragma warning disable CA1031 // Do not catch general exception types
            } catch (JsonException) {
                // The library built the body: it is JSON
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }
        return secrets.ToArray();
    }

    private FakturoidOperationScope OpenScope(HttpMethod method, Uri target, bool tokenOnly, CancellationToken cancellationToken) {
        var observer = this.Options.Observer;
        if (observer == null) return null;
        var operation = new FakturoidOperation { AccountName = this.Options.AccountName };
        if (tokenOnly) {
            operation.NameFactory = static () => FakturoidOperationName.TokenOnly;
        } else {
            var verb = method.Method;
            var baseAddress = this.Options.BaseAddress;
            var requestBase = this.requestBase;
            operation.Method = verb;
            operation.Event = FakturoidOperationName.Event(target);
            operation.NameFactory = NameFactoryOf(verb, target, baseAddress, requestBase);
        }
        return FakturoidOperationScope.Open(observer, operation, cancellationToken);
    }

    // A method of its own, so the closure exists only on the observed path
    private static Func<string> NameFactoryOf(string verb, Uri target, Uri baseAddress, Uri requestBase) => () => FakturoidOperationName.Create(verb, target, baseAddress, requestBase);

    private async Task<FakturoidResponse> RunCoreAsync(HttpMethod method, Uri target, string json, bool bearer, Stream destination, CancellationToken cancellationToken, FakturoidOperationScope scope = null, bool tokenOnly = false) {
        cancellationToken.ThrowIfCancellationRequested();
        var options = this.Options;
        var log = FakturoidEventSource.Log;
        var path = this.EventPath(target);
        var tokenEndpoint = !bearer && target == this.tokenUri;
        var verb = tokenOnly ? HttpMethod.Post.Method : method.Method; // The token request is a POST, whatever retry table the caller needs
        var started = options.UtcNow();
        using var operation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        operation.CancelAfter(options.OperationTimeout);
        var client = this.transport(out var lease);
        try {
            string refused = null; // The access token the API refused in this operation
            var retries = 0;
            for (var attempt = 1; ; attempt++) {
                scope?.AttemptStarting();
                var credential = this.GetCredential();
                Exception failure = null;
                ExceptionDispatchInfo tokenFailure = null; // Shared by every caller that waited for the same token request
                var retryable = true; // False once the body of a download may have reached the destination
                using (var attemptSource = CancellationTokenSource.CreateLinkedTokenSource(operation.Token)) {
                    HttpResponseMessage response = null;
                    try {
                        FakturoidCachedAccessToken token = null;
                        if (bearer) {
                            var acquired = await FakturoidTokenStore.AcquireAsync(this, credential.Key, credential.Secret, refused, client, operation.Token).ConfigureAwait(false);
                            token = acquired.Token;
                            failure = acquired.Failure;
                            tokenFailure = acquired.FailureInfo;
                        }
                        if (failure == null) {
                            if (tokenOnly) return new FakturoidResponse(token);
                            using var request = this.CreateRequest(method, target, json, bearer ? new AuthenticationHeaderValue(token.TokenType, token.AccessToken) : this.Basic(credential.Secret));
                            log.RequestStart(method.Method, path, attempt);
                            var watch = Stopwatch.StartNew();
                            attemptSource.CancelAfter(options.AttemptTimeout);
                            response = await client.SendAsync(request, destination == null ? HttpCompletionOption.ResponseContentRead : HttpCompletionOption.ResponseHeadersRead, attemptSource.Token).ConfigureAwait(false);
                            log.RequestStop(method.Method, path, attempt, (int)response.StatusCode, watch.ElapsedMilliseconds);
                            scope?.Responded((int)response.StatusCode);
                            this.rateLimit = FakturoidRateLimit.FromHeaders(response.Headers) ?? this.rateLimit;

                            if (response.IsSuccessStatusCode) {
                                if (destination == null) return new FakturoidResponse(response.StatusCode, response.Headers.Location, await ReadBufferedStringAsync(response.Content).ConfigureAwait(false));
                                if (response.StatusCode != HttpStatusCode.NoContent) {
                                    // From here on bytes may be in the destination: no retry. OperationTimeout runs through the copy and the writes get the operation token;
                                    // AttemptTimeout bounds each read.
                                    retryable = false;
                                    await CopyBodyAsync(response.Content, destination, attemptSource, options.AttemptTimeout, long.MaxValue, operation.Token).ConfigureAwait(false);
                                }
                                return new FakturoidResponse(response.StatusCode, null, null);
                            }

                            var text = destination == null ? await ReadBufferedStringAsync(response.Content).ConfigureAwait(false) : await ReadErrorBodyAsync(response.Content, attemptSource, options.AttemptTimeout).ConfigureAwait(false);
                            if (bearer && response.StatusCode == HttpStatusCode.Unauthorized && refused == null) {
                                // The API refused the token: drop it, get a new one and send once more (not counted as a retry)
                                refused = token.AccessToken;
                                scope?.TokenRefused();
                                log.TokenRefused(path);
                                await FakturoidTokenStore.InvalidateAsync(this, credential.Key, token.AccessToken, operation.Token).ConfigureAwait(false);
                                continue;
                            }
                            failure = FakturoidException.Create(response.StatusCode, CopyHeaders(response), text, tokenEndpoint, options.UtcNow(), bearer ? null : SentSecrets(json, credential.Secret, this.Basic(credential.Secret).Parameter));
                        }
                    } catch (Exception ex) {
                        var stopped = this.Stopped(ex, operation, cancellationToken);
                        if (stopped != null) {
                            if (!cancellationToken.IsCancellationRequested) log.RequestFailed(verb, path, attempt, nameof(TimeoutException));
                            scope?.Stopped(stopped);
                            throw stopped;
                        }

                        // Anything that is not a retryable failure ends the call as it is; so does any failure once a download body has begun.
                        var classified = retryable ? this.Classify(ex, attemptSource) : AttemptTimedOut(ex, attemptSource);
                        failure = classified ?? ex;
                        if (classified == null) retryable = false;
                    } finally {
                        response?.Dispose();
                    }
                }

                var reason = FakturoidEventSource.Reason(failure);
                string cause = null; // Why the call gives up, when it does
                string source = null;
                TimeSpan? wait = null;
                if (!retryable || !IsRetryable(failure, method, options.AllowWriteRetries)) cause = FakturoidOperationScope.NotRetryable;
                else if (retries >= options.MaxRetries) cause = FakturoidOperationScope.RetriesExhausted;
                else wait = this.GetWait(failure, retries, out source);
                var left = options.OperationTimeout == Timeout.InfiniteTimeSpan ? TimeSpan.MaxValue : options.OperationTimeout - (options.UtcNow() - started);
                if (cause == null) cause = wait > options.MaxRetryDelay ? FakturoidOperationScope.DelayTooLong : wait > left ? FakturoidOperationScope.NoTimeLeft : null;
                if (cause != null) {
                    log.RequestFailed(verb, path, attempt, reason);
                    scope?.GiveUp(cause);
                    (tokenFailure ?? ExceptionDispatchInfo.Capture(failure)).Throw();
                }
                retries++;
                log.RequestRetry(verb, path, attempt, reason, (long)wait.Value.TotalMilliseconds);
                scope?.Retrying(attempt, failure, wait.Value, source, retries);
                try {
                    await options.Delay(wait.Value, operation.Token).ConfigureAwait(false);
                } catch (Exception ex) {
                    var stopped = this.Stopped(ex, operation, cancellationToken);
                    if (stopped == null) throw;
                    if (!cancellationToken.IsCancellationRequested) log.RequestFailed(verb, path, attempt, nameof(TimeoutException));
                    scope?.Stopped(stopped);
                    throw stopped;
                }
            }
        } finally {
            lease?.Dispose();
        }
    }

    /// <summary>
    /// Resolves a request URI and refuses one outside the base address, so that the access token and the client credentials go nowhere else.
    /// </summary>
    private Uri Resolve(string uri) {
        if (!Uri.TryCreate(this.requestBase, uri, out var target) || !this.Options.BaseAddress.IsBaseOf(target) || target.UserInfo.Length > 0) {
            throw new ArgumentException("The request URI must be relative or under the base address " + this.Options.BaseAddress.AbsoluteUri + ".", nameof(uri));
        }
        return target;
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, Uri uri, string json, AuthenticationHeaderValue authorization) {
        var request = new HttpRequestMessage(method, uri);
        if (json != null) request.Content = json.Length == 0 ? new StringContent(string.Empty) : new StringContent(json, Encoding.UTF8, "application/json");
        request.Headers.Authorization = authorization;
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.TryAddWithoutValidation("User-Agent", this.Options.UserAgent);
        return request;
    }

    private AuthenticationHeaderValue Basic(string secret) => new("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(this.Options.ClientId + ":" + secret)));

    /// <summary>
    /// Reads the client secret, from <see cref="FakturoidContextOptions.ClientSecretProvider"/> when set, and gives it with its cache key.
    /// </summary>
    private Credential GetCredential() {
        var provider = this.Options.ClientSecretProvider;
        var secret = provider == null ? this.Options.ClientSecret : provider();
        if (string.IsNullOrEmpty(secret)) throw new InvalidOperationException("ClientSecretProvider returned no client secret.");
        var current = this.credential;
        if (current == null || !string.Equals(current.Secret, secret, StringComparison.Ordinal)) this.credential = current = new Credential(secret, GetAccessTokenCacheKey(this.Options, secret));
        return current;
    }

    /// <summary>
    /// Builds the key of an access token in the store and in the cache: the flow and an HMAC-SHA256, keyed by the client secret, of the flow, the client ID and the refresh token,
    /// and of the base address when it is not the production one. It holds no secret in clear and never the account name.
    /// </summary>
    private static string GetAccessTokenCacheKey(FakturoidContextOptions options, string secret) {
        var flow = FakturoidTokenStore.Flow(options);
        var data = flow + ":" + options.ClientId.Length.ToString(CultureInfo.InvariantCulture) + ":" + options.ClientId + ":" + options.RefreshToken;
        if (options.BaseAddress != FakturoidContextOptions.ProductionBaseAddress) {
            // A token issued by one server is never read for another
            var baseAddress = options.BaseAddress.AbsoluteUri;
            data = baseAddress.Length.ToString(CultureInfo.InvariantCulture) + ":" + baseAddress + ":" + data;
        }
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var digest = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        var key = new StringBuilder("fakturoid:token:" + flow + ":", 83);
        foreach (var b in digest) key.Append(b.ToString("x2", CultureInfo.InvariantCulture));
        return key.ToString();
    }

    /// <summary>
    /// The end of a call that the caller cancelled (<see cref="OperationCanceledException"/> with the caller's token) or that ran out of
    /// <see cref="FakturoidContextOptions.OperationTimeout"/> (<see cref="TimeoutException"/>); null when neither happened. Read from the token sources, not from the exception.
    /// </summary>
    private Exception Stopped(Exception ex, CancellationTokenSource operation, CancellationToken cancellationToken) {
        if (cancellationToken.IsCancellationRequested) return new OperationCanceledException("The operation was canceled.", ex, cancellationToken);
        if (operation.IsCancellationRequested) return new TimeoutException("The call did not finish within OperationTimeout (" + this.Options.OperationTimeout.ToString() + ").", ex);
        return null;
    }

    /// <summary>
    /// The failure of an attempt that may be retried: the attempt timeout, a failure without a response, or the Timeout of a supplied client; null for anything else, which is rethrown as it is.
    /// </summary>
    private Exception Classify(Exception ex, CancellationTokenSource attempt) {
        var timedOut = AttemptTimedOut(ex, attempt);
        if (timedOut != null) return timedOut;
        if (ex is HttpRequestException || ex is IOException) return ex;
        if (ex is OperationCanceledException && this.suppliedClient) return new TimeoutException("The request ran into the Timeout of the supplied HttpClient.", ex);
        return null;
    }

    private static Exception AttemptTimedOut(Exception ex, CancellationTokenSource attempt) => attempt.IsCancellationRequested ? new TimeoutException("The request did not finish within AttemptTimeout.", ex) : null;

    /// <summary>
    /// The retry table: 429 for every method; 408, 500, 502, 503, 504, no response and the attempt timeout for GET, PUT and DELETE, and for POST and PATCH only with the opt-in.
    /// </summary>
    private static bool IsRetryable(Exception failure, HttpMethod method, bool writeRetries) {
        if (failure is FakturoidException { StatusCode: { } status }) {
            var code = (int)status;
            if (code == 429) return true;
            if (code != 408 && code != 500 && code != 502 && code != 503 && code != 504) return false;
        }
        return writeRetries || method == HttpMethod.Get || method == HttpMethod.Put || method == HttpMethod.Delete;
    }

    /// <summary>
    /// The wait before a retry: what the server signalled (Retry-After; on 429 also the reset time of X-RateLimit), else the back-off with jitter.
    /// </summary>
    private TimeSpan GetWait(Exception failure, int retries, out string source) {
        var options = this.Options;
        var signalled = failure is FakturoidRateLimitException limit ? limit.RetryAfter
            : failure is FakturoidException { StatusCode: not null } error ? FakturoidRateLimitException.GetRetryAfter(error.ResponseHeaders, options.UtcNow())
            : null;
        if (signalled > TimeSpan.Zero) {
            source = failure is FakturoidRateLimitException { RetryAfterFromHeader: false } ? "rate_limit_reset" : "retry_after";
            return signalled.Value;
        }
        source = "back_off";
        var backOff = Math.Min(options.MaxRetryDelay.TotalMilliseconds, options.RetryBaseDelay.TotalMilliseconds * Math.Pow(2, retries));
        return TimeSpan.FromMilliseconds(backOff * (0.5 + (0.5 * options.Jitter())));
    }

    /// <summary>
    /// Reads a token response; null when it is not JSON or lacks the access token, its type or a positive lifetime.
    /// </summary>
    private static FakturoidAccessToken ReadToken(string body) {
        FakturoidAccessToken token;
        try {
            token = FakturoidJson.Deserialize<FakturoidAccessToken>(body);
        } catch (JsonException) {
            return null;
        }
        return token == null || string.IsNullOrEmpty(token.AccessToken) || string.IsNullOrEmpty(token.TokenType) || token.ExpiresIn <= 0 ? null : token;
    }

    private static Dictionary<string, IReadOnlyList<string>> CopyHeaders(HttpResponseMessage response) {
        var headers = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in response.Headers) headers[header.Key] = header.Value.ToArray();
        if (response.Content != null) {
            foreach (var header in response.Content.Headers) headers[header.Key] = header.Value.ToArray();
        }
        return headers;
    }

    /// <summary>
    /// Copies a streamed body: every read gets <paramref name="timeout"/> on the attempt source and is raced against it, because a read on .NET Framework
    /// checks its token only before it starts; the writes get <paramref name="writeToken"/>. Stops at the end of the body or after <paramref name="limit"/> bytes.
    /// </summary>
    private static async Task CopyBodyAsync(HttpContent content, Stream destination, CancellationTokenSource attempt, TimeSpan timeout, long limit, CancellationToken writeToken) {
        if (content == null) return;
        attempt.CancelAfter(timeout);
        using var body = await WithCancellation(OpenBodyAsync(content), attempt.Token).ConfigureAwait(false);
        var buffer = new byte[BufferSize];
        for (long total = 0; total < limit;) {
            attempt.CancelAfter(timeout);
            var read = await WithCancellation(body.ReadAsync(buffer, 0, buffer.Length, attempt.Token), attempt.Token).ConfigureAwait(false);
            attempt.CancelAfter(Timeout.InfiniteTimeSpan); // The time the destination takes is not the server's
            if (read == 0) return;
            var count = (int)Math.Min(read, limit - total);
            await destination.WriteAsync(buffer, 0, count, writeToken).ConfigureAwait(false);
            total += count;
        }
    }

    // The error body of a streamed request, at most 1 MB, read with the same stall timer.
    private static async Task<string> ReadErrorBodyAsync(HttpContent content, CancellationTokenSource attempt, TimeSpan timeout) {
        using var body = new MemoryStream();
        await CopyBodyAsync(content, body, attempt, timeout, MaxErrorBodyLength, CancellationToken.None).ConfigureAwait(false);
        return Encoding.UTF8.GetString(body.GetBuffer(), 0, (int)body.Length);
    }

    /// <summary>
    /// Awaits the task, or throws <see cref="OperationCanceledException"/> as soon as the token is cancelled; the abandoned task is observed.
    /// The registration is removed before it returns, and the completion runs no code inside the canceller's Cancel().
    /// </summary>
    internal static async Task<T> WithCancellation<T>(Task<T> task, CancellationToken cancellationToken) {
        if (!task.IsCompleted && cancellationToken.CanBeCanceled) {
            var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            using (cancellationToken.Register(state => ((TaskCompletionSource<bool>)state).TrySetResult(true), cancelled)) {
                if (task != await Task.WhenAny(task, cancelled.Task).ConfigureAwait(false)) {
                    _ = task.ContinueWith(t => _ = t.Exception, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
                    throw new OperationCanceledException(cancellationToken);
                }
            }
        }
        return await task.ConfigureAwait(false);
    }

    // No token parameter on purpose: ResponseContentRead has buffered the body, so this read completes at once, and netstandard2.0 has no overload
    // that takes one. A response without content (possible on .NET Framework) reads as empty.
    private static Task<string> ReadBufferedStringAsync(HttpContent content) => content == null ? Task.FromResult(string.Empty) : content.ReadAsStringAsync();

    // No token parameter on purpose: netstandard2.0 has no overload that takes one, so the caller races the task against its own token (WithCancellation).
    private static Task<Stream> OpenBodyAsync(HttpContent content) => content.ReadAsStreamAsync();

    /// <summary>
    /// A client secret and its cache key; replaced as a whole.
    /// </summary>
    private sealed class Credential {
        internal Credential(string secret, string key) {
            this.Secret = secret;
            this.Key = key;
        }

        internal string Secret { get; }

        internal string Key { get; }
    }
}
