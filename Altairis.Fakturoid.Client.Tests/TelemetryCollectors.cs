using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Reflection;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// Collects the finished activities of the named sources. The listener is process-wide, which <c>[assembly: DoNotParallelize]</c> already allows for.
/// </summary>
internal sealed class ActivityCollector : IDisposable {
    private readonly ActivityListener listener;
    private readonly ConcurrentQueue<Activity> spans = new();

    internal ActivityCollector(params string[] sources) {
        var names = sources.Length == 0 ? new[] { FakturoidTelemetry.SourceName } : sources;
        this.listener = new ActivityListener {
            ShouldListenTo = source => names.Contains(source.Name),
            Sample = (ref ActivityCreationOptions<ActivityContext> options) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activity => this.spans.Enqueue(activity),
        };
        ActivitySource.AddActivityListener(this.listener);
    }

    /// <summary>
    /// The activities in the order they stopped.
    /// </summary>
    internal Activity[] Spans => this.spans.ToArray();

    /// <summary>
    /// The activities of the library's own source.
    /// </summary>
    internal Activity[] Own => this.Spans.Where(s => s.Source.Name == FakturoidTelemetry.SourceName).ToArray();

    /// <summary>
    /// The operation spans: the spans of the library's source that are not token requests.
    /// </summary>
    internal Activity[] Operations => this.Own.Where(s => s.GetTagItem("fakturoid.operation") != null).ToArray();

    /// <summary>
    /// The spans of the token requests.
    /// </summary>
    internal Activity[] Tokens => this.Own.Where(s => s.GetTagItem("fakturoid.token.grant_type") != null).ToArray();

    public void Dispose() => this.listener.Dispose();
}

/// <summary>
/// One measurement of an instrument of the library's meter.
/// </summary>
internal sealed class TelemetryMeasure {
    internal TelemetryMeasure(string instrument, string unit, double value, KeyValuePair<string, object>[] tags) {
        this.Instrument = instrument;
        this.Unit = unit;
        this.Value = value;
        this.Tags = tags;
    }

    internal string Instrument { get; }

    internal string Unit { get; }

    internal double Value { get; }

    internal KeyValuePair<string, object>[] Tags { get; }

    internal string Tag(string key) => this.Tags.Where(t => t.Key == key).Select(t => t.Value?.ToString()).FirstOrDefault();
}

/// <summary>
/// Collects the measurements of the library's meter, and the bucket advice of its histograms.
/// </summary>
internal sealed class MetricCollector : IDisposable {
    private readonly MeterListener listener = new();
    private readonly ConcurrentQueue<TelemetryMeasure> measurements = new();
    private readonly ConcurrentDictionary<string, double[]> advice = new();

    internal MetricCollector() {
        this.listener.InstrumentPublished = (instrument, subscribed) => {
            if (instrument.Meter.Name != FakturoidTelemetry.MeterName) return;
            if (instrument is Histogram<double> histogram) this.advice[instrument.Name] = ReadBuckets(histogram);
            subscribed.EnableMeasurementEvents(instrument);
        };
        this.listener.SetMeasurementEventCallback<double>((instrument, value, tags, state) => this.Add(instrument, value, tags));
        this.listener.SetMeasurementEventCallback<long>((instrument, value, tags, state) => this.Add(instrument, value, tags));
        this.listener.Start();
    }

    internal TelemetryMeasure[] Measurements => this.measurements.ToArray();

    internal IReadOnlyDictionary<string, double[]> Advice => this.advice;

    internal TelemetryMeasure[] Of(string instrument) => this.Measurements.Where(m => m.Instrument == instrument).ToArray();

    public void Dispose() => this.listener.Dispose();

    private void Add(Instrument instrument, double value, ReadOnlySpan<KeyValuePair<string, object>> tags) {
        this.measurements.Enqueue(new TelemetryMeasure(instrument.Name, instrument.Unit, value, tags.ToArray()));
    }

    // InstrumentAdvice is public on Instrument<T> in .NET 9 and later; DiagnosticSource 9.0.4 on netstandard2.0 has it as an internal property.
    private static double[] ReadBuckets(Histogram<double> histogram) {
        var property = typeof(Instrument<double>).GetProperty("Advice", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var advice = property?.GetValue(histogram) as InstrumentAdvice<double>;
        return advice?.HistogramBucketBoundaries?.ToArray();
    }
}

/// <summary>
/// The spans and the measurements of the library together.
/// </summary>
internal sealed class TelemetryCollector : IDisposable {
    private readonly ActivityCollector activities = new();
    private readonly MetricCollector metrics = new();

    internal Activity[] Spans => this.activities.Own;

    internal TelemetryMeasure[] Measurements => this.metrics.Measurements;

    internal IReadOnlyDictionary<string, double[]> Advice => this.metrics.Advice;

    public void Dispose() {
        this.activities.Dispose();
        this.metrics.Dispose();
    }
}
