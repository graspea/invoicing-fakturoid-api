using System.Globalization;

namespace Graspea.Fakturoid.Client;

/// <summary>
/// One observed operation: the payload the observer sees, the state it returned, and the guarantee that <see cref="FakturoidObserver.OperationEnded"/> is called once.
/// Whoever opens a scope ends it, in a <c>finally</c>, and records the exception in an exception filter (<c>when (scope?.Record(ex) == true)</c>, which is never true,
/// so no stack is touched). A scope belongs to one flow and is not thread-safe. Without an observer there is no scope (null), and the pipeline allocates nothing.
/// </summary>
internal sealed class FakturoidOperationScope {
    internal const string NotRetryable = "not_retryable";
    internal const string RetriesExhausted = "retries_exhausted";
    internal const string DelayTooLong = "delay_too_long";
    internal const string NoTimeLeft = "no_time_left";
    internal const string OperationTimeout = "operation_timeout";
    internal const string InvalidGrant = "invalid_grant";
    internal const string UnusableToken = "unusable_token";
    internal const string RefreshTokenHandover = "refresh_token_handover";

    private readonly CancellationToken caller;
    private bool recorded;
    private bool ended;

    private FakturoidOperationScope(FakturoidObserver observer, FakturoidOperation operation, CancellationToken caller) {
        this.Observer = observer;
        this.Operation = operation;
        this.caller = caller;
    }

    internal FakturoidObserver Observer { get; }

    internal FakturoidOperation Operation { get; }

    /// <summary>
    /// Gets what <see cref="FakturoidObserver.OperationStarting"/> returned, or null.
    /// </summary>
    internal object State { get; private set; }

    /// <summary>
    /// Opens the scope and calls <see cref="FakturoidObserver.OperationStarting"/> on the flow of the caller; null without an observer.
    /// The caller must put the <c>try</c> that ends the scope right after this call.
    /// </summary>
    /// <param name="observer">The observer, or null.</param>
    /// <param name="operation">The operation.</param>
    /// <param name="caller">The caller's cancellation token.</param>
    internal static FakturoidOperationScope Open(FakturoidObserver observer, FakturoidOperation operation, CancellationToken caller) {
        if (observer == null) return null;
        var scope = new FakturoidOperationScope(observer, operation, caller);
        scope.State = FakturoidObserverGuard.OperationStarting(observer, operation);
        return scope;
    }

    /// <summary>
    /// The classification of a failure: <c>invalid_grant</c>, <c>unusable_token</c>, <c>refresh_token_handover</c>, the status code of an error response, else the full name of the exception type.
    /// </summary>
    internal static string ErrorTypeOf(Exception failure) {
        if (failure is FakturoidInvalidGrantException) return InvalidGrant;
        if (failure is FakturoidException { UnusableToken: true }) return UnusableToken;
        if (failure is FakturoidRefreshTokenHandoverException) return RefreshTokenHandover;
        if (failure is FakturoidException { StatusCode: { } status } && (int)status >= 400) return ((int)status).ToString(CultureInfo.InvariantCulture);
        return failure.GetType().FullName;
    }

    /// <summary>
    /// Starts an attempt: the status of the previous one no longer counts.
    /// </summary>
    internal void AttemptStarting() => this.Operation.StatusCode = null;

    /// <summary>
    /// The API answered the attempt.
    /// </summary>
    internal void Responded(int statusCode) => this.Operation.StatusCode = statusCode;

    /// <summary>
    /// The API refused the access token and the call is resent once.
    /// </summary>
    internal void TokenRefused() => this.Operation.TokenRefused = true;

    /// <summary>
    /// Sets why the call gives up, before the exception that ends it is thrown.
    /// </summary>
    internal void GiveUp(string cause) => this.Operation.FailureCause = cause;

    /// <summary>
    /// Sets the cause of a call that ended with the exception <see cref="TimeoutException"/> of <c>OperationTimeout</c>; a caller's cancellation has none.
    /// </summary>
    internal void Stopped(Exception stopped) {
        if (stopped is TimeoutException) this.Operation.FailureCause = OperationTimeout;
    }

    /// <summary>
    /// A retry is scheduled: the observer sees it before the wait.
    /// </summary>
    internal void Retrying(int attempt, Exception failure, TimeSpan delay, string source, int retries) {
        this.Operation.Retries = retries;
        FakturoidObserverGuard.RetryScheduled(this.Observer, this.Operation, this.State, new FakturoidRetry(attempt, ErrorTypeOf(failure), delay, source));
    }

    /// <summary>
    /// Records the exception that ends the operation; for an exception filter, so it always returns false.
    /// </summary>
    internal bool Record(Exception ex) {
        if (this.recorded) return false;
        this.recorded = true;
        var operation = this.Operation;
        operation.Error = ex;
        if (ex is OperationCanceledException && this.caller.IsCancellationRequested) {
            operation.Canceled = true;
            operation.FailureCause = null;
            return false;
        }
        operation.ErrorType = ErrorTypeOf(ex);
        operation.FailureCause ??= NotRetryable;
        return false;
    }

    /// <summary>
    /// Calls <see cref="FakturoidObserver.OperationEnded"/>, once.
    /// </summary>
    internal void End() {
        if (this.ended) return;
        this.ended = true;
        FakturoidObserverGuard.OperationEnded(this.Observer, this.Operation, this.State);
    }
}
