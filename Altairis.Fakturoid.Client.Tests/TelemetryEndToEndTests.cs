#if NET
using System.Diagnostics;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// OTEL-05 end to end: the OpenTelemetry SDK with its in-memory exporter collects what the add-on emits. Only the .NET 10 host runs it,
/// because the SDK packages are test-only and not referenced for .NET Framework.
/// </summary>
[TestClass]
public sealed class TelemetryEndToEndTests : TestBase {

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_EndToEnd_SdkCollectsSpansAndMetrics_WithTheAdvisedBuckets() {
        var spans = new List<Activity>();
        var metrics = new List<Metric>();
        var served = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken || Interlocked.Increment(ref served) > 1 ? null : FakeHandler.Json(503)) };
        using (var tracing = Sdk.CreateTracerProviderBuilder().AddSource(FakturoidTelemetry.SourceName).AddInMemoryExporter(spans).Build())
        using (var measuring = Sdk.CreateMeterProviderBuilder().AddMeter(FakturoidTelemetry.MeterName).AddInMemoryExporter(metrics).Build()) {
            using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
            await context.GetAccountInfoAsync().Within();
            Assert.IsTrue(tracing.ForceFlush(10000));
            Assert.IsTrue(measuring.ForceFlush(10000));
        }

        Assert.AreEqual(2, spans.Count, "One operation span and one token request span.");
        Assert.IsTrue(spans.Any(s => s.DisplayName == "GET account.json" && s.Source.Name == FakturoidTelemetry.SourceName));
        Assert.IsTrue(spans.Any(s => s.DisplayName == "POST oauth/token" && s.ParentId != null));

        // The exporter adds the metrics of every export (the flush, and the one at disposal); the last of a name is the cumulative state.
        Metric Last(string name) => metrics.Last(m => m.Name == name);
        var duration = Last("fakturoid.client.operation.duration");
        Assert.AreEqual("s", duration.Unit);
        var retries = Last("fakturoid.client.operation.retries");
        Assert.AreEqual("{retry}", retries.Unit);
        Assert.IsTrue(metrics.Any(m => m.Name == "fakturoid.client.token.request.duration"));
        AssertBuckets(duration, new double[] { 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10, 30, 60, 120 });
        AssertBuckets(Last("fakturoid.client.token.request.duration"), new double[] { 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10, 30 });
    }

    private static void AssertBuckets(Metric metric, double[] expected) {
        var points = new List<double[]>();
        foreach (var point in metric.GetMetricPoints()) {
            var bounds = new List<double>();
            foreach (var bucket in point.GetHistogramBuckets()) bounds.Add(bucket.ExplicitBound);
            points.Add(bounds.ToArray());
        }
        Assert.IsNotEmpty(points, metric.Name);
        foreach (var bounds in points) {
            // The last bucket is the overflow one, with an infinite bound.
            Assert.IsTrue(double.IsPositiveInfinity(bounds[^1]), metric.Name);
            CollectionAssert.AreEqual(expected, bounds.Take(bounds.Length - 1).ToArray(), metric.Name);
        }
    }
}
#endif
