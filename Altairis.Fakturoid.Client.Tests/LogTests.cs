using System.Collections.Concurrent;
using System.Diagnostics.Tracing;
using System.Globalization;
using System.Net;

namespace Altairis.Fakturoid.Client.Tests;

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
        var options = TestOptions.Fake(o => {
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

        Assert.HasCount(11, thrown);
        Assert.AreEqual(1, thrown.OfType<FakturoidRateLimitException>().Count());
        Assert.AreEqual(2, thrown.OfType<FakturoidInvalidGrantException>().Count());
        Assert.AreEqual(1, thrown.OfType<TimeoutException>().Count());
        Assert.AreEqual(1, thrown.OfType<FakturoidException>().Count(e => e.StatusCode == HttpStatusCode.Unauthorized));
        var secrets = new List<string> { TestOptions.Secret, RefreshToken, Code, "tok-noexp-9d2e", "tok-cut-4f7a", "needle-3c1d" };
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

    private static HttpResponseMessage WithHeader(HttpResponseMessage response, string name, string value) {
        response.Headers.TryAddWithoutValidation(name, value);
        return response;
    }

    // The events of one id for the given path; the ids 1 to 4 carry the path second.
    private static RecordedEvent[] Of(IEnumerable<RecordedEvent> events, int id, string name) => events.Where(e => e.Id == id && ((string)e.Payload[1]).EndsWith("/" + name, StringComparison.Ordinal)).ToArray();

}
