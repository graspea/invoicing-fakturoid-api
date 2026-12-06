using System.Diagnostics.Tracing;
using System.Globalization;
using System.Net;
using System.Text;

namespace Graspea.Fakturoid.Client.Tests;

/// <summary>
/// AUTH-07: a refresh token is revoked without a context or an account name.
/// </summary>
[TestClass]
public sealed class AccountlessRevokeTests : TestBase {
    private const string Refresh = "refresh-token-4d9a";

    private static FakturoidContextOptions AuthorizationCode(string refreshToken, Action<FakturoidContextOptions> change = null) => TestOptions.Fake(o => {
        o.OAuthFlow = FakturoidOAuthFlow.AuthorizationCode;
        o.RefreshToken = refreshToken;
        change?.Invoke(o);
    });

    private static FakturoidContextOptions ClientCredentials(string refreshToken, Action<FakturoidContextOptions> change = null) => TestOptions.Fake(o => {
        o.OAuthFlow = FakturoidOAuthFlow.ClientCredentials;
        o.RefreshToken = refreshToken;
        change?.Invoke(o);
    });

    [TestMethod]
    [TestCategory("AUTH-06")]
    public async Task AUTH_06_StaticRevoke_FlowRules() {
        var handler = new FakeHandler();
        using var client = new HttpClient(handler);
        foreach (var refresh in new string[] { null, "", "  " }) {
            var ex = await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(AuthorizationCode(refresh), client)).Within();
            Assert.IsInstanceOfType<ArgumentException>(ex);
            Assert.AreEqual("RefreshToken", ((ArgumentException)ex).ParamName);
        }
        var undefined = await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => {
            o.OAuthFlow = (FakturoidOAuthFlow)7;
            o.RefreshToken = Refresh;
        }), client)).Within();
        Assert.IsInstanceOfType<ArgumentException>(undefined);
        Assert.AreEqual("OAuthFlow", ((ArgumentException)undefined).ParamName);
        Assert.IsEmpty(handler.Requests);
        await FakturoidContext.RevokeRefreshTokenAsync(AuthorizationCode(Refresh), client).Within();
        Assert.AreEqual(1, handler.Requests.Length);
    }

    [TestMethod]
    [TestCategory("AUTH-07")]
    public async Task AUTH_07_Request_Shape() {
        var handler = new FakeHandler();
        var options = TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.AccountName = "must-not-appear";
        });
        using (var client = new HttpClient(handler)) await FakturoidContext.RevokeRefreshTokenAsync(options, client).Within();

        var request = handler.Requests.Single();
        Assert.AreEqual("POST", request.Method);
        Assert.AreEqual(new Uri(TestOptions.FakeBase, "oauth/revoke"), request.Uri);
        Assert.AreEqual("{\"token\":\"" + Refresh + "\"}", request.Body);
        Assert.AreEqual("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(options.ClientId + ":" + TestOptions.Secret)), request.Authorization);
        Assert.AreEqual(TestOptions.Agent, request.UserAgent);
        Assert.AreEqual("application/json", request.Accept);
        Assert.IsFalse(request.Uri.AbsolutePath.Contains("/accounts/"));
        Assert.IsFalse(request.Body.Contains("must-not-appear"));
    }

    [TestMethod]
    [TestCategory("AUTH-07")]
    [DataRow(null, false)]
    [DataRow("", false)]
    [DataRow("  ", false)]
    [DataRow(null, true)]
    [DataRow("", true)]
    [DataRow("  ", true)]
    public async Task AUTH_07_NoAccountName_IsNotRequired(string accountName, bool authorizationCode) {
        var handler = new FakeHandler();
        var options = TestOptions.Fake(o => {
            o.OAuthFlow = authorizationCode ? FakturoidOAuthFlow.AuthorizationCode : FakturoidOAuthFlow.Automatic;
            o.RefreshToken = Refresh;
            o.AccountName = accountName;
        });
        using var client = new HttpClient(handler);
        await FakturoidContext.RevokeRefreshTokenAsync(options, client).Within();
        Assert.AreEqual(1, handler.Requests.Length);
        Assert.AreEqual(new Uri(TestOptions.FakeBase, "oauth/revoke"), handler.Requests.Single().Uri);
    }

    [TestMethod]
    [TestCategory("AUTH-07")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_07_ForgetsTheTokenOfEveryAccount(bool withCache) {
        var handler = new FakeHandler();
        var cache = withCache ? new RecordingCache() : null;
        using var client = new HttpClient(handler);
        var first = TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.AccessTokenCache = cache;
            o.AccountName = "account-one";
        });
        var second = TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.AccessTokenCache = cache;
            o.ClientId = first.ClientId;
            o.AccountName = "account-two";
        });
        using (var one = new FakturoidContext(client, first)) await one.GetAccountInfoAsync().Within();
        using (var two = new FakturoidContext(client, second)) await two.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, handler.TokenRequests, "Both accounts share the token.");

        await FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.AccessTokenCache = cache;
            o.ClientId = first.ClientId;
        }), client).Within();
        if (withCache) {
            Assert.IsGreaterThanOrEqualTo(1, cache.Removes);
            Assert.IsEmpty(cache.Entries);
        }
        using (var again = new FakturoidContext(client, second)) await again.GetAccountInfoAsync().Within();
        Assert.AreEqual(2, handler.TokenRequests, "The next call asks for a new token.");
    }

    [TestMethod]
    [TestCategory("AUTH-07")]
    public async Task AUTH_07_RefreshTokenIsRequired() {
        var handler = new FakeHandler();
        using var client = new HttpClient(handler);
        foreach (var refresh in new string[] { null, "", "  " }) {
            var ex = await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => o.RefreshToken = refresh), client)).Within();
            Assert.IsInstanceOfType<ArgumentException>(ex);
            Assert.AreEqual("RefreshToken", ((ArgumentException)ex).ParamName);
        }
        var cc = await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(ClientCredentials(null), client)).Within();
        Assert.IsInstanceOfType<ArgumentException>(cc);
        Assert.AreEqual("OAuthFlow", ((ArgumentException)cc).ParamName);
        Assert.IsInstanceOfType<ArgumentNullException>(await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(null, client)).Within());
        Assert.IsEmpty(handler.Requests);
    }

    [TestMethod]
    [TestCategory("AUTH-07")]
    public async Task AUTH_07_InvalidGrantAnswer_IsAPlainFakturoidException() {
        var handler = new FakeHandler {
            Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.Uri.AbsolutePath.EndsWith("/oauth/revoke", StringComparison.Ordinal)
                ? FakeHandler.Json(400, "{\"error\":\"invalid_grant\",\"error_description\":\"The grant is invalid.\"}") : null),
        };
        using var client = new HttpClient(handler);
        var ex = await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => o.RefreshToken = Refresh), client)).Within();
        Assert.AreEqual(typeof(FakturoidException), ex.GetType());
        Assert.AreEqual("invalid_grant", ((FakturoidException)ex).ErrorCode);
    }

    [TestMethod]
    [TestCategory("AUTH-07")]
    public async Task AUTH_07_PostRetryRules() {
        // 500 is not retried by default; 429 is.
        foreach (var (status, requests) in new[] { (500, 1), (429, 2) }) {
            var sent = 0;
            var handler = new FakeHandler {
                Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.Uri.AbsolutePath.EndsWith("/oauth/revoke", StringComparison.Ordinal) && Interlocked.Increment(ref sent) == 1
                    ? FakeHandler.Json(status, "{\"error\":\"server_error\"}") : null),
            };
            using var client = new HttpClient(handler);
            var ex = await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => o.RefreshToken = Refresh), client)).Within();
            Assert.AreEqual(requests == 1, ex != null, status.ToString(CultureInfo.InvariantCulture));
            Assert.AreEqual(requests, handler.Requests.Length, status.ToString(CultureInfo.InvariantCulture));
        }
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_StaticRevoke_IsAnOperationWithoutAnAccount() {
        var observer = new SnapshotObserver();
        using var client = new HttpClient(new FakeHandler());
        await FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.Observer = observer;
        }), client).Within();
        var ended = observer.Ended.Single();
        Assert.AreEqual("POST oauth/revoke", ended.Name);
        Assert.IsNull(ended.AccountName);
        Assert.IsNull(ended.ErrorType);
        Assert.AreEqual(0, observer.Tokens.Count);
    }

    [TestMethod]
    [TestCategory("TIME-03")]
    public async Task TIME_03_StaticRevoke_PrecanceledSendsNothing() {
        var handler = new FakeHandler();
        var cache = new RecordingCache();
        using var client = new HttpClient(handler);
        using var source = new CancellationTokenSource();
        source.Cancel();
        var task = FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.AccessTokenCache = cache;
        }), client, source.Token);
        await Wait.Catch(() => task.Within());
        Assert.IsTrue(task.IsCanceled);
        Assert.IsEmpty(handler.Requests);
        Assert.IsEmpty(cache.Calls);
    }

    [TestMethod]
    [TestCategory("TIME-02")]
    public async Task TIME_02_StaticRevoke_CacheCleanupEndsLikeACall() {
        // The caller cancels while the cleanup reads the cache, and the cache fails with its own exception.
        using var caller = new CancellationTokenSource();
        var failing = new CancelingCache(caller);
        using var client = new HttpClient(new FakeHandler());
        var ex = await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.AccessTokenCache = failing;
        }), client, caller.Token)).Within();
        Assert.IsInstanceOfType<OperationCanceledException>(ex);

        // The cache stalls: the cleanup ends at OperationTimeout.
        var stalled = new CancelingCache(null);
        var timeout = await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.AccessTokenCache = stalled;
            o.OperationTimeout = TimeSpan.FromMilliseconds(300);
        }), client)).Within();
        Assert.IsInstanceOfType<TimeoutException>(timeout);
    }

    [TestMethod]
    [TestCategory("LIFE-02")]
    public async Task LIFE_02_StaticRevoke_LeavesTheSuppliedClientAlone() {
        var handler = new FakeHandler();
        using var client = new HttpClient(handler);
        await FakturoidContext.RevokeRefreshTokenAsync(TestOptions.Fake(o => o.RefreshToken = Refresh), client).Within();
        Assert.IsFalse(handler.Disposed);
        Assert.IsNull(client.BaseAddress);
        Assert.IsFalse(client.DefaultRequestHeaders.Any());
        using (var response = await client.GetAsync(new Uri(TestOptions.FakeBase, "accounts/acc/account.json")).Within()) {
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }
    }

    [TestMethod]
    [TestCategory("LOG-01")]
    public async Task LOG_01_FailingStaticRevoke_LeaksNoSecret() {
        using var events = new EventCollector();
        var handler = new FakeHandler {
            Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.Uri.AbsolutePath.EndsWith("/oauth/revoke", StringComparison.Ordinal) ? FakeHandler.Json(500, "{\"error\":\"server_error\"}") : null),
        };
        using var client = new HttpClient(handler);
        var options = TestOptions.Fake(o => o.RefreshToken = Refresh);
        var ex = await Wait.Catch(() => FakturoidContext.RevokeRefreshTokenAsync(options, client)).Within();
        Assert.IsInstanceOfType<FakturoidException>(ex);

        var texts = events.Events.SelectMany(e => e.Payload.Select(p => Convert.ToString(p, CultureInfo.InvariantCulture))).Concat(new[] { ex.ToString(), ex.Message, options.ToString() });
        var basic = handler.Requests.Single().Authorization;
        foreach (var secret in new[] { TestOptions.Secret, Refresh, basic.Substring(basic.IndexOf(' ') + 1) }) {
            Assert.IsFalse(texts.Any(t => t != null && t.Contains(secret)), "A text holds " + secret);
        }
        Assert.IsFalse(events.Events.Any(e => e.Payload.OfType<string>().Any(p => p.Contains("/accounts/"))));
    }

    // A cache that cancels the caller, or stalls, on every call after the credentials were used; it never holds a token.
    private sealed class CancelingCache : IFakturoidAccessTokenCache {
        private readonly CancellationTokenSource caller;

        internal CancelingCache(CancellationTokenSource caller) {
            this.caller = caller;
        }

        public async Task<FakturoidCachedAccessToken> GetAsync(string key, CancellationToken cancellationToken = default) {
            await this.RunAsync(cancellationToken).ConfigureAwait(false);
            return null;
        }

        public Task SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task RemoveAsync(string key, string accessToken, CancellationToken cancellationToken = default) => this.RunAsync(cancellationToken);

        private async Task RunAsync(CancellationToken cancellationToken) {
            if (this.caller == null) await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            this.caller.Cancel();
            throw new IOException("The cache is down.");
        }
    }
}
