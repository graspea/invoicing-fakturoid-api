namespace Altairis.Fakturoid.Client;

/// <summary>
/// What the telemetry may record beyond the operational attributes. <see cref="FakturoidTelemetry.UseOpenTelemetry"/> copies the values.
/// </summary>
public sealed class FakturoidTelemetryOptions {

    /// <summary>
    /// Gets or sets whether operation spans carry the account name (the slug) as <c>fakturoid.account</c>. The default is false. Metrics never carry it.
    /// </summary>
    public bool RecordAccountName { get; set; }
}
