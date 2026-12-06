using System.Diagnostics.Tracing;

namespace Graspea.Fakturoid.Client;

/// <summary>
/// The events of the library, under the name <c>Graspea-Fakturoid-Client</c>: listen with an <see cref="EventListener"/>, dotnet-trace or PerfView.
/// Payloads are fixed: methods, path templates such as <c>invoices/{id}.json</c> (never the account name, a record ID or the query string), counts, status codes and type names; never a header, a body, a token, a secret or a cache key.
/// A retry is Informational; Warning is reserved for a call that finally failed, once per call. A call the caller cancelled logs no failure.
/// </summary>
[EventSource(Name = "Graspea-Fakturoid-Client")]
internal sealed class FakturoidEventSource : EventSource {
    internal static readonly FakturoidEventSource Log = new();

    private FakturoidEventSource() { }

    [Event(1, Level = EventLevel.Verbose)]
    public void RequestStart(string method, string path, int attempt) {
        if (this.IsEnabled(EventLevel.Verbose, EventKeywords.None)) this.WriteEvent(1, method, path, attempt);
    }

    [Event(2, Level = EventLevel.Verbose)]
    public void RequestStop(string method, string path, int attempt, int status, long elapsedMilliseconds) {
        if (this.IsEnabled(EventLevel.Verbose, EventKeywords.None)) this.WriteEvent(2, method, path, attempt, status, elapsedMilliseconds);
    }

    [Event(3, Level = EventLevel.Informational)]
    public void RequestRetry(string method, string path, int attempt, string reason, long delayMilliseconds) {
        if (this.IsEnabled(EventLevel.Informational, EventKeywords.None)) this.WriteEvent(3, method, path, attempt, reason, delayMilliseconds);
    }

    [Event(4, Level = EventLevel.Warning)]
    public void RequestFailed(string method, string path, int attempts, string reason) {
        if (this.IsEnabled(EventLevel.Warning, EventKeywords.None)) this.WriteEvent(4, method, path, attempts, reason);
    }

    [Event(5, Level = EventLevel.Informational)]
    public void TokenAcquired(string flow, string source, long secondsToExpiry) {
        if (this.IsEnabled(EventLevel.Informational, EventKeywords.None)) this.WriteEvent(5, flow, source, secondsToExpiry);
    }

    [Event(6, Level = EventLevel.Informational)]
    public void TokenRefused(string path) {
        if (this.IsEnabled(EventLevel.Informational, EventKeywords.None)) this.WriteEvent(6, path);
    }

    [Event(7, Level = EventLevel.Informational)]
    public void TokenCacheFailed(string operation, string exceptionType) {
        if (this.IsEnabled(EventLevel.Informational, EventKeywords.None)) this.WriteEvent(7, operation, exceptionType);
    }

    [Event(8, Level = EventLevel.Informational)]
    public void ObserverFailed(string hook, string exceptionType) {
        if (this.IsEnabled(EventLevel.Informational, EventKeywords.None)) this.WriteEvent(8, hook, exceptionType);
    }

    /// <summary>
    /// The reason of a failed attempt: the status code, or the type name of the exception.
    /// </summary>
    [NonEvent]
    internal static string Reason(Exception failure) => failure is FakturoidException { StatusCode: { } status } ? ((int)status).ToString(System.Globalization.CultureInfo.InvariantCulture) : failure.GetType().Name;
}
