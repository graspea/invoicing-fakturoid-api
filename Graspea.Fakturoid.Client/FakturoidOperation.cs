namespace Graspea.Fakturoid.Client;

/// <summary>
/// One operation: one API request with its token, retries, waits and the reading of its result, or one token-only call.
/// Its strings hold no secret, header, body, entity ID or query value other than a known event action. The library sets the outcome before it calls the hook that reads it.
/// </summary>
public sealed class FakturoidOperation {

    private string name;

    internal FakturoidOperation() { }

    /// <summary>
    /// Gets the name of the operation: the method and the path template, for example <c>GET invoices/{id}.json</c> or <c>POST invoices/{id}/fire.json</c>, or <c>GetAccessToken</c>.
    /// </summary>
    public string Name => this.name ??= this.NameFactory?.Invoke();

    /// <summary>
    /// Gets the HTTP method (<c>GET</c>, <c>POST</c>, <c>PUT</c>, <c>PATCH</c> or <c>DELETE</c>); null for <c>GetAccessToken</c>.
    /// </summary>
    public string Method { get; internal set; }

    /// <summary>
    /// Gets the event action of a <c>fire.json</c> request (<c>{value}</c> when it is not a known one); null for any other request.
    /// </summary>
    public string Event { get; internal set; }

    /// <summary>
    /// Gets the account name of the context; null for the static calls.
    /// </summary>
    public string AccountName { get; internal set; }

    /// <summary>
    /// Gets the status code of the final attempt's API response; null when it got none.
    /// </summary>
    public int? StatusCode { get; internal set; }

    /// <summary>
    /// Gets the number of retries, which <see cref="FakturoidContextOptions.MaxRetries"/> limits; the resend after HTTP 401 is not one.
    /// </summary>
    public int Retries { get; internal set; }

    /// <summary>
    /// Gets whether the API refused the access token and the call was resent once with a new one.
    /// </summary>
    public bool TokenRefused { get; internal set; }

    /// <summary>
    /// Gets the exception the caller gets; null on success. It carries the server's message, response headers and body, which can repeat submitted values and identifiers:
    /// an observer that records it must keep those out of its output (record <see cref="ErrorType"/> instead).
    /// </summary>
    public Exception Error { get; internal set; }

    /// <summary>
    /// Gets the classification of <see cref="Error"/>: <c>invalid_grant</c>, <c>unusable_token</c>, <c>refresh_token_handover</c> (when <c>OnRefreshTokenRotated</c> threw), the status code as a string when it is 400 or above (for example <c>503</c>), or the full name of the exception type;
    /// null on success and when the caller cancelled.
    /// </summary>
    public string ErrorType { get; internal set; }

    /// <summary>
    /// Gets why the call gave up: <c>not_retryable</c>, <c>retries_exhausted</c>, <c>delay_too_long</c>, <c>no_time_left</c> or <c>operation_timeout</c>; null on success and when the caller cancelled.
    /// </summary>
    public string FailureCause { get; internal set; }

    /// <summary>
    /// Gets whether the call ended because the caller's token was cancelled.
    /// </summary>
    public bool Canceled { get; internal set; }

    /// <summary>
    /// Computes <see cref="Name"/> on first read, so an observer that does not read it costs nothing.
    /// </summary>
    internal Func<string> NameFactory { get; set; }
}

/// <summary>
/// One retry of an operation, going to happen after the wait.
/// </summary>
public sealed class FakturoidRetry {

    internal FakturoidRetry(int attempt, string errorType, TimeSpan delay, string delaySource) {
        this.Attempt = attempt;
        this.ErrorType = errorType;
        this.Delay = delay;
        this.DelaySource = delaySource;
    }

    /// <summary>
    /// Gets the number of the attempt that failed, starting at 1.
    /// </summary>
    public int Attempt { get; }

    /// <summary>
    /// Gets the classification of the failure that is retried, as <see cref="FakturoidOperation.ErrorType"/>.
    /// </summary>
    public string ErrorType { get; }

    /// <summary>
    /// Gets the wait before the retry.
    /// </summary>
    public TimeSpan Delay { get; }

    /// <summary>
    /// Gets where the wait comes from: <c>retry_after</c>, <c>rate_limit_reset</c> or <c>back_off</c>.
    /// </summary>
    public string DelaySource { get; }
}

/// <summary>
/// One request for an access token, led by the call that needs it.
/// </summary>
public sealed class FakturoidTokenRequest {

    internal FakturoidTokenRequest(string grantType) {
        this.GrantType = grantType;
    }

    /// <summary>
    /// Gets the OAuth 2 grant: <c>client_credentials</c> or <c>refresh_token</c>.
    /// </summary>
    public string GrantType { get; }

    /// <summary>
    /// Gets the status code of the token endpoint; null when it did not answer.
    /// </summary>
    public int? StatusCode { get; internal set; }

    /// <summary>
    /// Gets the classification of the failure, as <see cref="FakturoidOperation.ErrorType"/>; null on success and when the request was abandoned.
    /// </summary>
    public string ErrorType { get; internal set; }

    /// <summary>
    /// Gets whether the call that led the request was cancelled or ran out of time, so another call has to lead a new one. A failure of any other kind is not an abandonment.
    /// </summary>
    public bool Abandoned { get; internal set; }

    /// <summary>
    /// Gets whether the answer to a refresh_token grant carried a refresh token that differs from the one sent. The token itself is never part of a payload.
    /// </summary>
    public bool RefreshTokenRotated { get; internal set; }
}

/// <summary>
/// A failure of the access-token cache that the call survived (the cache fails open).
/// </summary>
public sealed class FakturoidTokenCacheFailure {

    internal FakturoidTokenCacheFailure(string operation, string errorType) {
        this.Operation = operation;
        this.ErrorType = errorType;
    }

    /// <summary>
    /// Gets the cache operation that threw: <c>get</c>, <c>set</c> or <c>remove</c>.
    /// </summary>
    public string Operation { get; }

    /// <summary>
    /// Gets the full name of the exception type the cache threw.
    /// </summary>
    public string ErrorType { get; }
}
