using System.Collections.Concurrent;
using System.Diagnostics.Tracing;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace Graspea.Fakturoid.Client.Tests;

/// <summary>
/// LOG-01 and LOG-02: the event source <c>Graspea-Fakturoid-Client</c> carries no secret, a retry is Informational, and only a call that
/// finally failed writes one Warning.
/// </summary>
[TestClass]
public sealed class LogTests : TestBase {

    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_NoSecretInEventsExceptionsOrToString() {
        using var events = new EventCollector();
        const string RefreshToken = "refresh-token-5b1c";
        const string Slug = "slug-6d4e";
        const string EntityId = "4242142";
        var options = TestOptions.Fake(o => {
            o.AccountName = Slug;
            o.RefreshToken = RefreshToken;
            o.MaxRetries = 1;
        });
        const string Code = "code-secret-8a1e";
        var grant = TestOptions.Fake(o => {
            o.RefreshToken = RefreshToken;
            o.MaxRetries = 1;
        });
        var tokenDown = TestOptions.Fake(o => o.MaxRetries = 1);
        var exchange = TestOptions.Fake();
        var timing = TestOptions.Fake(o => {
            o.MaxRetries = 0;
            o.AttemptTimeout = TimeSpan.FromMilliseconds(50);
        });
        const string Invalid = "{\"error\":\"invalid_grant\",\"error_description\":\"The grant is invalid, expired or revoked.\"}";
        var failingCache = TestOptions.Fake(o => o.AccessTokenCache = new RecordingCache { FailGet = true, FailSet = true, FailRemove = true });
        var noExpiry = TestOptions.Fake();
        var cut = TestOptions.Fake();
        var refusedOnce = 0;
        var handler = new FakeHandler {
            Script = (r, ct) => Task.FromResult<HttpResponseMessage>(
                r.IsToken && r.ClientId == noExpiry.ClientId ? FakeHandler.Json(200, "{\"access_token\":\"tok-noexp-9d2e\",\"token_type\":\"Bearer\"}")
                : r.IsToken && r.ClientId == cut.ClientId ? FakeHandler.Json(200, "{\"access_token\":\"tok-cut-4f7a\",\"token_ty")
                : r.IsToken && (r.ClientId == grant.ClientId || r.ClientId == exchange.ClientId) ? FakeHandler.Json(400, Invalid)
                : r.IsToken && r.ClientId == tokenDown.ClientId ? FakeHandler.Json(500, "{\"error\":\"server_error\"}")
                : r.Uri.AbsolutePath.EndsWith("/oauth/revoke", StringComparison.Ordinal) ? FakeHandler.Json(500, "{\"error\":\"server_error\"}")
                : r.Method == "POST" && r.Uri.AbsolutePath.EndsWith("/subjects.json", StringComparison.Ordinal) ? Created("https://fakturoid.invalid/api/v3/accounts/" + Slug + "/subjects/nonnumeric-5a2c.json")
                : r.Uri.AbsolutePath.EndsWith("/r429.json", StringComparison.Ordinal) ? WithHeader(FakeHandler.Json(429, "{\"error\":\"limited\"}"), "Retry-After", "1")
                : r.Uri.AbsolutePath.EndsWith("/denied.json", StringComparison.Ordinal) ? FakeHandler.Json(401, "{\"error\":\"unauthorized\"}")
                : r.Uri.AbsolutePath.EndsWith("/s500.json", StringComparison.Ordinal) ? FakeHandler.Json(500, "{\"error\":\"server_error\"}")
                : r.Uri.AbsolutePath.EndsWith("/refused.json", StringComparison.Ordinal) && Interlocked.Exchange(ref refusedOnce, 1) == 0 ? FakeHandler.Json(401)
                : null),
        };
        var thrown = new List<Exception>();
        async Task RunAsync(Func<Task> call) {
            var ex = await Wait.Catch(() => call().Within()).ConfigureAwait(false);
            if (ex != null) thrown.Add(ex);
        }

        using var context = new FakturoidContext(handler, options);
        await RunAsync(() => context.GetAccountInfoAsync());
        await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "refused.json", null, default));
        await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "s500.json", null, default));
        using (var withCache = new FakturoidContext(handler, failingCache)) {
            await RunAsync(() => withCache.GetAccountInfoAsync());
            await RunAsync(() => withCache.Pipeline.SendAsync(HttpMethod.Get, "s500.json", null, default));
        }
        using (var withoutExpiry = new FakturoidContext(handler, noExpiry)) await RunAsync(() => withoutExpiry.GetAccountInfoAsync());
        using (var cutOff = new FakturoidContext(handler, cut)) await RunAsync(() => cutOff.GetAccountInfoAsync());

        // A call with a record ID in its path, and a create whose answer has no usable id: neither the slug nor the ID is in any event, message or text.
        await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "invoices/" + EntityId + ".json", null, default));
        await RunAsync(() => context.Subjects.CreateAsync(new FakturoidSubject { Name = "Example Ltd." }));

        // A search puts customer data into the query: it is in no event.
        await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "subjects/search.json?query=needle-3c1d", null, default));

        // The other exceptions of the library: a 429 that exhausts the retries, a 401 that stays, a rejected grant, a token endpoint that fails,
        // a revoke that fails, an attempt that runs out of time and a rejected authorization code.
        await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "r429.json", null, default));
        await RunAsync(() => context.Pipeline.SendAsync(HttpMethod.Get, "denied.json", null, default));
        await RunAsync(() => context.RevokeRefreshTokenAsync());
        using (var rejected = new FakturoidContext(handler, grant)) await RunAsync(() => rejected.GetAccountInfoAsync());
        using (var down = new FakturoidContext(handler, tokenDown)) await RunAsync(() => down.GetAccountInfoAsync());
        using (var slow = new FakturoidContext(new FakeHandler { Script = async (r, ct) => { await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false); return null; } }, timing)) await RunAsync(() => slow.GetAccountInfoAsync());
        using (var client = new HttpClient(handler)) await RunAsync(() => FakturoidContext.ExchangeAuthorizationCodeAsync(exchange, Code, "https://example.invalid/callback", client));

        Assert.HasCount(12, thrown);
        Assert.AreEqual(1, thrown.OfType<FormatException>().Count());
        Assert.AreEqual(1, thrown.OfType<FakturoidRateLimitException>().Count());
        Assert.AreEqual(2, thrown.OfType<FakturoidInvalidGrantException>().Count());
        Assert.AreEqual(1, thrown.OfType<TimeoutException>().Count());
        Assert.AreEqual(1, thrown.OfType<FakturoidException>().Count(e => e.StatusCode == HttpStatusCode.Unauthorized));
        var secrets = new List<string> { TestOptions.Secret, RefreshToken, Code, "tok-noexp-9d2e", "tok-cut-4f7a", "needle-3c1d", Slug, EntityId, options.ClientId, grant.ClientId, tokenDown.ClientId, exchange.ClientId, "example.invalid/callback", "dev@example.com" };
        secrets.AddRange(handler.Requests.Where(r => r.Authorization != null).Select(r => r.Authorization.Substring(r.Authorization.IndexOf(' ') + 1)).Distinct());
        var texts = events.Events.SelectMany(e => e.Payload.Select(p => Convert.ToString(p, CultureInfo.InvariantCulture)))
            .Concat(thrown.SelectMany(e => new[] { e.ToString(), e.Message }))
            .Concat(new[] { context.ToString(), options.ToString() })
            .ToArray();
        Assert.IsTrue(events.Events.Any(e => e.Id == 7), "The failing cache wrote no event.");
        Assert.IsFalse(events.Events.SelectMany(e => e.Payload).OfType<string>().Any(p => p.Contains("?")), "An event payload carries a query string.");
        foreach (var secret in secrets) {
            Assert.IsFalse(texts.Any(t => t != null && t.Contains(secret)), "A text holds " + secret);
        }
    }

    private const string Sec = "sec<ret-4f1a";
    private const string Refresh = "rt-b-3c4d";
    private const string AuthCode = "code-xyz-91";

    // Every OAuth call with the same server answer: client credentials, refresh, exchange, static and instance revoke, GetCurrentUserAsync (refresh path).
    private static async Task<List<KeyValuePair<string, FakturoidException>>> OAuthFailures(Func<HttpResponseMessage> answer, string clientSecret = Sec, string clientId = null, string refresh = Refresh) {
        var handler = new FakeHandler {
            Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken || r.Uri.AbsolutePath.EndsWith("/oauth/revoke", StringComparison.Ordinal) ? answer() : null),
        };
        FakturoidContextOptions Make(string refreshToken) => TestOptions.Fake(o => {
            if (clientId != null) o.ClientId = clientId;
            o.ClientSecret = clientSecret;
            o.RefreshToken = refreshToken;
            o.MaxRetries = 0;
        });
        using var client = new HttpClient(handler, false);
        var failures = new List<KeyValuePair<string, FakturoidException>>();
        async Task Run(string name, Func<Task> call) => failures.Add(new KeyValuePair<string, FakturoidException>(name, await Wait.Catch(() => call().Within()) as FakturoidException));
        using (var cc = new FakturoidContext(handler, Make(null))) await Run("client credentials", () => cc.GetAccountInfoAsync());
        using (var rt = new FakturoidContext(handler, Make(refresh))) {
            await Run("refresh", () => rt.GetAccountInfoAsync());
            await Run("revoke instance", () => rt.RevokeRefreshTokenAsync());
        }
        await Run("exchange", () => FakturoidContext.ExchangeAuthorizationCodeAsync(Make(null), AuthCode, "https://example.invalid/callback", client));
        await Run("revoke static", () => FakturoidContext.RevokeRefreshTokenAsync(Make(refresh), client));
        await Run("current user", () => FakturoidContext.GetCurrentUserAsync(Make(refresh), client));
        foreach (var f in failures) Assert.IsNotNull(f.Value, f.Key + " did not throw a FakturoidException.");
        return failures;
    }

    // The refresh token goes out with every call except client credentials and the exchange
    private static bool SentRefresh(string call) => call != "client credentials" && call != "exchange";

    private static HttpResponseMessage Answer(string body, Action<HttpResponseMessage> headers = null) {
        var response = FakeHandler.Json(400, body);
        headers?.Invoke(response);
        return response;
    }

    private static string Error(string code, string description) => JsonSerializer.Serialize(new Dictionary<string, object> {
        ["error"] = code,
        ["error_description"] = description,
        ["errors"] = new Dictionary<string, string[]> { ["token"] = new[] { "value " + description } },
    });

    // An error answer of an OAuth call: no body, no Errors; the normal code and the description stay, the secret in the description is "***".
    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_OAuthError_HasNoBodyAndNoErrors_KeepsCodeAndMaskedDescription() {
        foreach (var f in await OAuthFailures(() => Answer(Error("invalid_request", "bad " + Sec + " and " + Refresh + " and " + AuthCode)))) {
            Assert.IsNull(f.Value.ResponseBody, f.Key);
            Assert.IsNotNull(f.Value.Errors, f.Key);
            Assert.IsFalse(f.Value.Errors.Any(), f.Key);
            Assert.AreEqual("invalid_request", f.Value.ErrorCode, f.Key);
            Assert.AreEqual("bad *** and " + (SentRefresh(f.Key) ? "***" : Refresh) + " and " + (f.Key == "exchange" ? "***" : AuthCode), f.Value.ErrorDescription, f.Key);
            Assert.AreEqual((HttpStatusCode)400, f.Value.StatusCode, f.Key);
            Assert.IsFalse(f.Value.Message.Contains("4f1a", StringComparison.Ordinal), f.Key);
        }
    }

    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_OAuthInvalidGrant_KeepsItsTypeAndCode() {
        var failures = await OAuthFailures(() => Answer(Error("invalid_grant", "The grant is invalid")));
        foreach (var f in failures) {
            Assert.AreEqual("The grant is invalid", f.Value.ErrorDescription, f.Key);
            Assert.IsNull(f.Value.ResponseBody, f.Key);
        }
        var grants = failures.Where(f => f.Value is FakturoidInvalidGrantException).Select(f => f.Value).ToArray();
        Assert.IsGreaterThanOrEqualTo(4, grants.Length);
        Assert.IsTrue(grants.All(g => g.ErrorCode == "invalid_grant" && g.ResponseBody == null && !g.Errors.Any()));
    }

    // An error code with a space, a quote, more than 64 characters or a sent secret is null.
    [TestMethod]
    [TestCategory("LOG-01")]
    [DataRow("two words")]
    [DataRow("invalid_client\n")]
    [DataRow("quo\"te")]
    [DataRow("a123456789a123456789a123456789a123456789a123456789a123456789a1234")]
    [DataRow("")]
    [DataRow(Refresh)]
    [DataRow("x-" + Refresh)]
    [DataRow(Sec)]
    public async Task LOG_01_OAuthOddErrorCode_IsNull(string code) {
        foreach (var f in await OAuthFailures(() => Answer(Error(code, "nope")))) {
            if (code.Contains(Refresh, StringComparison.Ordinal) && !SentRefresh(f.Key)) Assert.AreEqual(code, f.Value.ErrorCode, f.Key + " (not sent)");
            else Assert.IsNull(f.Value.ErrorCode, f.Key);
            Assert.AreEqual("nope", f.Value.ErrorDescription, f.Key);
        }
    }

    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_OAuthCodeAtSixtyFourCharacters_IsKept() {
        var code = new string('a', 64);
        foreach (var f in await OAuthFailures(() => Answer(Error(code, "nope")))) Assert.AreEqual(code, f.Value.ErrorCode, f.Key);
    }

    // A percent-encoded secret, in either hex case, makes the whole description "***".
    [TestMethod]
    [TestCategory("LOG-01")]
    [DataRow("bad sec%3cret-4f1a")]
    [DataRow("bad sec%3Cret-4f1a")]
    [DataRow("bad sec%3Cret-4f1a and more")]
    public async Task LOG_01_OAuthPercentEncodedSecretInDescription_ReplacesTheWholeValue(string description) {
        foreach (var f in await OAuthFailures(() => Answer(Error("invalid_request", description)))) {
            Assert.AreEqual("***", f.Value.ErrorDescription, f.Key);
            Assert.IsFalse(f.Value.Message.Contains("4f1a", StringComparison.Ordinal), f.Key);
        }
    }

    // The Basic value is a sent secret: raw, and percent-encoded in lower-case hex.
    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_OAuthEchoOfBasicValue_IsMasked() {
        const string ClientId = "client-35";
        var basic = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(ClientId + ":" + Sec));
        var lower = System.Text.RegularExpressions.Regex.Replace(Uri.EscapeDataString(basic), "%[0-9A-F]{2}", m => m.Value.ToLowerInvariant());
        foreach (var f in await OAuthFailures(() => Answer(Error("invalid_client", "Basic " + basic)), clientId: ClientId)) Assert.AreEqual("Basic ***", f.Value.ErrorDescription, f.Key);
        if (lower != basic) {
            foreach (var f in await OAuthFailures(() => Answer(Error("invalid_client", "Basic " + lower)), clientId: ClientId)) Assert.AreEqual("***", f.Value.ErrorDescription, f.Key);
        }
    }

    // A header value that holds a secret is "***"; the others stay.
    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_OAuthEchoInHeader_ReplacesTheWholeValue() {
        foreach (var f in await OAuthFailures(() => Answer(Error("invalid_request", "nope"), r => {
            r.Headers.TryAddWithoutValidation("X-Echo", "token " + Sec);
            r.Headers.TryAddWithoutValidation("X-Echo-Url", "sec%3cret-4f1a");
            r.Headers.TryAddWithoutValidation("X-Other", "fine%3c"); // not a secret
            Assert.IsTrue(r.Headers.TryAddWithoutValidation("X-sec%3cret-4f1a", "1")); // the client secret, sent in every flow, in the name
        }))) {
            Assert.IsFalse(f.Value.ResponseHeaders.ContainsKey("X-sec%3cret-4f1a"), f.Key);
            Assert.AreEqual("***", f.Value.ResponseHeaders["X-Echo"][0], f.Key);
            Assert.AreEqual("***", f.Value.ResponseHeaders["X-Echo-Url"][0], f.Key);
            Assert.AreEqual("fine%3c", f.Value.ResponseHeaders["X-Other"][0], f.Key);
        }
    }

    // A secret that cannot be encoded (a lone surrogate) raises no exception: the caller gets the FakturoidException with the status.
    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_OAuthLoneSurrogateSecret_KeepsTheFakturoidException() {
        foreach (var f in await OAuthFailures(() => Answer(Error("invalid_request", "bad sec\uD800ret-4f1a %zz %")), clientSecret: "sec\uD800ret-4f1a")) {
            Assert.AreEqual((HttpStatusCode)400, f.Value.StatusCode, f.Key);
            Assert.IsNull(f.Value.ResponseBody, f.Key);
        }
    }

    // A refresh token that cannot be encoded (a lone surrogate) goes out changed; the echo of what went on the wire is masked, on every path.
    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_OAuthLoneSurrogateRefreshToken_MasksTheEchoOfTheSentValue() {
        foreach (var f in await OAuthFailures(() => Answer(Error("invalid_request", "bad rt\uFFFD-tail-7788 end")), refresh: "rt\uD800-tail-7788")) {
            Assert.AreEqual((HttpStatusCode)400, f.Value.StatusCode, f.Key);
            if (!SentRefresh(f.Key)) continue;
            Assert.IsFalse(f.Value.ErrorDescription.Contains("tail-7788", StringComparison.Ordinal), f.Key + ": " + f.Value.ErrorDescription);
            Assert.IsFalse(f.Value.Message.Contains("tail-7788", StringComparison.Ordinal), f.Key);
        }
    }

    // A white-space or empty sent value is no secret; the body is still dropped.
    [TestMethod]
    [TestCategory("LOG-01")]
    public void LOG_01_BlankSentValues_AreIgnored() {
        Assert.IsFalse(FakturoidException.HoldsSecret("a b  c", Array.Empty<string>()));
        Assert.IsFalse(FakturoidException.HoldsSecret("a b  c", new[] { " " }));
        var created = FakturoidException.Create(HttpStatusCode.BadRequest, null, "{\"error\":\"x\",\"error_description\":\"a b\"}", true, DateTimeOffset.UtcNow, new[] { " ", "", null });
        Assert.AreEqual("a b", created.ErrorDescription);
        Assert.AreEqual("x", created.ErrorCode);
        Assert.IsNull(created.ResponseBody);
        Assert.IsFalse(created.Errors.Any());
    }

    // An error of another endpoint keeps its body byte for byte, with the same client secret in play.
    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_NonOAuthError_KeepsTheBodyAndErrors() {
        const string Body = "{\"errors\":{\"name\":[\"can't be blank\"]},\"error\":\"x y\",\"error_description\":\"" + Sec + "\"}";
        using var plain = new FakturoidContext(new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(422, Body)) }, TestOptions.Fake(o => o.ClientSecret = Sec));
        var rejected = (FakturoidException)await Wait.Catch(() => plain.GetAccountInfoAsync().Within());
        Assert.AreEqual(Body, rejected.ResponseBody);
        Assert.AreEqual("x y", rejected.ErrorCode);
        Assert.AreEqual(Sec, rejected.ErrorDescription);
        Assert.IsTrue(rejected.Errors.Any(e => e.Key == "name"));
    }

    // A white-space refresh token still sends the refresh grant in Automatic mode; it is no secret, so the description stays as it is.
    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_WhiteSpaceRefreshToken_LeavesTheErrorTextAlone() {
        var handler = new FakeHandler {
            Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? FakeHandler.Json(400, "{\"error\":\"invalid_grant\",\"error_description\":\"The grant is invalid\"}") : null),
        };
        var options = TestOptions.Fake(o => {
            o.RefreshToken = " ";
            o.MaxRetries = 0;
        });
        using var context = new FakturoidContext(handler, options);
        var failure = (FakturoidException)await Wait.Catch(() => context.GetAccountInfoAsync().Within());
        Assert.IsInstanceOfType<FakturoidInvalidGrantException>(failure);
        Assert.AreEqual("The grant is invalid", failure.ErrorDescription);
        Assert.IsNull(failure.ResponseBody);
    }

    [TestMethod]
    [TestCategory("LOG-01")]
    public void LOG_01_Context_ExposesNoClientSecret() {
        var members = typeof(FakturoidContext).GetMembers(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static)
            .Where(m => m.Name.IndexOf("Secret", StringComparison.OrdinalIgnoreCase) >= 0)
            .Select(m => m.Name)
            .ToArray();
        Assert.IsEmpty(members, string.Join(", ", members));
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake());
        var strings = typeof(FakturoidContext).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            .Where(p => p.PropertyType == typeof(string) && p.GetIndexParameters().Length == 0)
            .Select(p => (string)p.GetValue(context))
            .ToArray();
        Assert.IsFalse(strings.Any(s => s != null && s.Contains(TestOptions.Secret)));
    }

    [TestMethod]
    [TestCategory("LOG-02")]
    public async Task LOG_02_RetriesAreInformational_AFailureWarnsOnce() {
        var counts = new ConcurrentDictionary<string, int>();
        var handler = new FakeHandler {
            Script = async (r, ct) => {
                if (r.IsToken) return null;
                var name = r.Uri.Segments.Last();
                var n = counts.AddOrUpdate(name, 1, (_, v) => v + 1);
                if (name == "flaky.json" && n <= 2) return FakeHandler.Json(503);
                if (name == "down.json") return FakeHandler.Json(503);
                if (name == "refused.json" && n == 1) return FakeHandler.Json(401);
                if (name == "slow.json") await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false);
                return null;
            },
        };
        using var context = new FakturoidContext(handler, TestOptions.Fake());
        await context.GetAccessTokenAsync().AsTask().Within();
        using var events = new EventCollector();

        // 503, 503, 200: three starts, two retries, no warning.
        await context.Pipeline.SendAsync(HttpMethod.Get, "flaky.json", null, default).Within();
        var flaky = events.Take();
        CollectionAssert.AreEqual(new object[] { 1, 2, 3 }, Of(flaky, 1, "flaky.json").Select(e => e.Payload[2]).ToArray());
        Assert.IsTrue(Of(flaky, 3, "flaky.json").Select(e => e.Level).SequenceEqual(new[] { EventLevel.Informational, EventLevel.Informational }));
        Assert.IsFalse(flaky.Any(e => e.Level <= EventLevel.Warning), string.Join("; ", flaky.Select(e => e.ToString())));

        // A call that fails after all retries: exactly one warning.
        await Wait.Catch(() => context.Pipeline.SendAsync(HttpMethod.Get, "down.json", null, default).Within());
        var down = events.Take();
        Assert.HasCount(4, Of(down, 1, "down.json"));
        Assert.HasCount(1, down.Where(e => e.Level <= EventLevel.Warning).ToArray());
        Assert.AreEqual(4, Of(down, 4, "down.json").Single().Id);

        // A 401 with a successful resend: no warning.
        await context.Pipeline.SendAsync(HttpMethod.Get, "refused.json", null, default).Within();
        var refused = events.Take();
        Assert.IsTrue(refused.Any(e => e.Id == 6));
        Assert.IsFalse(refused.Any(e => e.Level <= EventLevel.Warning));

        // A call the caller cancelled: no warning.
        using var caller = new CancellationTokenSource();
        var call = Wait.Catch(() => context.Pipeline.SendAsync(HttpMethod.Get, "slow.json", null, caller.Token));
        await Wait.Until(() => counts.ContainsKey("slow.json"));
        caller.Cancel();
        Assert.IsInstanceOfType<OperationCanceledException>(await call.Within());
        Assert.IsFalse(events.Take().Any(e => e.Level <= EventLevel.Warning));
    }

    [TestMethod]
    [TestCategory("LOG-02")]
    public async Task LOG_02_TokenRequestFailures_WarnOnce() {
        using var events = new EventCollector();
        var down = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? FakeHandler.Json(500) : null) };
        using (var context = new FakturoidContext(down, TestOptions.Fake())) {
            Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => context.GetAccessTokenAsync().AsTask()).Within());
        }
        Assert.HasCount(1, events.Take().Where(e => e.Level <= EventLevel.Warning).ToArray());

        // A code exchange whose 200 answer holds no token.
        var empty = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(FakeHandler.Json(200, "{\"access_token\":\"x\"}")) };
        using (var client = new HttpClient(empty)) {
            Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => FakturoidContext.ExchangeAuthorizationCodeAsync(TestOptions.Fake(), "code", "https://app.invalid/cb", client)).Within());
        }
        Assert.HasCount(1, events.Take().Where(e => e.Level <= EventLevel.Warning).ToArray());

        // A call the caller cancelled: no warning.
        using var caller = new CancellationTokenSource();
        var slow = new FakeHandler { Script = async (r, ct) => { caller.Cancel(); await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false); return null; } };
        using (var context = new FakturoidContext(slow, TestOptions.Fake())) {
            Assert.IsInstanceOfType<OperationCanceledException>(await Wait.Catch(() => context.GetAccessTokenAsync(caller.Token).AsTask()).Within());
        }
        Assert.IsFalse(events.Take().Any(e => e.Level <= EventLevel.Warning));
    }

    private static HttpResponseMessage Created(string location) {
        var response = FakeHandler.Json(201, "{}");
        response.Headers.Location = new Uri(location);
        return response;
    }

    private static HttpResponseMessage WithHeader(HttpResponseMessage response, string name, string value) {
        response.Headers.TryAddWithoutValidation(name, value);
        return response;
    }

    // The events of one id for a path the library does not know, which the event source writes as the template {value}; the ids 1 to 4 carry the path second.
    // The tests that use it make one call at a time and take the events after each.
    private static RecordedEvent[] Of(IEnumerable<RecordedEvent> events, int id, string name) => events.Where(e => e.Id == id && (string)e.Payload[1] == "{value}.json").ToArray();

}
