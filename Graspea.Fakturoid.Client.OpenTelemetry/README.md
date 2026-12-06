# Graspea.Fakturoid.Client.OpenTelemetry

Traces and metrics for [Graspea.Fakturoid.Client](https://github.com/graspea/invoicing-fakturoid-api), through `System.Diagnostics`. It has no dependency on any OpenTelemetry package, and nothing is recorded until you switch it on. It depends on exactly the same version of Graspea.Fakturoid.Client, so upgrade both packages together.

```csharp
var options = new FakturoidContextOptions {
	AccountName = "example-account",
	ClientId = "example-client-id",
	ClientSecretProvider = () => Environment.GetEnvironmentVariable("EXAMPLE_FAKTUROID_SECRET"),
	UserAgent = "ExampleApp (dev@example.com)",
}.UseOpenTelemetry();

services.AddOpenTelemetry()
	.WithTracing(tracing => tracing.AddSource(FakturoidTelemetry.SourceName))
	.WithMetrics(metrics => metrics.AddMeter(FakturoidTelemetry.MeterName));
```

- One INTERNAL span per API operation and per token request the operation leads. HTTP attempts are the spans of `HttpClient`, below ours.
- Four instruments: `fakturoid.client.operation.duration`, `fakturoid.client.operation.retries`, `fakturoid.client.token.request.duration` and `fakturoid.client.token_cache.errors`.
- Span names, attributes and metric tags are templates and fixed values. Entity IDs, paths, query values, headers, bodies and secrets are never recorded. The account name goes on operation spans only, with `new FakturoidTelemetryOptions { RecordAccountName = true }`, and never on metrics.

See the [main README](https://github.com/graspea/invoicing-fakturoid-api#readme) of the library for the details.
