namespace Altairis.Fakturoid.Client;

/// <summary>
/// Calls the hooks of a <see cref="FakturoidObserver"/> so that none of them can change the outcome of a call: an exception is caught and written to the event source.
/// Every method does nothing for a null observer.
/// </summary>
internal static class FakturoidObserverGuard {

#pragma warning disable CA1031 // Do not catch general exception types
    internal static object OperationStarting(FakturoidObserver observer, FakturoidOperation operation) {
        if (observer == null) return null;
        try {
            return observer.OperationStarting(operation);
        } catch (Exception ex) {
            Failed(nameof(FakturoidObserver.OperationStarting), ex);
            return null;
        }
    }

    internal static void RetryScheduled(FakturoidObserver observer, FakturoidOperation operation, object state, FakturoidRetry retry) {
        if (observer == null) return;
        try {
            observer.RetryScheduled(operation, state, retry);
        } catch (Exception ex) {
            Failed(nameof(FakturoidObserver.RetryScheduled), ex);
        }
    }

    internal static void OperationEnded(FakturoidObserver observer, FakturoidOperation operation, object state) {
        if (observer == null) return;
        try {
            observer.OperationEnded(operation, state);
        } catch (Exception ex) {
            Failed(nameof(FakturoidObserver.OperationEnded), ex);
        }
    }

    internal static object TokenRequestStarting(FakturoidObserver observer, FakturoidTokenRequest request) {
        if (observer == null) return null;
        try {
            return observer.TokenRequestStarting(request);
        } catch (Exception ex) {
            Failed(nameof(FakturoidObserver.TokenRequestStarting), ex);
            return null;
        }
    }

    internal static void TokenRequestEnded(FakturoidObserver observer, FakturoidTokenRequest request, object state) {
        if (observer == null) return;
        try {
            observer.TokenRequestEnded(request, state);
        } catch (Exception ex) {
            Failed(nameof(FakturoidObserver.TokenRequestEnded), ex);
        }
    }

    internal static void TokenCacheFailed(FakturoidObserver observer, FakturoidTokenCacheFailure failure) {
        if (observer == null) return;
        try {
            observer.TokenCacheFailed(failure);
        } catch (Exception ex) {
            Failed(nameof(FakturoidObserver.TokenCacheFailed), ex);
        }
    }
#pragma warning restore CA1031 // Do not catch general exception types

    private static void Failed(string hook, Exception ex) => FakturoidEventSource.Log.ObserverFailed(hook, ex.GetType().FullName);
}
