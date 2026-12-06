using System.Diagnostics;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// OTEL-01, OTEL-03 and OTEL-04 on the add-on: what <c>UseOpenTelemetry</c> turns the observer's hooks into. The collectors listen process-wide,
/// which <c>[assembly: DoNotParallelize]</c> already allows for.
/// </summary>
[TestClass]
public sealed class TelemetryAddOnTests : TestBase {

    private const string Slug = "slug-7e3b";

    [TestMethod]
    [TestCategory("OTEL-01")]
    public async Task OTEL_01_NotEnabled_NothingIsRecorded() {
        using var collector = new TelemetryCollector();
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake());
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(0, collector.Spans.Length);
        Assert.AreEqual(0, collector.Measurements.Length);
    }

    [TestMethod]
    [TestCategory("OTEL-01")]
    public async Task OTEL_01_EnabledWithoutListener_NoActivityAndCallsSucceed() {
        Activity inside = null;
        var handler = new FakeHandler { Script = (r, ct) => { inside = Activity.Current; return Task.FromResult<HttpResponseMessage>(null); } };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
        var before = Activity.Current;
        await context.GetAccountInfoAsync().Within();
        Assert.IsNull(inside);
        Assert.AreSame(before, Activity.Current);
    }

    [TestMethod]
    [TestCategory("OTEL-01")]
    public async Task OTEL_01_EnabledAndListening_OneSpanPerOperationAndOnePerLedTokenRequest() {
        using var collector = new TelemetryCollector();
        var handler = new FakeHandler();
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
        await context.GetAccountInfoAsync().Within();
        await context.GetAccountInfoAsync().Within();

        var spans = collector.Spans.ToArray();
        var operations = spans.Where(s => s.GetTagItem("fakturoid.operation") != null).ToArray();
        var tokens = spans.Where(s => s.GetTagItem("fakturoid.token.grant_type") != null).ToArray();
        Assert.AreEqual(2, operations.Length);
        Assert.AreEqual(1, tokens.Length, "Only the first call led a token request.");
        Assert.IsTrue(spans.All(s => s.Kind == ActivityKind.Internal && s.Status == ActivityStatusCode.Unset && s.StatusDescription == null));
        Assert.IsTrue(spans.All(s => s.Events.Count() == 0 && s.Links.Count() == 0));
        Assert.AreEqual("GET account.json", operations[0].DisplayName);
        Assert.AreEqual("GET", operations[0].GetTagItem("http.request.method"));
        Assert.AreEqual(200, operations[0].GetTagItem("http.response.status_code"));
        Assert.IsNull(operations[0].GetTagItem("fakturoid.account"));
        Assert.AreEqual("POST oauth/token", tokens[0].DisplayName);
        Assert.IsNull(tokens[0].GetTagItem("fakturoid.operation"));
        Assert.AreEqual("client_credentials", tokens[0].GetTagItem("fakturoid.token.grant_type"));
        Assert.AreEqual(200, tokens[0].GetTagItem("http.response.status_code"));
        Assert.IsTrue(operations.Any(o => o.Id == tokens[0].ParentId), "The token request is a child of the operation that leads it.");
        Assert.IsNull(Activity.Current);
    }

    [TestMethod]
    [TestCategory("OTEL-03")]
    public async Task OTEL_03_AccountNameOnlyOnOperationSpansAndOnlyWhenAsked() {
        foreach (var record in new[] { false, true }) {
            using var collector = new TelemetryCollector();
            using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => {
                o.AccountName = Slug;
                o.UseOpenTelemetry(new FakturoidTelemetryOptions { RecordAccountName = record });
            }));
            await context.GetAccountInfoAsync().Within();

            var spans = collector.Spans.ToArray();
            var named = spans.Where(s => Equals(s.GetTagItem("fakturoid.account"), Slug)).ToArray();
            Assert.AreEqual(record ? 1 : 0, named.Length);
            if (record) Assert.IsNotNull(named[0].GetTagItem("fakturoid.operation"), "The slug is on the operation span.");
            Assert.IsTrue(spans.All(s => s.DisplayName.IndexOf(Slug, StringComparison.Ordinal) < 0 && s.DisplayName.IndexOf('?') < 0));
            Assert.IsTrue(collector.Measurements.All(m => m.Tags.All(t => !Equals(t.Key, "fakturoid.account") && !(t.Value is string v && (v.Contains(Slug) || v.Contains('?'))))), "Metrics never carry the account.");
        }
    }

    [TestMethod]
    [TestCategory("OTEL-03")]
    public async Task OTEL_03_TagKeysAreTheAllowList() {
        var allowed = new HashSet<string> {
            "fakturoid.operation", "http.request.method", "fakturoid.event", "fakturoid.account", "http.response.status_code", "fakturoid.retry_count", "fakturoid.token_refused",
            "error.type", "fakturoid.failure.cause", "fakturoid.canceled", "fakturoid.token.grant_type", "fakturoid.token.abandoned", "fakturoid.retry.delay_source", "fakturoid.token_cache.operation",
        };
        using var collector = new TelemetryCollector();
        var served = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : Interlocked.Increment(ref served) == 1 ? FakeHandler.Json(503) : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry(new FakturoidTelemetryOptions { RecordAccountName = true })));
        await context.GetAccountInfoAsync().Within();
        var tags = collector.Spans.SelectMany(s => s.TagObjects.Select(t => t.Key)).Concat(collector.Measurements.SelectMany(m => m.Tags.Select(t => t.Key))).ToArray();
        Assert.IsTrue(tags.Length > 0);
        CollectionAssert.IsSubsetOf(tags.Distinct().ToArray(), allowed.ToArray());
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_RetriedThenSuccessful_IsUnsetWithRetryCount_AndCountsRetries() {
        using var collector = new TelemetryCollector();
        var served = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : Interlocked.Increment(ref served) <= 2 ? FakeHandler.Json(503) : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
        await context.GetAccountInfoAsync().Within();

        var operation = collector.Spans.Single(s => s.GetTagItem("fakturoid.operation") != null);
        Assert.AreEqual(ActivityStatusCode.Unset, operation.Status);
        Assert.AreEqual(2, operation.GetTagItem("fakturoid.retry_count"));
        Assert.IsNull(operation.GetTagItem("error.type"));
        Assert.IsNull(operation.GetTagItem("fakturoid.failure.cause"));

        var retries = collector.Measurements.Where(m => m.Instrument == "fakturoid.client.operation.retries").ToArray();
        Assert.AreEqual(2, retries.Length);
        Assert.IsTrue(retries.All(m => m.Value == 1 && Tag(m, "error.type") == "503" && Tag(m, "fakturoid.retry.delay_source") == "back_off" && Tag(m, "fakturoid.operation") == "GET account.json"));
        var duration = collector.Measurements.Single(m => m.Instrument == "fakturoid.client.operation.duration");
        Assert.IsNull(Tag(duration, "error.type"));
        Assert.AreEqual("200", Tag(duration, "http.response.status_code"));
        Assert.AreEqual("s", duration.Unit);
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_FinalFailure_IsErrorWithoutDescriptionOrEvents() {
        using var collector = new TelemetryCollector();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(404, "{\"error\":\"free text 4f1c\"}")) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
        await Assert.ThrowsAsync<FakturoidException>(() => context.GetAccountInfoAsync().Within());

        var operation = collector.Spans.Single(s => s.GetTagItem("fakturoid.operation") != null);
        Assert.AreEqual(ActivityStatusCode.Error, operation.Status);
        Assert.IsNull(operation.StatusDescription);
        Assert.AreEqual("404", operation.GetTagItem("error.type"));
        Assert.AreEqual("not_retryable", operation.GetTagItem("fakturoid.failure.cause"));
        Assert.AreEqual(0, operation.Events.Count());
        var duration = collector.Measurements.Single(m => m.Instrument == "fakturoid.client.operation.duration");
        Assert.AreEqual("404", Tag(duration, "error.type"));
        Assert.AreEqual("not_retryable", Tag(duration, "fakturoid.failure.cause"));
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_CallerCancelled_IsUnsetCanceledAndNotMeasured() {
        using var collector = new TelemetryCollector();
        using var cancel = new CancellationTokenSource();
        var handler = new FakeHandler { Script = (r, ct) => { if (!r.IsToken) cancel.Cancel(); ct.ThrowIfCancellationRequested(); return Task.FromResult<HttpResponseMessage>(null); } };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
        await Assert.ThrowsAsync<OperationCanceledException>(() => context.GetAccountInfoAsync(cancel.Token).Within());

        var operation = collector.Spans.Single(s => s.GetTagItem("fakturoid.operation") != null);
        Assert.AreEqual(ActivityStatusCode.Unset, operation.Status);
        Assert.AreEqual(true, operation.GetTagItem("fakturoid.canceled"));
        Assert.IsNull(operation.GetTagItem("error.type"));
        Assert.AreEqual(0, collector.Measurements.Count(m => m.Instrument == "fakturoid.client.operation.duration"));
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_FailedTokenRequest_IsErrorOnItsSpanAndMeasured() {
        using var collector = new TelemetryCollector();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? FakeHandler.Json(503) : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => { o.MaxRetries = 0; o.UseOpenTelemetry(); }));
        await Assert.ThrowsAsync<FakturoidException>(() => context.GetAccountInfoAsync().Within());

        var token = collector.Spans.Single(s => s.GetTagItem("fakturoid.token.grant_type") != null);
        Assert.AreEqual(ActivityStatusCode.Error, token.Status);
        Assert.AreEqual("503", token.GetTagItem("error.type"));
        Assert.AreEqual(503, token.GetTagItem("http.response.status_code"));
        var measured = collector.Measurements.Single(m => m.Instrument == "fakturoid.client.token.request.duration");
        Assert.AreEqual("503", Tag(measured, "error.type"));
        Assert.AreEqual("client_credentials", Tag(measured, "fakturoid.token.grant_type"));
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_FailingTokenCache_CountsErrors() {
        using var collector = new TelemetryCollector();
        var cache = new RecordingCache { FailGet = true };
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => { o.AccessTokenCache = cache; o.UseOpenTelemetry(); }));
        await context.GetAccountInfoAsync().Within();

        var errors = collector.Measurements.Where(m => m.Instrument == "fakturoid.client.token_cache.errors").ToArray();
        Assert.IsTrue(errors.Length > 0);
        Assert.IsTrue(errors.All(m => m.Value == 1 && Tag(m, "fakturoid.token_cache.operation") != null && Tag(m, "error.type") != null));
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_UseOpenTelemetry_ReturnsOptions_ReplacesOwnObserver_RefusesForeignOne() {
        Assert.ThrowsExactly<ArgumentNullException>(() => FakturoidTelemetry.UseOpenTelemetry(null));
        var options = TestOptions.Fake();
        Assert.AreSame(options, options.UseOpenTelemetry());
        var first = options.Observer;
        Assert.IsNotNull(first);
        options.UseOpenTelemetry(new FakturoidTelemetryOptions { RecordAccountName = true });
        Assert.AreNotSame(first, options.Observer);

        var foreign = TestOptions.Fake(o => o.Observer = new FakturoidObserver2());
        Assert.ThrowsExactly<InvalidOperationException>(() => foreign.UseOpenTelemetry());
        Assert.IsInstanceOfType<FakturoidObserver2>(foreign.Observer);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_NoNamespaceOfTheAddOnEndsInOpenTelemetry() {
        var assembly = typeof(FakturoidTelemetry).Assembly;
        Assert.AreEqual("Graspea.Fakturoid.Client.OpenTelemetry", assembly.GetName().Name);
        // The compiler's own types (embedded attributes and the like) have other namespaces or none; the types of the add-on are all in the root namespace.
        var own = assembly.GetTypes().Where(t => t.Name.StartsWith("Fakturoid", StringComparison.Ordinal)).ToArray();
        Assert.IsTrue(own.Length >= 3);
        Assert.IsTrue(own.All(t => t.Namespace == "Altairis.Fakturoid.Client"));
        Assert.IsTrue(assembly.GetTypes().All(t => t.Namespace == null || !t.Namespace.EndsWith(".OpenTelemetry", StringComparison.Ordinal)));
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_PublicSurfaceOfTheAddOn() {
        var names = typeof(FakturoidTelemetry).Assembly.GetExportedTypes().Select(t => t.FullName).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        CollectionAssert.AreEqual(new[] { "Altairis.Fakturoid.Client.FakturoidTelemetry", "Altairis.Fakturoid.Client.FakturoidTelemetryOptions" }, names);
        Assert.AreEqual("Graspea.Fakturoid.Client", FakturoidTelemetry.SourceName);
        Assert.AreEqual("Graspea.Fakturoid.Client", FakturoidTelemetry.MeterName);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Histograms_CarryTheAdvisedBuckets() {
        using var collector = new TelemetryCollector();
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => o.UseOpenTelemetry()));
        await context.GetAccountInfoAsync().Within();
        var advice = collector.Advice;
        CollectionAssert.AreEqual(new double[] { 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10, 30, 60, 120 }, advice["fakturoid.client.operation.duration"]);
        CollectionAssert.AreEqual(new double[] { 0.01, 0.025, 0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10, 30 }, advice["fakturoid.client.token.request.duration"]);
    }

    private static string Tag(TelemetryMeasure measure, string key) => measure.Tag(key);

    private sealed class FakturoidObserver2 : FakturoidObserver { }
}
