namespace Altairis.Fakturoid.Client;

/// <summary>
/// Receives the operations of the calls made with the options that carry it (<see cref="FakturoidContextOptions.Observer"/>). Every hook is called synchronously,
/// inside an async method of the library, on the flow of the call: an ambient value set in a *Starting hook (such as <c>Activity.Current</c>) is in effect for the requests
/// that follow and is gone when the library method returns. The base methods do nothing. Within 3.x this class and its payload types change only by additions:
/// new hooks are virtual methods that do nothing, new information is new get-only properties. A hook that throws is caught and reported on the event source;
/// it never changes the outcome of a call. The string properties of the payloads hold no secret, header, body, entity ID or query value (<see cref="FakturoidOperation.AccountName"/> is the account slug), and the payloads are valid during the hook only. <see cref="FakturoidOperation.Error"/> is the exception the caller gets, with the server's message, response headers and body.
/// </summary>
public abstract class FakturoidObserver {

    /// <summary>
    /// Initializes a new instance of the <see cref="FakturoidObserver"/> class.
    /// </summary>
    protected FakturoidObserver() { }

    /// <summary>
    /// Called when an operation starts: one API request with its token, retries, waits and the reading of its result, or one token-only call.
    /// </summary>
    /// <param name="operation">The operation; only its name, method, event and account are known yet.</param>
    /// <returns>A state object that the other hooks of this operation receive, or null.</returns>
    public virtual object OperationStarting(FakturoidOperation operation) => null;

    /// <summary>
    /// Called when a failed attempt is going to be retried, before the wait.
    /// </summary>
    /// <param name="operation">The operation.</param>
    /// <param name="state">What <see cref="OperationStarting"/> returned.</param>
    /// <param name="retry">The retry.</param>
    public virtual void RetryScheduled(FakturoidOperation operation, object state, FakturoidRetry retry) { }

    /// <summary>
    /// Called exactly once for every operation that started, also when <see cref="OperationStarting"/> threw (<paramref name="state"/> is then null).
    /// </summary>
    /// <param name="operation">The operation, with its outcome.</param>
    /// <param name="state">What <see cref="OperationStarting"/> returned.</param>
    public virtual void OperationEnded(FakturoidOperation operation, object state) { }

    /// <summary>
    /// Called when a token request starts. Only the call that leads the token request for the token store sees it; callers that wait for it see none.
    /// </summary>
    /// <param name="request">The token request.</param>
    /// <returns>A state object that <see cref="TokenRequestEnded"/> receives, or null.</returns>
    public virtual object TokenRequestStarting(FakturoidTokenRequest request) => null;

    /// <summary>
    /// Called when a token request that started has ended, whatever the outcome.
    /// </summary>
    /// <param name="request">The token request, with its outcome.</param>
    /// <param name="state">What <see cref="TokenRequestStarting"/> returned.</param>
    public virtual void TokenRequestEnded(FakturoidTokenRequest request, object state) { }

    /// <summary>
    /// Called when the access-token cache threw and the call went on without it (the cache fails open).
    /// </summary>
    /// <param name="failure">The failure.</param>
    public virtual void TokenCacheFailed(FakturoidTokenCacheFailure failure) { }

}
