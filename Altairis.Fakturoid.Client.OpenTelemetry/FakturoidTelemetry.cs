namespace Altairis.Fakturoid.Client;

/// <summary>
/// Traces and metrics of Graspea.Fakturoid.Client through System.Diagnostics; collect them with <c>AddSource(SourceName)</c> and <c>AddMeter(MeterName)</c>.
/// </summary>
public static class FakturoidTelemetry {

    /// <summary>
    /// The name of the <see cref="System.Diagnostics.ActivitySource"/> that the spans come from.
    /// </summary>
    public const string SourceName = "Graspea.Fakturoid.Client";

    /// <summary>
    /// The name of the <see cref="System.Diagnostics.Metrics.Meter"/> that the instruments belong to.
    /// </summary>
    public const string MeterName = "Graspea.Fakturoid.Client";

    /// <summary>
    /// Observes the calls made with these options: one span per operation and per led token request, and the metrics. Call it before the context is created,
    /// because the context copies the options. A second call replaces the observer this method set before.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="telemetry">What may be recorded beyond the operational attributes; null records no account name. The values are copied.</param>
    /// <returns>The same options.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="InvalidOperationException">The options already have an observer that is not this package's.</exception>
    public static FakturoidContextOptions UseOpenTelemetry(this FakturoidContextOptions options, FakturoidTelemetryOptions telemetry = null) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        if (options.Observer != null && options.Observer is not FakturoidTelemetryObserver) {
            throw new InvalidOperationException("The options already have an observer that is not the one of this package.");
        }
        options.Observer = new FakturoidTelemetryObserver(telemetry?.RecordAccountName ?? false);
        return options;
    }
}
