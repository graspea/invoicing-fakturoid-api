using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Graspea.Fakturoid.Client.Tests;

/// <summary>
/// OTEL-03 to OTEL-06 on the add-on, beyond the basic cases of <see cref="TelemetryAddOnTests"/>: the LOG-01 scenario with spans and metrics,
/// the quiet retries, the parenting of the operation span on every run, and the absence of HTTP spans of our own.
/// </summary>
[TestClass]
public sealed class TelemetryRuleTests : TestBase {

    private const string Slug = "slug-7e3b";
    private const string EntityId = "731942";
    private const string Query = "needle-3c1d";

    private static readonly string[] OperationKeys = {
        "fakturoid.operation", "http.request.method", "fakturoid.event", "fakturoid.account", "http.response.status_code", "fakturoid.retry_count",
        "fakturoid.token_refused", "fakturoid.canceled", "error.type", "fakturoid.failure.cause",
    };

    private static readonly string[] TokenKeys = { "fakturoid.token.grant_type", "http.response.status_code", "fakturoid.token.abandoned", "error.type" };

    private static readonly Dictionary<string, string[]> InstrumentKeys = new() {
        ["fakturoid.client.operation.duration"] = new[] { "fakturoid.operation", "http.request.method", "fakturoid.event", "http.response.status_code", "error.type", "fakturoid.failure.cause" },
        ["fakturoid.client.operation.retries"] = new[] { "fakturoid.operation", "http.request.method", "fakturoid.event", "error.type", "fakturoid.retry.delay_source" },
        ["fakturoid.client.token.request.duration"] = new[] { "fakturoid.token.grant_type", "http.response.status_code", "error.type" },
        ["fakturoid.client.token_cache.errors"] = new[] { "fakturoid.token_cache.operation", "error.type" },
    };

    [TestMethod]
    [TestCategory("OTEL-03")]
    public async Task OTEL_03_Log01Scenario_NoIdentifierOrSecretInSpansAndMetrics() {
        foreach (var record in new[] { false, true }) {
            using var spans = new ActivityCollector();
            using var metrics = new MetricCollector();
            var telemetry = new FakturoidTelemetryOptions { RecordAccountName = record };
            FakturoidContextOptions Options(Action<FakturoidContextOptions> change = null) => TestOptions.Fake(o => {
                o.AccountName = Slug;
                o.MaxRetries = 1;
                change?.Invoke(o);
                o.UseOpenTelemetry(telemetry);
            });

            const string Code = "code-secret-8a1e";
            const string RefreshToken = "refresh-token-5b1c";
            var main = Options(o => o.RefreshToken = RefreshToken);
            var grant = Options(o => o.RefreshToken = RefreshToken);
            var tokenDown = Options();
            var exchange = Options();
            const string Rotated = "rotated-refresh-7d2f";
            const string HandlerFailure = "handover-store-down-4b8c";
            var rotating = Options(o => { o.RefreshToken = RefreshToken; o.OnRefreshTokenRotated = (rotation, ct) => Task.CompletedTask; });
            var failingHandover = Options(o => { o.RefreshToken = RefreshToken; o.OnRefreshTokenRotated = (rotation, ct) => throw new IOException(HandlerFailure + " " + rotation.RefreshToken + " " + Slug); });
            var accountless = Options(o => {
                o.RefreshToken = RefreshToken;
                o.AccountName = null;
            });
            var failingCache = Options(o => o.AccessTokenCache = new RecordingCache { FailGet = true, FailSet = true, FailRemove = true });
            var invalid = "{\"error\":\"invalid_grant\",\"error_description\":\"The grant of " + Slug + " " + EntityId + " is invalid.\"}";
            var refusedOnce = 0;
            var busyOnce = 0;
            var handler = new FakeHandler {
                Script = (r, ct) => Task.FromResult<HttpResponseMessage>(
                    r.IsToken && (r.ClientId == grant.ClientId || r.ClientId == exchange.ClientId) ? FakeHandler.Json(400, invalid)
                    : r.IsToken && r.ClientId == tokenDown.ClientId ? FakeHandler.Json(500, "{\"error\":\"server_error\"}")
                    : r.Uri.AbsolutePath.EndsWith("/r429.json", StringComparison.Ordinal) ? WithHeader(FakeHandler.Json(429, "{\"error\":\"limited\"}"), "Retry-After", "1")
                    : r.Uri.AbsolutePath.EndsWith("/denied.json", StringComparison.Ordinal) ? FakeHandler.Json(401, "{\"error\":\"unauthorized\"}")
                    : r.Uri.AbsolutePath.EndsWith("/s500.json", StringComparison.Ordinal) ? FakeHandler.Json(500, "{\"error\":\"server_error\"}")
                    : r.Uri.AbsolutePath.EndsWith("/gone.json", StringComparison.Ordinal) ? FakeHandler.Json(404, "{\"error\":\"No " + Slug + " " + EntityId + " " + Query + "\"}")
                    : r.Uri.Query.Contains("event=cancel") && Interlocked.Exchange(ref busyOnce, 1) == 0 ? WithHeader(FakeHandler.Json(429), "Retry-After", "1")
                    : r.Uri.AbsolutePath.EndsWith("/refused.json", StringComparison.Ordinal) && Interlocked.Exchange(ref refusedOnce, 1) == 0 ? FakeHandler.Json(401)
                    : null),
            };
            handler.RefreshTokenField = "\"" + Rotated + "\""; // A refresh answer carries a new refresh token; client credentials ignore it
            var thrown = new List<Exception>();
            async Task RunAsync(Func<Task> call) {
                var ex = await Wait.Catch(() => call().Within()).ConfigureAwait(false);
                if (ex != null) thrown.Add(ex);
            }

            using (var context = new FakturoidContext(handler, main)) {
                await RunAsync(() => context.GetAccountInfoAsync());
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "invoices/" + EntityId + ".json", null, default));
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "refused.json", null, default));
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "s500.json", null, default));
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "r429.json", null, default));
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "denied.json", null, default));
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "gone.json", null, default));
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "subjects/search.json?query=" + Query, null, default));
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Post, "invoices/" + EntityId + "/fire.json?event=lock", null, default));
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Post, "invoices/" + EntityId + "/fire.json?event=cancel", null, default));
                await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Post, "invoices/" + EntityId + "/fire.json?event=" + Query, null, default));
                await RunAsync(() => context.Invoices.DownloadPdfAsync(int.Parse(EntityId, CultureInfo.InvariantCulture)));
            }
            using (var withGrant = new FakturoidContext(handler, grant)) await RunAsync(() => withGrant.GetAccountInfoAsync());
            using (var down = new FakturoidContext(handler, tokenDown)) await RunAsync(() => down.GetAccountInfoAsync());
            using (var cache = new FakturoidContext(handler, failingCache)) await RunAsync(() => cache.GetAccountInfoAsync());
            using (var client = new HttpClient(handler)) await RunAsync(() => FakturoidContext.ExchangeAuthorizationCodeAsync(exchange, Code, "https://example.com/callback", client));

            // The calls of the OAuth gaps: a rotated refresh token handed over, a hand-over that fails, a revoke and a current-user call without an account
            using (var withHandler = new FakturoidContext(handler, rotating)) await RunAsync(() => withHandler.GetAccountInfoAsync());
            using (var failing = new FakturoidContext(handler, failingHandover)) await RunAsync(() => failing.GetAccountInfoAsync());
            using (var client = new HttpClient(handler)) {
                await RunAsync(() => FakturoidContext.RevokeRefreshTokenAsync(accountless, client));
                await RunAsync(() => FakturoidContext.GetCurrentUserAsync(accountless, client));
            }
            Assert.AreEqual(8, thrown.Count, "Eight calls of the scenario fail: " + string.Join("; ", thrown.Select(e => e.GetType().Name + ":" + e.Message)));

            // What a secret, an identifier or a query could be: everything the scenario knew.
            var forbidden = new List<string> { TestOptions.Secret, RefreshToken, Code, Query, EntityId, "fakturoid:token:", "dev@example.com", "example.com/callback", main.ClientId, grant.ClientId, tokenDown.ClientId, exchange.ClientId, failingCache.ClientId, rotating.ClientId, failingHandover.ClientId, accountless.ClientId, Rotated, HandlerFailure };
            forbidden.AddRange(handler.Requests.Where(r => r.Authorization != null).Select(r => r.Authorization.Substring(r.Authorization.IndexOf(' ') + 1)).Distinct());
            if (handler.LastToken != null) forbidden.Add(handler.LastToken);
            forbidden.Add(Slug);

            var own = spans.Own;
            var texts = new List<string>();
            foreach (var span in own) {
                texts.Add(span.DisplayName);
                texts.Add(span.OperationName);
                texts.Add(span.StatusDescription);
                texts.Add(span.Source.Name);
                foreach (var tag in span.TagObjects) {
                    texts.Add(tag.Key);
                    if (tag.Key != "fakturoid.account") texts.Add(Convert.ToString(tag.Value, CultureInfo.InvariantCulture));
                }
                Assert.AreEqual(0, span.Events.Count(), span.DisplayName);
                Assert.AreEqual(0, span.Links.Count(), span.DisplayName);
                Assert.AreEqual(0, span.Baggage.Count(), span.DisplayName);
            }
            foreach (var measure in metrics.Measurements) {
                texts.Add(measure.Instrument);
                foreach (var tag in measure.Tags) {
                    texts.Add(tag.Key);
                    texts.Add(Convert.ToString(tag.Value, CultureInfo.InvariantCulture));
                }
            }
            texts.RemoveAll(t => t == null);
            Assert.IsTrue(own.Length > 10 && metrics.Measurements.Length > 10);
            foreach (var secret in forbidden) Assert.IsFalse(texts.Any(t => t.Contains(secret)), "A span or metric holds " + secret + " (RecordAccountName " + record + ").");
            Assert.IsFalse(texts.Any(t => t.Contains('?')), "A span or metric carries a query string.");

            // The slug: only as fakturoid.account, on operation spans, and only when asked for; never on a metric.
            var accounts = own.SelectMany(s => s.TagObjects.Where(t => t.Key == "fakturoid.account").Select(t => new { Span = s, t.Value })).ToArray();
            if (record) {
                // A static call (the exchange of the code, the revoke, the current user) has no account on its span.
                var withoutAccount = spans.Operations.Where(o => o.GetTagItem("fakturoid.account") == null).ToArray();
                CollectionAssert.AreEquivalent(new[] { "POST oauth/token", "POST oauth/revoke", "GET user.json" }, withoutAccount.Select(o => o.DisplayName).ToArray());
                Assert.AreEqual(spans.Operations.Length - 3, accounts.Length);
                Assert.IsTrue(accounts.All(a => Equals(a.Value, Slug) && a.Span.GetTagItem("fakturoid.operation") != null));
            }
            else {
                Assert.IsEmpty(accounts);
            }
            Assert.IsFalse(metrics.Measurements.Any(m => m.Tags.Any(t => t.Key == "fakturoid.account")));

            // The tag keys equal the allow-list of the design: nothing else, and the scenario reaches every key it can.
            var operationKeys = spans.Operations.SelectMany(s => s.TagObjects.Select(t => t.Key)).Distinct().ToArray();
            var tokenKeys = spans.Tokens.SelectMany(s => s.TagObjects.Select(t => t.Key)).Distinct().ToArray();
            CollectionAssert.IsSubsetOf(operationKeys, OperationKeys);
            CollectionAssert.IsSubsetOf(tokenKeys, TokenKeys);
            var reachable = OperationKeys.Where(k => k != "fakturoid.canceled" && (record || k != "fakturoid.account")).ToArray();
            CollectionAssert.IsSubsetOf(reachable, operationKeys);
            CollectionAssert.IsSubsetOf(TokenKeys.Where(k => k != "fakturoid.token.abandoned").ToArray(), tokenKeys);
            Assert.AreEqual(own.Length, spans.Operations.Length + spans.Tokens.Length, "A span of neither kind.");
            foreach (var instrument in InstrumentKeys) {
                var measured = metrics.Of(instrument.Key);
                Assert.IsNotEmpty(measured, instrument.Key);
                var keys = measured.SelectMany(m => m.Tags.Select(t => t.Key)).Distinct().ToArray();
                CollectionAssert.IsSubsetOf(keys, instrument.Value);
                CollectionAssert.AreEquivalent(instrument.Value, keys, instrument.Key);
            }
            Assert.AreEqual(0, metrics.Measurements.Count(m => !InstrumentKeys.ContainsKey(m.Instrument)));
        }
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_RetriedThenSuccessful_WritesNoWarningToTheEventSource() {
        using var events = new EventCollector();
        using var spans = new ActivityCollector();
        var served = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : Interlocked.Increment(ref served) <= 2 ? FakeHandler.Json(503) : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
        await context.GetAccountInfoAsync().Within();
        Assert.IsFalse(events.Events.Any(e => e.Level <= System.Diagnostics.Tracing.EventLevel.Warning), string.Join("; ", events.Events.Select(e => e.ToString())));
        Assert.AreEqual(ActivityStatusCode.Unset, spans.Operations.Single().Status);
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_AllAttemptsFail_OneErrorSpanWithRetriesExhausted() {
        using var spans = new ActivityCollector();
        using var metrics = new MetricCollector();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(503)) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.MaxRetries = 3;
            o.UseOpenTelemetry();
        }));
        await Assert.ThrowsAsync<FakturoidException>(() => context.GetAccountInfoAsync().Within());

        Assert.AreEqual(4, handler.ApiRequests);
        var operation = spans.Operations.Single();
        Assert.AreEqual(ActivityStatusCode.Error, operation.Status);
        Assert.AreEqual("retries_exhausted", operation.GetTagItem("fakturoid.failure.cause"));
        Assert.AreEqual("503", operation.GetTagItem("error.type"));
        Assert.AreEqual(3, operation.GetTagItem("fakturoid.retry_count"));
        Assert.AreEqual(3, metrics.Of("fakturoid.client.operation.retries").Length);
        Assert.AreEqual("retries_exhausted", metrics.Of("fakturoid.client.operation.duration").Single().Tag("fakturoid.failure.cause"));
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_DelaySource_RetryAfterOrRateLimitReset() {
        foreach (var header in new[] { new[] { "Retry-After", "2", "retry_after" }, new[] { "X-RateLimit", "default;r=0;t=3", "rate_limit_reset" } }) {
            using var metrics = new MetricCollector();
            var served = 0;
            var handler = new FakeHandler {
                Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken || Interlocked.Increment(ref served) > 1 ? null : WithHeader(FakeHandler.Json(429), header[0], header[1])),
            };
            using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
            await context.GetAccountInfoAsync().Within();
            var retry = metrics.Of("fakturoid.client.operation.retries").Single();
            Assert.AreEqual(header[2], retry.Tag("fakturoid.retry.delay_source"));
            Assert.AreEqual("429", retry.Tag("error.type"));
        }
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_DelayLongerThanMaxRetryDelay_FailsWithDelayTooLongAndNoRetry() {
        using var spans = new ActivityCollector();
        using var metrics = new MetricCollector();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : WithHeader(FakeHandler.Json(429), "Retry-After", "10")) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.MaxRetryDelay = TimeSpan.FromSeconds(5);
            o.UseOpenTelemetry();
        }));
        await Assert.ThrowsAsync<FakturoidRateLimitException>(() => context.GetAccountInfoAsync().Within());
        var operation = spans.Operations.Single();
        Assert.AreEqual(ActivityStatusCode.Error, operation.Status);
        Assert.AreEqual("delay_too_long", operation.GetTagItem("fakturoid.failure.cause"));
        Assert.IsNull(operation.GetTagItem("fakturoid.retry_count"));
        Assert.IsEmpty(metrics.Of("fakturoid.client.operation.retries"));
        Assert.AreEqual("delay_too_long", metrics.Of("fakturoid.client.operation.duration").Single().Tag("fakturoid.failure.cause"));
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Parenting_OperationSpanIsCurrentInTheHandler_AndTheCallersActivityIsBack() {
        var scenarios = new (string Name, Func<FakturoidContext, Task> Call, bool Fails, int Operations)[] {
            ("json", c => c.GetAccountInfoAsync(), false, 1),
            ("download", c => c.Invoices.DownloadPdfAsync(5), false, 1),
            ("failing", c => c.GetAccountInfoAsync(), true, 1),
            ("paging", c => c.InboxFiles.SelectAsync(), false, 3),
        };
        foreach (var scenario in scenarios) {
            using var spans = new ActivityCollector();
            var seen = new List<Activity>();
            var pages = 0;
            var handler = new FakeHandler {
                Script = (r, ct) => {
                    lock (seen) seen.Add(Activity.Current);
                    if (r.IsToken) return Task.FromResult<HttpResponseMessage>(null);
                    if (scenario.Fails) return Task.FromResult<HttpResponseMessage>(FakeHandler.Json(404));
                    if (scenario.Name == "paging") return Task.FromResult<HttpResponseMessage>(FakeHandler.Json(200, Interlocked.Increment(ref pages) <= 2 ? "[{\"id\":1}]" : "[]"));
                    return Task.FromResult<HttpResponseMessage>(null);
                },
            };
            using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
            using var caller = new Activity("caller-" + scenario.Name).Start();
            Assert.AreSame(caller, Activity.Current);
            var error = await Wait.Catch(() => scenario.Call(context).Within());
            Assert.AreEqual(scenario.Fails, error != null, scenario.Name + ": " + error);
            Assert.AreSame(caller, Activity.Current, scenario.Name + ": the caller's activity is current again.");

            var operations = spans.Operations;
            Assert.AreEqual(scenario.Operations, operations.Length, scenario.Name);
            Assert.IsTrue(operations.All(o => o.ParentId == caller.Id), scenario.Name + ": the operation spans are siblings under the caller.");
            Assert.AreEqual(operations.Length, operations.Select(o => o.Id).Distinct().Count());
            Assert.AreEqual(1, spans.Tokens.Length, scenario.Name);
            Assert.AreEqual(operations[0].Id, spans.Tokens[0].ParentId, scenario.Name + ": the token request is a child of the operation that led it.");
            Assert.AreEqual(handler.Requests.Length, seen.Count);
            foreach (var (request, current) in handler.Requests.Zip(seen, (r, c) => (r, c))) {
                Assert.IsNotNull(current, scenario.Name + ": no current activity in the handler.");
                Assert.AreEqual(FakturoidTelemetry.SourceName, current.Source.Name);
                Assert.IsTrue(request.IsToken ? current.GetTagItem("fakturoid.token.grant_type") != null : current.GetTagItem("fakturoid.operation") != null, scenario.Name);
            }
            caller.Stop();
        }
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Parenting_SynchronousCompletion_StillParentsAndRestores() {
        using var spans = new ActivityCollector();
        var handler = new SynchronousHandler();
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UseOpenTelemetry()));
        // Warm token: nothing in the call after this one has to yield.
        await context.GetAccessTokenAsync().AsTask().Within();
        var tokens = spans.Tokens.Length;
        Assert.AreEqual(1, tokens);

        foreach (var fails in new[] { false, true }) {
            handler.Fails = fails;
            handler.Seen.Clear();
            using var caller = new Activity("caller").Start();
            var task = context.GetAccountInfoAsync();
            Assert.IsTrue(task.IsCompleted, "The call completes synchronously, or this test does not test that path.");
            Assert.AreSame(caller, Activity.Current, "The caller's activity is current when the call returns.");
            var error = await Wait.Catch(() => task.Within());
            Assert.AreEqual(fails, error != null);
            Assert.AreSame(caller, Activity.Current);

            var current = handler.Seen.Single();
            Assert.IsNotNull(current);
            Assert.AreEqual(FakturoidTelemetry.SourceName, current.Source.Name);
            Assert.AreEqual(caller.Id, current.ParentId);
            Assert.AreEqual(current.Id, spans.Operations.Last().Id);
            caller.Stop();
        }
        Assert.AreEqual(tokens, spans.Tokens.Length, "The warm token is not requested again.");
    }

    [TestMethod]
    [TestCategory("OTEL-06")]
    public async Task OTEL_06_NoHttpSpansOfOurOwn_OneClientSpanPerWireRequestBelowOurs() {
        using var server = new TestServer();
        using var spans = new ActivityCollector(FakturoidTelemetry.SourceName, "System.Net.Http");
        using var context = new FakturoidContext(TestOptions.For(server, o => o.UseOpenTelemetry()));
        await context.GetAccountInfoAsync().Within();
        await context.GetAccountInfoAsync().Within();

        var all = spans.Spans;
        var own = all.Where(s => s.Source.Name == FakturoidTelemetry.SourceName).ToArray();
        var http = all.Where(s => s.Source.Name == "System.Net.Http").ToArray();
        Assert.AreEqual(3, own.Length, "Two operations and one token request.");
        Assert.IsTrue(own.All(s => s.Kind == ActivityKind.Internal), "None of our spans is a CLIENT span.");
        Assert.AreEqual(3, server.Requests.Length);
#if NETFRAMEWORK
        // The documented gap: .NET Framework has no HttpClient instrumentation, so the wire requests have no span below ours.
        Assert.IsEmpty(http);
#else
        // One CLIENT span per wire request, every one a child of our operation or token span.
        Assert.AreEqual(server.Requests.Length, http.Length);
        Assert.IsTrue(http.All(s => s.Kind == ActivityKind.Client));
        Assert.IsTrue(http.All(s => own.Any(o => o.Id == s.ParentId)), "A System.Net.Http span is not below one of ours.");
        Assert.AreEqual(1, http.Count(s => spans.Tokens.Any(t => t.Id == s.ParentId)));
#endif
    }

#if NET9_0_OR_GREATER
    // The README says it: on .NET 9 and later the CLIENT span below ours has url.full with the account name and the record IDs in the path, and the query as "?*".
    [TestMethod]
    [TestCategory("OTEL-06")]
    public async Task OTEL_06_ClientSpanUrlFull_KeepsThePathWithAccountAndIds_AndRedactsTheQuery() {
        using var server = new TestServer {
            Script = r => r.IsToken ? null : r.Path.EndsWith("/search.json", StringComparison.Ordinal) ? TestReply.Json(HttpStatusCode.OK, "[]") : null,
        };
        using var spans = new ActivityCollector("System.Net.Http");
        using var context = new FakturoidContext(TestOptions.For(server, o => {
            o.AccountName = Slug;
            o.UseOpenTelemetry();
        }));
        await context.Subjects.SearchAsync(Query).Within();
        await context.Subjects.SelectSingleAsync(int.Parse(EntityId, CultureInfo.InvariantCulture)).Within();

        var urls = spans.Spans.Select(s => (string)s.GetTagItem("url.full")).ToArray();
        Assert.IsTrue(urls.Any(u => u.EndsWith("/accounts/" + Slug + "/subjects/search.json?*", StringComparison.Ordinal)), string.Join("; ", urls));
        Assert.IsTrue(urls.Any(u => u.EndsWith("/accounts/" + Slug + "/subjects/" + EntityId + ".json", StringComparison.Ordinal)), string.Join("; ", urls));
        Assert.IsFalse(urls.Any(u => u.Contains(Query, StringComparison.Ordinal)), "The query value is in url.full.");
    }
#endif

    private static HttpResponseMessage WithHeader(HttpResponseMessage response, string name, string value) {
        response.Headers.TryAddWithoutValidation(name, value);
        return response;
    }

    /// <summary>
    /// A handler that completes its task before it returns, and notes the current activity.
    /// </summary>
    private sealed class SynchronousHandler : HttpMessageHandler {
        internal List<Activity> Seen { get; } = new();

        internal bool Fails { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            if (request.RequestUri.AbsolutePath.EndsWith("/oauth/token", StringComparison.Ordinal)) {
                return Task.FromResult<HttpResponseMessage>(Respond(200, "{\"access_token\":\"tok-sync-1\",\"token_type\":\"Bearer\",\"expires_in\":7200}"));
            }
            this.Seen.Add(Activity.Current);
            return Task.FromResult<HttpResponseMessage>(this.Fails ? Respond(404, "{}") : Respond(200, "{\"name\":\"Acc\"}"));
        }

        // The content writes its bytes synchronously: the desktop HttpClient buffers a StringContent through an asynchronous stream write, and the call would not complete inline there.
        private static HttpResponseMessage Respond(int status, string json) => new((HttpStatusCode)status) { Content = new SyncJsonContent(json) };
    }

    private sealed class SyncJsonContent : HttpContent {
        private readonly byte[] bytes;

        internal SyncJsonContent(string json) {
            this.bytes = Encoding.UTF8.GetBytes(json);
            this.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
        }

        protected override Task SerializeToStreamAsync(Stream stream, TransportContext context) {
            stream.Write(this.bytes, 0, this.bytes.Length);
            return Task.FromResult(0);
        }

        protected override bool TryComputeLength(out long length) {
            length = this.bytes.Length;
            return true;
        }
    }
}
