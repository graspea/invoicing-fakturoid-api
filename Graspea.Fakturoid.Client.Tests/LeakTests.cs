#if NET
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Diagnostics.Tracing;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;

namespace Graspea.Fakturoid.Client.Tests;

/// <summary>
/// Canary regression test (OTEL-03, LOG-01): every secret, identifier and personal value that flows through the library carries the marker "canary" (or the digits 74242),
/// the add-on is wired in several modes, and every ActivityListener, MeterListener and EventListener capture of the library is searched for the markers.
/// Origin "ours" = source, meter and event source of this library; "observer" = the string properties of the observer payloads.
/// A second check holds the exception text of the token, exchange and revoke calls to the rule that the secrets the library sent never appear in it, even when the server repeats them.
/// </summary>
[TestClass]
public sealed class LeakTests : TestBase {
    private const string Account = "canaryacct";
    private const string Secret = "canary-client-secret-9z";
    private const string UserAgent = "CanaryUA (canary.contact@example.invalid)";
    private const string OurName = "Graspea.Fakturoid.Client";
    private const string OurEventSource = "Graspea-Fakturoid-Client";
    private static readonly string[] Markers = { "canary", "74242", "7424" };

    private static volatile string mode = "init";
    private static int clients;

    internal sealed record Cap(string Mode, string Origin, string Kind, string Where, string Value);

    private sealed class Collector : EventListener {
        internal static readonly ConcurrentQueue<Cap> Caps = new();
        private readonly ActivityListener activities;
        private readonly MeterListener meters = new();

        internal Collector() {
            this.activities = new ActivityListener {
                ShouldListenTo = _ => true,
                Sample = (ref ActivityCreationOptions<ActivityContext> o) => ActivitySamplingResult.AllDataAndRecorded,
                ActivityStopped = DumpActivity,
            };
            ActivitySource.AddActivityListener(this.activities);
            this.meters.InstrumentPublished = (instrument, listener) => {
                Add(Origin(instrument.Meter.Name), "meter-instrument", instrument.Meter.Name + "/" + instrument.Name, instrument.Unit + "|" + instrument.Description + "|meter-version=" + instrument.Meter.Version);
                foreach (var t in instrument.Meter.Tags ?? Array.Empty<KeyValuePair<string, object>>()) Add(Origin(instrument.Meter.Name), "meter-scope-tag", instrument.Meter.Name, t.Key + "=" + t.Value);
                listener.EnableMeasurementEvents(instrument);
            };
            this.meters.SetMeasurementEventCallback<byte>((i, v, t, s) => Measure(i, v, t));
            this.meters.SetMeasurementEventCallback<short>((i, v, t, s) => Measure(i, v, t));
            this.meters.SetMeasurementEventCallback<int>((i, v, t, s) => Measure(i, v, t));
            this.meters.SetMeasurementEventCallback<long>((i, v, t, s) => Measure(i, v, t));
            this.meters.SetMeasurementEventCallback<float>((i, v, t, s) => Measure(i, v, t));
            this.meters.SetMeasurementEventCallback<double>((i, v, t, s) => Measure(i, v, t));
            this.meters.SetMeasurementEventCallback<decimal>((i, v, t, s) => Measure(i, v, t));
            this.meters.Start();
        }

        private static string Origin(string name) => name == OurName || name == OurEventSource ? "ours" : "other:" + name;

        internal static void Add(string origin, string kind, string where, string value) => Caps.Enqueue(new Cap(mode, origin, kind, where, value));

        private static void Measure<T>(Instrument instrument, T value, ReadOnlySpan<KeyValuePair<string, object>> tags) where T : struct {
            var origin = Origin(instrument.Meter.Name);
            var where = instrument.Meter.Name + "/" + instrument.Name;
            Add(origin, "measurement", where, Convert.ToString(value, CultureInfo.InvariantCulture));
            foreach (var t in tags) Add(origin, "measurement-tag", where + "#" + t.Key, Convert.ToString(t.Value, CultureInfo.InvariantCulture));
        }

        private static void DumpActivity(Activity a) {
            var origin = Origin(a.Source.Name);
            var where = a.Source.Name + "/" + a.DisplayName;
            Add(origin, "span-name", where, a.DisplayName + "|op=" + a.OperationName + "|kind=" + a.Kind + "|source-version=" + a.Source.Version);
            Add(origin, "span-status", where, a.Status + "|" + a.StatusDescription);
            foreach (var t in a.TagObjects) Add(origin, "span-tag", where + "#" + t.Key, Convert.ToString(t.Value, CultureInfo.InvariantCulture));
            foreach (var e in a.Events) {
                Add(origin, "span-event", where + "#event", e.Name);
                foreach (var t in e.Tags) Add(origin, "span-event-tag", where + "#event:" + e.Name + "#" + t.Key, Convert.ToString(t.Value, CultureInfo.InvariantCulture));
            }
            foreach (var l in a.Links) {
                Add(origin, "span-link", where + "#link", l.Context.TraceId.ToString());
                foreach (var t in l.Tags ?? Array.Empty<KeyValuePair<string, object>>()) Add(origin, "span-link-tag", where + "#link#" + t.Key, Convert.ToString(t.Value, CultureInfo.InvariantCulture));
            }
            foreach (var b in a.Baggage) Add(origin, "span-baggage", where + "#" + b.Key, b.Value);
            if (a.TraceStateString != null) Add(origin, "span-tracestate", where, a.TraceStateString);
        }

        protected override void OnEventSourceCreated(EventSource eventSource) {
            if (eventSource.Name == OurEventSource) this.EnableEvents(eventSource, EventLevel.Verbose);
        }

        protected override void OnEventWritten(EventWrittenEventArgs e) {
            var origin = Origin(e.EventSource.Name);
            var names = e.PayloadNames;
            for (var i = 0; e.Payload != null && i < e.Payload.Count; i++) {
                Add(origin, "event-payload", e.EventSource.Name + "/" + e.EventName + "#" + (names != null && i < names.Count ? names[i] : i.ToString(CultureInfo.InvariantCulture)), Convert.ToString(e.Payload[i], CultureInfo.InvariantCulture));
            }
            if (e.Payload == null || e.Payload.Count == 0) Add(origin, "event-payload", e.EventSource.Name + "/" + e.EventName, "(no payload)");
            Add(origin, "event-message", e.EventSource.Name + "/" + e.EventName, e.Message ?? "");
        }

        public override void Dispose() {
            this.activities.Dispose();
            this.meters.Dispose();
            base.Dispose();
        }
    }

    /// <summary>
    /// Forwards to the add-on's observer and records every public property of every payload, by reflection, so a property added later is covered too.
    /// </summary>
    private sealed class AuditObserver : FakturoidObserver {
        private readonly FakturoidObserver inner;

        internal AuditObserver(FakturoidObserver inner) {
            this.inner = inner;
        }

        private static void Dump(string hook, object payload) {
            foreach (var p in payload.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)) {
                var value = p.GetValue(payload);
                if (value is Exception ex) Collector.Add("observer-error", "payload", hook + "." + p.Name, ex.GetType().FullName + ": " + ex.Message);
                else Collector.Add("observer", "payload", hook + "." + p.Name, Convert.ToString(value, CultureInfo.InvariantCulture));
            }
        }

        public override object OperationStarting(FakturoidOperation operation) { Dump("OperationStarting", operation); return this.inner.OperationStarting(operation); }

        public override void RetryScheduled(FakturoidOperation operation, object state, FakturoidRetry retry) { Dump("RetryScheduled.operation", operation); Dump("RetryScheduled.retry", retry); this.inner.RetryScheduled(operation, state, retry); }

        public override void OperationEnded(FakturoidOperation operation, object state) { Dump("OperationEnded", operation); this.inner.OperationEnded(operation, state); }

        public override object TokenRequestStarting(FakturoidTokenRequest request) { Dump("TokenRequestStarting", request); return this.inner.TokenRequestStarting(request); }

        public override void TokenRequestEnded(FakturoidTokenRequest request, object state) { Dump("TokenRequestEnded", request); this.inner.TokenRequestEnded(request, state); }

        public override void TokenCacheFailed(FakturoidTokenCacheFailure failure) { Dump("TokenCacheFailed", failure); this.inner.TokenCacheFailed(failure); }
    }

    private sealed class ThrowingObserver : FakturoidObserver {
        public override object OperationStarting(FakturoidOperation operation) => throw new InvalidOperationException("CANARY_OBSERVER_THROW_STARTING");

        public override void RetryScheduled(FakturoidOperation operation, object state, FakturoidRetry retry) => throw new InvalidOperationException("CANARY_OBSERVER_THROW_RETRY");

        public override void OperationEnded(FakturoidOperation operation, object state) => throw new InvalidOperationException("CANARY_OBSERVER_THROW_ENDED");

        public override object TokenRequestStarting(FakturoidTokenRequest request) => throw new InvalidOperationException("CANARY_OBSERVER_THROW_TOKEN_STARTING");

        public override void TokenRequestEnded(FakturoidTokenRequest request, object state) => throw new InvalidOperationException("CANARY_OBSERVER_THROW_TOKEN_ENDED");

        public override void TokenCacheFailed(FakturoidTokenCacheFailure failure) => throw new InvalidOperationException("CANARY_OBSERVER_THROW_CACHE");
    }

    private const string PersonJson = "\"name\":\"CANARY_NAME Jan Novak\",\"full_name\":\"CANARY_FULLNAME\",\"email\":\"canary.email@example.invalid\",\"street\":\"CANARY_STREET 1\",\"city\":\"CANARY_CITY\",\"zip\":\"74242\",\"registration_no\":\"CANARY_REGNO_74242\",\"iban\":\"CZ74242CANARYIBAN\",\"bank_account\":\"CANARY_BANKACC\",\"private_note\":\"CANARY_NOTE secret remark\"";

    private static string Subject(int id) => "{\"id\":" + id + "," + PersonJson + "}";

    private static string Invoice(int id) => "{\"id\":" + id + ",\"number\":\"CANARY_NUMBER_74242\",\"client_name\":\"CANARY_CLIENT_NAME\",\"client_street\":\"CANARY_CLIENT_STREET\",\"client_registration_no\":\"CANARY_CLIENT_REGNO\",\"note\":\"CANARY_INVOICE_NOTE\",\"subject_id\":7424243,\"lines\":[{\"name\":\"CANARY_LINE\",\"unit_price\":\"100.0\",\"quantity\":\"1\"}]}";

    private static HttpResponseMessage Ok(string json) => FakeHandler.Json(200, json);

    private static HttpResponseMessage TokenOk(FakeRequest r) {
        var refresh = r.Body != null && r.Body.Contains("refresh_token", StringComparison.Ordinal) || r.Body != null && r.Body.Contains("authorization_code", StringComparison.Ordinal);
        var n = Interlocked.Increment(ref clients);
        return Ok("{\"access_token\":\"CANARY_ACCESS_TOKEN_" + n + "\",\"token_type\":\"Bearer\",\"expires_in\":7200" + (refresh ? ",\"refresh_token\":\"CANARY_REFRESH_TOKEN_ROTATED_" + n + "\"" : "") + "}");
    }

    private static FakeHandler Handler(Func<FakeRequest, int, HttpResponseMessage> api, Func<FakeRequest, HttpResponseMessage> token = null) {
        var seen = 0;
        return new FakeHandler { Script = (r, ct) => Task.FromResult(r.IsToken ? (token ?? TokenOk)(r) : api(r, Interlocked.Increment(ref seen))) };
    }

    private static async Task<HttpResponseMessage> Stall(FakeRequest r, int n, CancellationToken ct) {
        await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false);
        return null;
    }

    private static FakeHandler HandlerAsync(Func<FakeRequest, int, CancellationToken, Task<HttpResponseMessage>> api) {
        var seen = 0;
        return new FakeHandler { Script = (r, ct) => r.IsToken ? Task.FromResult(TokenOk(r)) : api(r, Interlocked.Increment(ref seen), ct) };
    }

    private static Action<FakturoidContextOptions> Observe;

    private static FakturoidContextOptions Options(Action<FakturoidContextOptions> change = null) => TestOptions.Fake(o => {
        o.AccountName = Account;
        o.ClientId = "CANARY_CLIENTID_" + Interlocked.Increment(ref clients);
        o.ClientSecret = Secret;
        o.UserAgent = UserAgent;
        Observe?.Invoke(o);
        change?.Invoke(o);
    });

    private static async Task Step(string name, Func<Task> body) {
        try {
            await body().ConfigureAwait(false);
            Collector.Add("exception", "outcome", name, "ok");
        } catch (Exception ex) {
            Collector.Add("exception", "outcome", name, ex.GetType().FullName + ": " + ex.Message);
            var inner = ex.InnerException;
            if (inner != null) Collector.Add("exception", "outcome-inner", name, inner.GetType().FullName + ": " + inner.Message);
            if (ex is FakturoidException fe) {
                Collector.Add("exception", "outcome-body", name, "Status=" + fe.StatusCode + " Body=" + fe.ResponseBody);
                Collector.Add("exception", "outcome-text", name, fe.ErrorCode + "|" + fe.ErrorDescription + "|" + string.Join(";", fe.Errors.Select(e => e.Key + "=" + e.Value)) + "|" + ex);
            }
        }
    }

    private static async Task RunScenarios(string label, Action<FakturoidContextOptions> observe) {
        mode = label;
        Observe = observe;

        // Success paths, list/get/create/update/delete/search/pdf/attachment/events/paging
        var okApi = Handler((r, n) => {
            var p = r.Uri.AbsolutePath;
            var q = r.Uri.Query;
            if (p.EndsWith("/subjects.json", StringComparison.Ordinal) && r.Method == "GET") return Ok(q.Contains("page=1", StringComparison.Ordinal) ? "[" + Subject(7424243) + "," + Subject(7424244) + "]" : "[]");
            if (p.EndsWith("/subjects/search.json", StringComparison.Ordinal)) return Ok(q.Contains("page=1", StringComparison.Ordinal) || !q.Contains("page=", StringComparison.Ordinal) ? "[" + Subject(7424243) + "]" : "[]");
            if (p.EndsWith("/invoices/search.json", StringComparison.Ordinal)) return Ok(q.Contains("page=1", StringComparison.Ordinal) || !q.Contains("page=", StringComparison.Ordinal) ? "[" + Invoice(7424242) + "]" : "[]");
            if (p.EndsWith("/invoices.json", StringComparison.Ordinal) && r.Method == "GET") return Ok(q.Contains("page=1", StringComparison.Ordinal) ? "[" + Invoice(7424242) + "]" : "[]");
            if (p.EndsWith("/subjects.json", StringComparison.Ordinal) && r.Method == "POST" && r.Body.Contains("CANARY_BADLOC", StringComparison.Ordinal)) { var c = Ok(""); c.StatusCode = HttpStatusCode.Created; c.Headers.Location = new Uri("https://fakturoid.invalid/api/v3/accounts/" + Account + "/subjects/CANARY_BADID.json"); return c; }
            if (p.EndsWith("/subjects.json", StringComparison.Ordinal) && r.Method == "POST") { var c = Ok(Subject(7424250)); c.StatusCode = HttpStatusCode.Created; c.Headers.Location = new Uri("https://fakturoid.invalid/api/v3/accounts/" + Account + "/subjects/7424250.json"); return c; }
            if (p.EndsWith("/invoices.json", StringComparison.Ordinal) && r.Method == "POST") { var c = Ok(Invoice(7424251)); c.StatusCode = HttpStatusCode.Created; c.Headers.Location = new Uri("https://fakturoid.invalid/api/v3/accounts/" + Account + "/invoices/7424251.json"); return c; }
            if (p.EndsWith("/fire.json", StringComparison.Ordinal)) return FakeHandler.Json(204, "");
            if (r.Method == "DELETE") return new TrackingResponse(HttpStatusCode.NoContent);
            if (p.EndsWith("/subjects/7424243.json", StringComparison.Ordinal)) return Ok(Subject(7424243));
            if (p.Contains("/invoices/", StringComparison.Ordinal) && p.EndsWith(".json", StringComparison.Ordinal)) return Ok(Invoice(7424242));
            if (p.EndsWith("/account.json", StringComparison.Ordinal)) return Ok("{\"name\":\"CANARY_ACCOUNT_NAME\",\"subdomain\":\"canaryacct\",\"email\":\"canary.account@example.invalid\",\"street\":\"CANARY_ACC_STREET\",\"registration_no\":\"CANARY_ACC_REGNO\"}");
            if (p.EndsWith(".pdf", StringComparison.Ordinal) || p.EndsWith("/download", StringComparison.Ordinal)) return new TrackingResponse(HttpStatusCode.OK) { Content = new ByteArrayContent(Encoding.UTF8.GetBytes("%PDF CANARY_PDF_CONTENT")) };
            return Ok("{}");
        });
        using (var ctx = new FakturoidContext(okApi, Options())) {
            await Step("account.get", () => ctx.GetAccountInfoAsync()).ConfigureAwait(false);
            await Step("token-only", async () => await ctx.GetAccessTokenAsync().ConfigureAwait(false)).ConfigureAwait(false);
            await Step("subjects.list(paged,query value)", () => ctx.Subjects.SelectAsync(customId: "CANARY_CUSTOMID_QUERYVALUE", createdSince: new DateTime(2026, 1, 1))).ConfigureAwait(false);
            await Step("subjects.get", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
            await Step("subjects.search", () => ctx.Subjects.SearchAsync("CANARY_SEARCH canary.email@example.invalid")).ConfigureAwait(false);
            await Step("subjects.search(page)", () => ctx.Subjects.SearchAsync(1, "CANARY_SEARCH_PAGE")).ConfigureAwait(false);
            await Step("subjects.create", () => ctx.Subjects.CreateAsync(new FakturoidSubject { Name = "CANARY_NAME", Email = "canary.email@example.invalid", Street = "CANARY_STREET", City = "CANARY_CITY", RegistrationNo = "CANARY_REGNO", Iban = "CZ74242CANARYIBAN", PrivateNote = "CANARY_NOTE" })).ConfigureAwait(false);
            await Step("subjects.create(bad Location)", () => ctx.Subjects.CreateAsync(new FakturoidSubject { Name = "CANARY_BADLOC" })).ConfigureAwait(false);
            await Step("subjects.update", () => ctx.Subjects.UpdateAsync(new FakturoidSubject { Id = 7424243, Name = "CANARY_NAME_UPD", PrivateNote = "CANARY_NOTE_UPD" })).ConfigureAwait(false);
            await Step("subjects.delete", () => ctx.Subjects.DeleteAsync(7424243)).ConfigureAwait(false);
            await Step("invoices.list(paged)", () => ctx.Invoices.SelectAsync(since: DateTimeOffset.UtcNow.AddDays(-3), number: "CANARY_NUMBER_QUERY", customId: "CANARY_CUSTOMID_INV")).ConfigureAwait(false);
            await Step("invoices.get", () => ctx.Invoices.SelectSingleAsync(7424242)).ConfigureAwait(false);
            await Step("invoices.search(query,tags)", () => ctx.Invoices.SearchAsync("CANARY_INVOICE_QUERY", new[] { "CANARY_TAG" })).ConfigureAwait(false);
            await Step("invoices.create", () => ctx.Invoices.CreateAsync(new FakturoidInvoice { SubjectId = 7424243, Note = "CANARY_INVOICE_NOTE", ClientName = "CANARY_CLIENT_NAME" })).ConfigureAwait(false);
            await Step("invoices.update", () => ctx.Invoices.UpdateAsync(new FakturoidInvoice { Id = 7424242, Note = "CANARY_INVOICE_NOTE_UPD" })).ConfigureAwait(false);
            await Step("invoices.pdf", () => ctx.Invoices.DownloadPdfAsync(7424242)).ConfigureAwait(false);
            await Step("invoices.pdf(stream)", async () => await ctx.Invoices.DownloadPdfAsync(7424242, new MemoryStream()).ConfigureAwait(false)).ConfigureAwait(false);
            await Step("invoices.attachment", () => ctx.Invoices.DownloadAttachment(7424242, 7424244)).ConfigureAwait(false);
            await Step("invoices.fire(cancel)", () => ctx.Invoices.Cancel(7424242)).ConfigureAwait(false);
            await Step("invoices.fire(mark sent)", () => ctx.Invoices.MarkAsSent(7424242)).ConfigureAwait(false);
            await Step("invoices.delete", () => ctx.Invoices.DeleteAsync(7424242)).ConfigureAwait(false);
        }

        // Failures of the API
        async Task Failing(string name, Func<FakeRequest, int, HttpResponseMessage> api, Action<FakturoidContextOptions> change = null, Func<FakturoidContext, Task> call = null, CancellationToken cancel = default) {
            using var ctx = new FakturoidContext(Handler(api), Options(change));
            await Step(name, () => (call ?? (c => c.Subjects.SelectSingleAsync(7424243)))(ctx)).ConfigureAwait(false);
        }
        var echo = "{\"error\":\"validation\",\"errors\":{\"name\":[\"CANARY_ECHO_NAME can't be blank\"],\"email\":[\"canary.email@example.invalid is invalid\"],\"iban\":[\"CZ74242CANARYIBAN invalid\"]},\"message\":\"CANARY_SERVER_MESSAGE\"}";
        await Failing("api.400", (r, n) => FakeHandler.Json(400, echo)).ConfigureAwait(false);
        await Failing("api.422(create)", (r, n) => FakeHandler.Json(422, echo), call: c => c.Subjects.CreateAsync(new FakturoidSubject { Name = "CANARY_NAME", Email = "canary.email@example.invalid" })).ConfigureAwait(false);
        await Failing("api.401(always)", (r, n) => FakeHandler.Json(401, "{\"error\":\"unauthorized\",\"error_description\":\"CANARY_401_DESC\"}")).ConfigureAwait(false);
        await Failing("api.401(once, then ok)", (r, n) => n == 1 ? FakeHandler.Json(401, "{\"error\":\"CANARY_401_ONCE\"}") : Ok(Subject(7424243))).ConfigureAwait(false);
        await Failing("api.403", (r, n) => FakeHandler.Json(403, "{\"error\":\"CANARY_403 forbidden for canary.email@example.invalid\"}")).ConfigureAwait(false);
        await Failing("api.404", (r, n) => FakeHandler.Json(404, "{\"error\":\"CANARY_404 subject 7424243 not found\"}")).ConfigureAwait(false);
        await Failing("api.429(retry-after then ok)", (r, n) => { if (n > 1) return Ok(Subject(7424243)); var x = FakeHandler.Json(429, "{\"error\":\"CANARY_429\"}"); x.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(2)); return x; }).ConfigureAwait(false);
        await Failing("api.429(retry-after too long)", (r, n) => { var x = FakeHandler.Json(429, "{\"error\":\"CANARY_429_LONG\"}"); x.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromHours(2)); return x; }).ConfigureAwait(false);
        await Failing("api.503(retries exhausted)", (r, n) => FakeHandler.Json(503, "<html>CANARY_503 upstream</html>")).ConfigureAwait(false);
        await Failing("api.500(write retry, then ok)", (r, n) => n < 3 ? FakeHandler.Json(500, "{\"error\":\"CANARY_500\"}") : Ok(Subject(7424250)), o => o.AllowWriteRetries = true, c => c.Subjects.UpdateAsync(new FakturoidSubject { Id = 7424243, Name = "CANARY_NAME" })).ConfigureAwait(false);
        await Failing("api.network-exception", (r, n) => throw new HttpRequestException("CANARY_HTTPEX connect failure to canaryacct 74242"), o => o.MaxRetries = 2).ConfigureAwait(false);
        await Failing("api.download 404", (r, n) => FakeHandler.Json(404, "{\"error\":\"CANARY_DL_404\"}"), call: c => c.Invoices.DownloadPdfAsync(7424242)).ConfigureAwait(false);

        // Timeout, operation timeout, cancellation
        using (var ctx = new FakturoidContext(HandlerAsync(Stall), Options(o => { o.AttemptTimeout = TimeSpan.FromMilliseconds(150); o.MaxRetries = 1; }))) {
            await Step("timeout(attempt)", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }
        using (var ctx = new FakturoidContext(HandlerAsync(Stall), Options(o => { o.OperationTimeout = TimeSpan.FromMilliseconds(200); o.AttemptTimeout = TimeSpan.FromSeconds(30); }))) {
            await Step("timeout(operation)", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }
        using (var ctx = new FakturoidContext(HandlerAsync(Stall), Options())) {
            using var cts = new CancellationTokenSource(150);
            await Step("cancellation(caller)", () => ctx.Subjects.SelectSingleAsync(7424243, cts.Token)).ConfigureAwait(false);
        }

        // Token endpoint, client credentials: success path is above; failures
        FakeHandler TokenFail(int status, string body) => Handler((r, n) => Ok(Subject(7424243)), r => FakeHandler.Json(status, body));
        using (var ctx = new FakturoidContext(TokenFail(401, "{\"error\":\"invalid_client\",\"error_description\":\"CANARY_INVALID_CLIENT_DESC client CANARY_CLIENTID rejected canary-client-secret-9z\"}"), Options())) {
            await Step("token.401 invalid_client", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
            await Step("token.401 invalid_client (GetAccessToken)", async () => await ctx.GetAccessTokenAsync().ConfigureAwait(false)).ConfigureAwait(false);
        }
        using (var ctx = new FakturoidContext(TokenFail(400, "{\"error\":\"invalid_grant\",\"error_description\":\"CANARY_INVALID_GRANT_DESC token CANARY_REFRESH_TOKEN_OLD revoked\"}"), Options(o => o.RefreshToken = "CANARY_REFRESH_TOKEN_OLD"))) {
            await Step("token.400 invalid_grant (refresh)", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }
        using (var ctx = new FakturoidContext(TokenFail(503, "CANARY_TOKEN_503_BODY"), Options())) {
            await Step("token.503", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }
        using (var ctx = new FakturoidContext(Handler((r, n) => Ok("{}"), r => Ok("{\"unexpected\":\"CANARY_TOKEN_UNUSABLE\"}")), Options())) {
            await Step("token.unusable", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }

        // Authorization code flow
        var flow = Handler((r, n) => r.Uri.AbsolutePath.EndsWith("/user.json", StringComparison.Ordinal) ? Ok("{\"id\":7424200,\"full_name\":\"CANARY_USER_NAME\",\"email\":\"canary.user@example.invalid\",\"default_account\":\"canaryacct\",\"accounts\":[{\"slug\":\"canaryacct\",\"name\":\"CANARY_ACCT_NAME\"}]}") : r.Uri.AbsolutePath.EndsWith("/oauth/revoke", StringComparison.Ordinal) ? Ok("") : Ok(Subject(7424243)));
        using (var http = new HttpClient(flow, false)) {
            await Step("code.exchange ok", async () => await FakturoidContext.ExchangeAuthorizationCodeAsync(Options(), "CANARY_AUTH_CODE", "https://app.example.invalid/cb?x=CANARY_REDIRECT", http).ConfigureAwait(false)).ConfigureAwait(false);
            await Step("user.current (refresh)", async () => await FakturoidContext.GetCurrentUserAsync(Options(o => o.RefreshToken = "CANARY_REFRESH_TOKEN_IN"), http).ConfigureAwait(false)).ConfigureAwait(false);
            await Step("user.current (no refresh)", async () => await FakturoidContext.GetCurrentUserAsync(Options(), http).ConfigureAwait(false)).ConfigureAwait(false);
        }
        using (var http = new HttpClient(Handler((r, n) => Ok("{}"), r => FakeHandler.Json(400, "{\"error\":\"invalid_grant\",\"error_description\":\"CANARY_CODE_EXPIRED CANARY_AUTH_CODE\"}")), false)) {
            await Step("code.exchange invalid_grant", async () => await FakturoidContext.ExchangeAuthorizationCodeAsync(Options(), "CANARY_AUTH_CODE", "https://app.example.invalid/cb", http).ConfigureAwait(false)).ConfigureAwait(false);
            await Step("user.current invalid_grant", async () => await FakturoidContext.GetCurrentUserAsync(Options(o => o.RefreshToken = "CANARY_REFRESH_TOKEN_IN"), http).ConfigureAwait(false)).ConfigureAwait(false);
        }
        using (var http = new HttpClient(Handler((r, n) => Ok("{}"), r => FakeHandler.Json(401, "{\"error\":\"invalid_client\",\"error_description\":\"CANARY_CODE_CLIENT\"}")), false)) {
            await Step("code.exchange 401", async () => await FakturoidContext.ExchangeAuthorizationCodeAsync(Options(), "CANARY_AUTH_CODE", "https://app.example.invalid/cb", http).ConfigureAwait(false)).ConfigureAwait(false);
        }
        using (var ctx = new FakturoidContext(flow, Options(o => o.RefreshToken = "CANARY_REFRESH_TOKEN_IN"))) {
            await Step("refresh.call (rotating refresh token)", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
            await Step("refresh.revoke ok", () => ctx.RevokeRefreshTokenAsync()).ConfigureAwait(false);
        }
        using (var ctx = new FakturoidContext(flow, Options(o => { o.RefreshToken = "CANARY_REFRESH_TOKEN_IN"; o.OnRefreshTokenRotated = (rotation, ct) => Task.CompletedTask; }))) {
            await Step("refresh.handover ok", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }
        using (var ctx = new FakturoidContext(flow, Options(o => { o.RefreshToken = "CANARY_REFRESH_TOKEN_IN"; o.OnRefreshTokenRotated = (rotation, ct) => throw new IOException("CANARY_HANDOVER_FAILURE " + rotation.RefreshToken + " canaryacct"); }))) {
            await Step("refresh.handover throws", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }
        using (var http = new HttpClient(flow, false)) {
            await Step("revoke.static ok", () => FakturoidContext.RevokeRefreshTokenAsync(Options(o => o.RefreshToken = "CANARY_REFRESH_TOKEN_IN"), http)).ConfigureAwait(false);
            await Step("revoke.static explicit flow", () => FakturoidContext.RevokeRefreshTokenAsync(Options(o => { o.OAuthFlow = FakturoidOAuthFlow.AuthorizationCode; o.RefreshToken = "CANARY_REFRESH_TOKEN_IN"; }), http)).ConfigureAwait(false);
            await Step("flow.mismatch (fails before any request)", () => FakturoidContext.RevokeRefreshTokenAsync(Options(o => o.OAuthFlow = FakturoidOAuthFlow.ClientCredentials), http)).ConfigureAwait(false);
        }
        using (var http = new HttpClient(Handler((r, n) => FakeHandler.Json(400, "{\"error\":\"invalid_grant\",\"error_description\":\"CANARY_REVOKE_ECHO CANARY_REFRESH_TOKEN_IN canary-client-secret-9z\"}")), false)) {
            await Step("revoke.static echo", () => FakturoidContext.RevokeRefreshTokenAsync(Options(o => o.RefreshToken = "CANARY_REFRESH_TOKEN_IN"), http)).ConfigureAwait(false);
        }
        var revokeFail = Handler((r, n) => r.Uri.AbsolutePath.EndsWith("/oauth/revoke", StringComparison.Ordinal) ? FakeHandler.Json(400, "{\"error\":\"CANARY_REVOKE_FAIL CANARY_REFRESH_TOKEN_IN\"}") : Ok(Subject(7424243)));
        using (var ctx = new FakturoidContext(revokeFail, Options(o => o.RefreshToken = "CANARY_REFRESH_TOKEN_IN"))) {
            await Step("refresh.revoke 400", () => ctx.RevokeRefreshTokenAsync()).ConfigureAwait(false);
        }

        // Token cache that throws with a canary message (the cache fails open); a 401 makes the library remove the token
        var cache = new RecordingCache { FailGet = true, FailSet = true, FailRemove = true, Failure = new IOException("CANARY_CACHE_FAILURE canaryacct") };
        using (var ctx = new FakturoidContext(Handler((r, n) => n == 1 ? FakeHandler.Json(401, "{}") : Ok(Subject(7424243))), Options(o => o.AccessTokenCache = cache))) {
            await Step("cache.failing", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }
    }

    private static async Task RunThrowingObserver() {
        mode = "throwing-observer";
        Observe = o => o.Observer = new ThrowingObserver();
        var cache = new RecordingCache { FailGet = true, FailSet = true, FailRemove = true, Failure = new IOException("CANARY_CACHE_FAILURE") };
        using (var ctx = new FakturoidContext(Handler((r, n) => n == 1 ? FakeHandler.Json(503, "{\"error\":\"CANARY_503\"}") : Ok(Subject(7424243))), Options(o => o.AccessTokenCache = cache))) {
            await Step("observer-throws.call", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }
        using (var ctx = new FakturoidContext(Handler((r, n) => FakeHandler.Json(404, "{}"), r => FakeHandler.Json(401, "{\"error\":\"CANARY_TOKEN\"}")), Options())) {
            await Step("observer-throws.token-fail", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        }
    }

    private static async Task RunRealTransport() {
        // The default transport (SocketsHttpHandler) against a loopback server: System.Net.Http emits its own spans, metrics and events here.
        mode = "real-transport";
        Observe = o => o.UseOpenTelemetry(new FakturoidTelemetryOptions { RecordAccountName = true });
        using var server = new TestServer {
            Script = r => {
                if (r.IsToken) return null;
                if (r.Path.EndsWith("/subjects/search.json", StringComparison.Ordinal)) return TestReply.Json(HttpStatusCode.OK, "[" + Subject(7424243) + "]");
                if (r.Path.EndsWith("/subjects/7424243.json", StringComparison.Ordinal)) return TestReply.Json(HttpStatusCode.OK, Subject(7424243));
                if (r.Path.EndsWith("/subjects/7424999.json", StringComparison.Ordinal)) return TestReply.Json(HttpStatusCode.NotFound, "{\"error\":\"CANARY_404\"}");
                if (r.Path.EndsWith("/download.pdf", StringComparison.Ordinal)) return new TestReply { Body = Encoding.UTF8.GetBytes("%PDF CANARY_PDF") }.With("Content-Type", "application/pdf");
                return null;
            }
        };
        using var ctx = new FakturoidContext(Options(o => { o.BaseAddress = server.BaseAddress; o.AllowInsecureBaseAddress = true; o.MaxRetries = 0; }));
        await Step("real.get", () => ctx.Subjects.SelectSingleAsync(7424243)).ConfigureAwait(false);
        await Step("real.search", () => ctx.Subjects.SearchAsync(1, "CANARY_REAL_QUERY canary.email@example.invalid")).ConfigureAwait(false);
        await Step("real.404", () => ctx.Subjects.SelectSingleAsync(7424999)).ConfigureAwait(false);
        await Step("real.pdf", () => ctx.Invoices.DownloadPdfAsync(7424242)).ConfigureAwait(false);
    }

    private static bool HasMarker(string value, out string marker) {
        marker = null;
        if (value == null) return false;
        foreach (var m in Markers) {
            if (value.Contains(m, StringComparison.OrdinalIgnoreCase)) { marker = m; return true; }
        }
        return false;
    }

    // What the library sent to the token, exchange and revoke endpoints in these scenarios; the server repeats them, the library masks them.
    private static readonly string[] SentSecrets = { Secret, "CANARY_REFRESH_TOKEN_OLD", "CANARY_REFRESH_TOKEN_IN", "CANARY_AUTH_CODE" };

    [TestMethod]
    [TestCategory("OTEL-03")]
    [TestCategory("LOG-01")]
    public async Task OTEL_03_Canary_NothingOfTheLibraryCarriesAnIdentifierOrASecret() {
        using var collector = new Collector();
        await RunScenarios("addon recordAccount=false", o => o.UseOpenTelemetry()).ConfigureAwait(false);
        await RunScenarios("addon recordAccount=true", o => o.UseOpenTelemetry(new FakturoidTelemetryOptions { RecordAccountName = true })).ConfigureAwait(false);
        await RunScenarios("payload-audit (observer wrapper, account on)", o => o.Observer = new AuditObserver(new FakturoidTelemetryObserver(true))).ConfigureAwait(false);
        await RunThrowingObserver().ConfigureAwait(false);
        await RunRealTransport().ConfigureAwait(false);

        var caps = Collector.Caps.ToArray();
        Assert.IsTrue(caps.Any(c => c.Origin == "ours" && c.Kind == "event-payload"), "The event source of the library was not listened to.");
        Assert.IsTrue(caps.Any(c => c.Origin == "ours" && c.Kind == "span-tag"), "The add-on produced no span.");
        Assert.IsTrue(caps.Any(c => c.Origin == "observer"), "The observer payloads were not audited.");

        // The event source writes templates, and the steps that matter ran
        Assert.IsTrue(caps.Any(c => c.Origin == "ours" && c.Where.EndsWith("RequestStart#path", StringComparison.Ordinal) && c.Value == "subjects/{id}.json"));
        Assert.IsTrue(caps.Any(c => c.Origin == "ours" && c.Where.EndsWith("RequestStart#path", StringComparison.Ordinal) && c.Value == "oauth/revoke"));
        Assert.IsTrue(caps.Any(c => c.Origin == "ours" && c.Where.EndsWith("RequestStart#path", StringComparison.Ordinal) && c.Value == "oauth/token"));
        Assert.IsTrue(caps.Any(c => c.Kind == "outcome" && c.Where == "refresh.handover throws" && c.Value.StartsWith(typeof(FakturoidRefreshTokenHandoverException).FullName, StringComparison.Ordinal)));
        Assert.IsTrue(caps.Any(c => c.Kind == "outcome" && c.Where == "subjects.create(bad Location)" && c.Value.StartsWith(typeof(FormatException).FullName, StringComparison.Ordinal)));

        // Nothing of ours, and no observer payload property (the account name where it is documented, and the exception object, aside)
        var leaks = new List<string>();
        foreach (var c in caps) {
            if (c.Origin != "ours" && c.Origin != "observer") continue;
            if (!HasMarker(c.Value, out var marker) && !HasMarker(c.Where, out marker)) continue;
            var accountByDesign = c.Value == Account && (c.Where.EndsWith("#fakturoid.account", StringComparison.Ordinal) || c.Where.EndsWith("OperationStarting.AccountName", StringComparison.Ordinal) || c.Where.EndsWith("OperationEnded.AccountName", StringComparison.Ordinal) || c.Where.EndsWith("RetryScheduled.operation.AccountName", StringComparison.Ordinal))
                && (c.Mode.Contains("recordAccount=true", StringComparison.Ordinal) || c.Mode.StartsWith("payload-audit", StringComparison.Ordinal) || c.Mode == "real-transport");
            if (accountByDesign) continue;
            leaks.Add("[" + c.Mode + "] " + c.Origin + " " + c.Kind + " " + c.Where + " = " + c.Value + "   (marker " + marker + ")");
        }
        var distinct = leaks.Distinct().ToArray();
        Assert.IsEmpty(distinct, "Canary leaks:\n" + string.Join("\n", distinct));

        // The exception text of the token, exchange and revoke calls holds none of the secrets the library sent, although the server repeats them; the description is kept, masked
        var echoes = new[] { "token.401 invalid_client", "token.400 invalid_grant (refresh)", "code.exchange invalid_grant", "refresh.revoke 400", "revoke.static echo" };
        var exposed = new List<string>();
        foreach (var c in caps.Where(c => c.Kind.StartsWith("outcome", StringComparison.Ordinal) && echoes.Any(e => c.Where.StartsWith(e, StringComparison.Ordinal)))) {
            foreach (var secret in SentSecrets) if (c.Value.Contains(secret, StringComparison.Ordinal)) exposed.Add("[" + c.Mode + "] " + c.Kind + " " + c.Where + " holds " + secret);
        }
        Assert.IsEmpty(exposed.Distinct().ToArray(), "A secret the library sent is in an exception:\n" + string.Join("\n", exposed.Distinct()));
        Assert.IsTrue(caps.Any(c => c.Kind == "outcome-text" && c.Where == "revoke.static echo" && c.Value.Contains("CANARY_REVOKE_ECHO " + FakturoidException.Masked + " " + FakturoidException.Masked, StringComparison.Ordinal)), "The masked description is expected to be kept.");

        // The create answer with a bad Location: the message holds neither the account name nor the segment
        foreach (var c in caps.Where(c => c.Kind == "outcome" && c.Where == "subjects.create(bad Location)")) {
            Assert.IsFalse(c.Value.Contains(Account, StringComparison.OrdinalIgnoreCase) || c.Value.Contains("CANARY_BADID", StringComparison.OrdinalIgnoreCase), c.Value);
        }
    }
}
#endif
