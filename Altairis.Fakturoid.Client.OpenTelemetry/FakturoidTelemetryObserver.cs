using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Reflection;

namespace Altairis.Fakturoid.Client;

/// <summary>
/// The observer that <see cref="FakturoidTelemetry.UseOpenTelemetry"/> sets: it turns the operations of the core into spans and measurements.
/// The source, the meter and the instruments are statics of this type, so they exist from the first observer on and not before.
/// Nothing but the allow-listed attributes is recorded: no path, ID, query value, header, body, secret or exception message.
/// </summary>
internal sealed class FakturoidTelemetryObserver : FakturoidObserver {
    private static readonly string Version = GetVersion();
    private static readonly ActivitySource Source = new(FakturoidTelemetry.SourceName, Version);
    private static readonly Meter Meter = new(FakturoidTelemetry.MeterName, Version);

    // An operation spans waits of up to MaxRetryDelay (60 s) within OperationTimeout (100 s).
    private static readonly Histogram<double> OperationDuration = Meter.CreateHistogram(
        "fakturoid.client.operation.duration", "s", "The duration of an operation: the request with its token, retries, waits and the reading of the result.",
        tags: null, new InstrumentAdvice<double> { HistogramBucketBoundaries = new double[] { 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10, 30, 60, 120 } });

    private static readonly Counter<long> OperationRetries = Meter.CreateCounter<long>(
        "fakturoid.client.operation.retries", "{retry}", "The retries of failed attempts.");

    // Bounded by AttemptTimeout (30 s).
    private static readonly Histogram<double> TokenRequestDuration = Meter.CreateHistogram(
        "fakturoid.client.token.request.duration", "s", "The duration of a request for an access token, counted for the call that leads it.",
        tags: null, new InstrumentAdvice<double> { HistogramBucketBoundaries = new double[] { 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10, 30 } });

    private static readonly Counter<long> TokenCacheErrors = Meter.CreateCounter<long>(
        "fakturoid.client.token_cache.errors", "{error}", "The failures of the access-token cache; the cache fails open, so nothing else shows them.");

    private readonly bool recordAccountName;

    internal FakturoidTelemetryObserver(bool recordAccountName) {
        this.recordAccountName = recordAccountName;
    }

    /// <summary>
    /// What the observer keeps between the hooks of one operation or token request: the span, if one was started, and the time it began.
    /// </summary>
    private sealed class State {
        internal Activity Activity;
        internal long Started;
    }

    public override object OperationStarting(FakturoidOperation operation) {
        // Nobody listens: no state, and nothing else is read from the operation. The name is computed on first read only.
        if (!Source.HasListeners() && !OperationDuration.Enabled) return null;
        var activity = Source.StartActivity(operation.Name, ActivityKind.Internal);
        if (activity != null && activity.IsAllDataRequested) {
            activity.SetTag("fakturoid.operation", operation.Name);
            if (operation.Method != null) activity.SetTag("http.request.method", operation.Method);
            if (operation.Event != null) activity.SetTag("fakturoid.event", operation.Event);
            if (this.recordAccountName && operation.AccountName != null) activity.SetTag("fakturoid.account", operation.AccountName);
        }
        return new State { Activity = activity, Started = Stopwatch.GetTimestamp() };
    }

    public override void RetryScheduled(FakturoidOperation operation, object state, FakturoidRetry retry) {
        if (!OperationRetries.Enabled) return;
        var tags = new TagList { { "fakturoid.operation", operation.Name } };
        if (operation.Method != null) tags.Add("http.request.method", operation.Method);
        if (operation.Event != null) tags.Add("fakturoid.event", operation.Event);
        if (retry.ErrorType != null) tags.Add("error.type", retry.ErrorType);
        if (retry.DelaySource != null) tags.Add("fakturoid.retry.delay_source", retry.DelaySource);
        OperationRetries.Add(1, tags);
    }

    public override void OperationEnded(FakturoidOperation operation, object state) {
        if (state is not State s) return;
        var activity = s.Activity;
        // The span ends even when a listener's measurement callback throws; the metric is recorded while the span is still current.
        try {
            var failed = operation.Error != null && !operation.Canceled;
            if (activity != null) {
                if (activity.IsAllDataRequested) {
                    if (operation.StatusCode != null) activity.SetTag("http.response.status_code", operation.StatusCode.Value);
                    if (operation.Retries > 0) activity.SetTag("fakturoid.retry_count", operation.Retries);
                    if (operation.TokenRefused) activity.SetTag("fakturoid.token_refused", true);
                    if (operation.Canceled) activity.SetTag("fakturoid.canceled", true);
                    if (failed) {
                        if (operation.ErrorType != null) activity.SetTag("error.type", operation.ErrorType);
                        if (operation.FailureCause != null) activity.SetTag("fakturoid.failure.cause", operation.FailureCause);
                    }
                }
                // No description: the message of a FakturoidException holds the server's free text.
                if (failed) activity.SetStatus(ActivityStatusCode.Error);
            }

            // A call the caller cancelled says nothing about the latency of the API.
            if (!operation.Canceled && OperationDuration.Enabled) {
                var tags = new TagList { { "fakturoid.operation", operation.Name } };
                if (operation.Method != null) tags.Add("http.request.method", operation.Method);
                if (operation.Event != null) tags.Add("fakturoid.event", operation.Event);
                if (operation.StatusCode != null) tags.Add("http.response.status_code", operation.StatusCode.Value);
                if (failed) {
                    if (operation.ErrorType != null) tags.Add("error.type", operation.ErrorType);
                    if (operation.FailureCause != null) tags.Add("fakturoid.failure.cause", operation.FailureCause);
                }
                OperationDuration.Record(Elapsed(s.Started), tags);
            }
        } finally {
            activity?.Dispose();
        }
    }

    public override object TokenRequestStarting(FakturoidTokenRequest request) {
        if (!Source.HasListeners() && !TokenRequestDuration.Enabled) return null;
        var activity = Source.StartActivity("POST oauth/token", ActivityKind.Internal);
        if (activity != null && activity.IsAllDataRequested) activity.SetTag("fakturoid.token.grant_type", request.GrantType);
        return new State { Activity = activity, Started = Stopwatch.GetTimestamp() };
    }

    public override void TokenRequestEnded(FakturoidTokenRequest request, object state) {
        if (state is not State s) return;
        var activity = s.Activity;
        try {
            var failed = request.ErrorType != null && !request.Abandoned;
            if (activity != null) {
                if (activity.IsAllDataRequested) {
                    if (request.StatusCode != null) activity.SetTag("http.response.status_code", request.StatusCode.Value);
                    if (request.Abandoned) activity.SetTag("fakturoid.token.abandoned", true);
                    if (failed) activity.SetTag("error.type", request.ErrorType);
                }
                if (failed) activity.SetStatus(ActivityStatusCode.Error);
            }

            if (!request.Abandoned && TokenRequestDuration.Enabled) {
                var tags = new TagList { { "fakturoid.token.grant_type", request.GrantType } };
                if (request.StatusCode != null) tags.Add("http.response.status_code", request.StatusCode.Value);
                if (failed) tags.Add("error.type", request.ErrorType);
                TokenRequestDuration.Record(Elapsed(s.Started), tags);
            }
        } finally {
            activity?.Dispose();
        }
    }

    public override void TokenCacheFailed(FakturoidTokenCacheFailure failure) {
        if (!TokenCacheErrors.Enabled) return;
        var tags = new TagList { { "fakturoid.token_cache.operation", failure.Operation } };
        if (failure.ErrorType != null) tags.Add("error.type", failure.ErrorType);
        TokenCacheErrors.Add(1, tags);
    }

    private static double Elapsed(long started) => (Stopwatch.GetTimestamp() - started) / (double)Stopwatch.Frequency;

    // The version of the add-on without the +metadata that SourceLink appends.
    private static string GetVersion() {
        var version = typeof(FakturoidTelemetryObserver).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (string.IsNullOrEmpty(version)) return null;
        var plus = version.IndexOf('+');
        return plus < 0 ? version : version.Substring(0, plus);
    }
}
