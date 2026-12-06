using System.Net;
using System.Runtime.CompilerServices;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// AUTH-01 to AUTH-04: one token per credential, read before every attempt; one token request at a time; one resend after HTTP 401;
/// token requests through the transport of the operation.
/// </summary>
[TestClass]
public sealed class AuthTests : TestBase {

    [TestMethod]
    [TestCategory("AUTH-01")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_01_Token_IsReusedUntilFiveMinutesBeforeItExpires(bool withCache) {
        var clock = new FakeClock();
        var handler = new FakeHandler();
        var cache = withCache ? new RecordingCache() : null;
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.UtcNow = () => clock.Now;
            o.AccessTokenCache = cache;
        }));

        await context.GetAccountInfoAsync().Within();
        clock.Advance(TimeSpan.FromHours(1));
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, handler.TokenRequests);

        clock.Advance(TimeSpan.FromMinutes(55));
        await context.GetAccountInfoAsync().Within();
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(2, handler.TokenRequests);
        Assert.IsTrue(handler.Requests.Skip(5).All(r => r.Authorization == "Bearer " + handler.LastToken));

        if (withCache) {
            var entry = cache.Entries.Values.Single();
            Assert.AreEqual(handler.LastToken, entry.AccessToken);
            Assert.AreEqual(clock.Now.AddSeconds(7200), entry.ExpiresAt);
        }
    }

    [TestMethod]
    [TestCategory("AUTH-01")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_01_Token_BelongsToTheCredential(bool withCache) {
        var handler = new FakeHandler();
        var cache = withCache ? new RecordingCache() : null;
        var first = TestOptions.Fake(o => {
            o.AccessTokenCache = cache;
            o.AccountName = "first";
        });
        var sameCredential = TestOptions.Fake(o => {
            o.AccessTokenCache = cache;
            o.ClientId = first.ClientId;
            o.AccountName = "second";
        });
        var other = TestOptions.Fake(o => o.AccessTokenCache = cache);

        // Two short-lived contexts with one credential and different accounts share the token; another credential gets its own.
        using (var context = new FakturoidContext(handler, first)) await context.GetAccountInfoAsync().Within();
        using (var context = new FakturoidContext(handler, sameCredential)) await context.GetAccountInfoAsync().Within();
        using (var context = new FakturoidContext(handler, other)) await context.GetAccountInfoAsync().Within();
        Assert.AreEqual("token api api token api", handler.Kinds);
        var api = handler.Requests.Where(r => !r.IsToken).ToArray();
        StringAssert.StartsWith(api[0].Authorization, "Bearer tok-" + first.ClientId + "-");
        Assert.AreEqual(api[0].Authorization, api[1].Authorization);
        StringAssert.StartsWith(api[2].Authorization, "Bearer tok-" + other.ClientId + "-");

        // A rotated secret is used without a new context.
        var secret = "secret-one";
        var rotating = TestOptions.Fake(o => {
            o.AccessTokenCache = cache;
            o.ClientSecret = null;
            o.ClientSecretProvider = () => Volatile.Read(ref secret);
        });
        using (var context = new FakturoidContext(handler, rotating)) {
            await context.GetAccountInfoAsync().Within();
            Volatile.Write(ref secret, "secret-two");
            await context.GetAccountInfoAsync().Within();
        }
        var rotated = handler.Requests.Where(r => r.IsToken && r.ClientId == rotating.ClientId).ToArray();
        Assert.HasCount(2, rotated);
        Assert.AreEqual("Basic " + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(rotating.ClientId + ":secret-two")), rotated[1].Authorization);
    }

    [TestMethod]
    [TestCategory("AUTH-01")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_01_Token_NeverGoesToAnotherServer(bool withCache) {
        using var a = new TestServer();
        using var b = new TestServer();
        var cache = withCache ? new RecordingCache() : null;
        var optionsA = TestOptions.For(a, o => o.AccessTokenCache = cache);
        var optionsB = TestOptions.For(b, o => {
            o.AccessTokenCache = cache;
            o.ClientId = optionsA.ClientId;
        });
        using var contextA = new FakturoidContext(optionsA);
        using var contextB = new FakturoidContext(optionsB);

        for (var i = 0; i < 2; i++) {
            await contextA.GetAccountInfoAsync().Within();
            await contextB.GetAccountInfoAsync().Within();
        }
        foreach (var server in new[] { a, b }) {
            Assert.AreEqual(1, server.Requests.Count(r => r.IsToken));
            Assert.IsTrue(server.Requests.Where(r => !r.IsToken).All(r => r.Header("Authorization") == "Bearer " + server.LastToken));
        }
        Assert.AreNotEqual(a.LastToken, b.LastToken);
    }

    [TestMethod]
    [TestCategory("AUTH-01")]
    public async Task AUTH_01_SuppliedCache_IsReadBeforeEveryAttempt() {
        var seeded = new FakturoidCachedAccessToken { AccessToken = "tok-seeded", TokenType = "Bearer", ExpiresAt = DateTimeOffset.UtcNow.AddHours(2) };

        // A seeded cache and a GET answered 503, 503, 200: one read per attempt.
        var unavailable = 0;
        var cache = new RecordingCache { Fallback = seeded };
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(!r.IsToken && Interlocked.Increment(ref unavailable) <= 2 ? FakeHandler.Json(503) : null) };
        using (var context = new FakturoidContext(handler, TestOptions.Fake(o => o.AccessTokenCache = cache))) {
            await context.GetAccountInfoAsync().Within();
        }
        CollectionAssert.AreEqual(new[] { "get", "get", "get" }, cache.Calls);
        Assert.AreEqual(0, handler.TokenRequests);

        // A seeded cache and 401 then 200: two attempts, one more read by the caller that led the token request.
        cache = new RecordingCache { Fallback = seeded };
        handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.Authorization == "Bearer tok-seeded" ? FakeHandler.Json(401) : null) };
        using (var context = new FakturoidContext(handler, TestOptions.Fake(o => o.AccessTokenCache = cache))) {
            await context.GetAccountInfoAsync().Within();
        }
        CollectionAssert.AreEqual(new[] { "get", "remove tok-seeded", "get", "get", "set" }, cache.Calls);
        Assert.AreEqual("api token api", handler.Kinds);

        // An empty cache and one call.
        cache = new RecordingCache();
        using (var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => o.AccessTokenCache = cache))) {
            await context.GetAccountInfoAsync().Within();
        }
        CollectionAssert.AreEqual(new[] { "get", "get", "set" }, cache.Calls);
    }

    [TestMethod]
    [TestCategory("AUTH-01")]
    public async Task AUTH_01_FailingCache_FailsOpen() {
        // All three methods throw: the store keeps a copy, so ten calls need one token request.
        var handler = new FakeHandler();
        var broken = new RecordingCache { FailGet = true, FailSet = true, FailRemove = true };
        using (var context = new FakturoidContext(handler, TestOptions.Fake(o => o.AccessTokenCache = broken))) {
            for (var i = 0; i < 10; i++) await context.GetAccountInfoAsync().Within();
        }
        Assert.AreEqual(1, handler.TokenRequests);

        // Reads find nothing and writes throw: the same.
        var clock = new FakeClock();
        handler = new FakeHandler();
        var cache = new RecordingCache { FailSet = true };
        using var recovering = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.AccessTokenCache = cache;
            o.UtcNow = () => clock.Now;
        }));
        for (var i = 0; i < 10; i++) await recovering.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, handler.TokenRequests);

        // The cache works again and the token is replaced: from then on the store keeps no copy.
        cache.FailSet = false;
        clock.Advance(TimeSpan.FromHours(2));
        await recovering.GetAccountInfoAsync().Within();
        Assert.AreEqual(2, handler.TokenRequests);
        cache.Entries.Clear();
        await recovering.GetAccountInfoAsync().Within();
        Assert.AreEqual(3, handler.TokenRequests);
    }

    [TestMethod]
    [TestCategory("AUTH-02")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_02_ConcurrentCalls_SendOneTokenRequest(bool withCache) {
        var handler = new FakeHandler {
            Script = async (r, ct) => {
                if (r.IsToken) await Task.Delay(50, ct).ConfigureAwait(false);
                return null;
            },
        };
        using var context = new FakturoidContext(handler, Options(withCache));
        await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => context.GetAccountInfoAsync())).Within();
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.AreEqual(100, handler.ApiRequests);
    }

    [TestMethod]
    [TestCategory("AUTH-02")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_02_CancelledLeader_LeavesTheWaitersAlone(bool withCache) {
        var handler = new FakeHandler();
        handler.Script = async (r, ct) => {
            if (r.IsToken && handler.TokenRequests == 1) await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false);
            return null;
        };
        using var context = new FakturoidContext(handler, Options(withCache));
        using var leader = new CancellationTokenSource();
        var first = Wait.Catch(() => context.GetAccountInfoAsync(leader.Token));
        await Wait.Until(() => handler.TokenRequests == 1);
        var waiters = Enumerable.Range(0, 99).Select(_ => context.GetAccountInfoAsync()).ToArray();

        leader.Cancel();
        Assert.IsInstanceOfType<OperationCanceledException>(await first.Within());
        await Task.WhenAll(waiters).Within();
        Assert.AreEqual(2, handler.TokenRequests);
    }

    [TestMethod]
    [TestCategory("AUTH-02")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_02_FailedTokenRequest_FailsItsCallers_AndIsNotKept(bool withCache) {
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler = new FakeHandler();
        handler.Script = async (r, ct) => {
            if (!r.IsToken || handler.TokenRequests > 1) return null;
            await gate.Task.ConfigureAwait(false);
            return FakeHandler.Json(500);
        };
        using var context = new FakturoidContext(handler, Options(withCache, o => o.MaxRetries = 0));
        var calls = Enumerable.Range(0, 10).Select(_ => Wait.Catch(() => context.GetAccountInfoAsync())).ToArray();
        gate.SetResult(true);

        foreach (var ex in await Task.WhenAll(calls).Within()) {
            Assert.IsInstanceOfType<FakturoidException>(ex);
            Assert.AreEqual(HttpStatusCode.InternalServerError, ((FakturoidException)ex).StatusCode);
        }
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(2, handler.TokenRequests);
    }

    [TestMethod]
    [TestCategory("AUTH-02")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_02_SecretProviderFailure_EndsOnlyItsCall(bool withCache) {
        var fail = 1;
        var handler = new FakeHandler();
        using var context = new FakturoidContext(handler, Options(withCache, o => {
            o.ClientSecret = null;
            o.ClientSecretProvider = () => Interlocked.Exchange(ref fail, 0) == 1 ? throw new InvalidOperationException("The vault is down.") : TestOptions.Secret;
        }));

        var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
        Assert.AreEqual("The vault is down.", ex?.Message);
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual("token api", handler.Kinds);
    }

    [TestMethod]
    [TestCategory("AUTH-02")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_02_OtherCredentials_DoNotDisturbAFlight(bool withCache) {
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var main = Options(withCache);
        var handler = new FakeHandler {
            Script = async (r, ct) => {
                if (!r.IsToken) return null;
                if (r.ClientId != main.ClientId) return FakeHandler.Json(500);
                await gate.Task.ConfigureAwait(false);
                return null;
            },
        };
        using var context = new FakturoidContext(handler, main);
        var calls = Enumerable.Range(0, 100).Select(_ => context.GetAccountInfoAsync()).ToArray();

        // Credentials that come and fail are added to the store and swept from it.
        for (var i = 0; i < 20; i++) {
            using var other = new FakturoidContext(handler, Options(withCache, o => o.MaxRetries = 0));
            Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => other.GetAccountInfoAsync().Within()));
        }
        gate.SetResult(true);
        await Task.WhenAll(calls).Within();
        Assert.AreEqual(1, handler.Requests.Count(r => r.IsToken && r.ClientId == main.ClientId));
    }

    [TestMethod]
    [TestCategory("AUTH-02")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_02_FailedFlightWithoutWaiters_LeavesNoUnobservedException(bool withCache) {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        var unobserved = 0;
        EventHandler<UnobservedTaskExceptionEventArgs> count = (sender, e) => Interlocked.Increment(ref unobserved);
        TaskScheduler.UnobservedTaskException += count;
        try {
            var failing = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? FakeHandler.Json(500) : null) };
            using (var context = new FakturoidContext(failing, Options(withCache, o => o.MaxRetries = 0))) {
                for (var i = 0; i < 3; i++) await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            }
            var stalled = new FakeHandler { Script = async (r, ct) => { await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false); return null; } };
            using (var context = new FakturoidContext(stalled, Options(withCache))) {
                using var caller = new CancellationTokenSource();
                var call = Wait.Catch(() => context.GetAccountInfoAsync(caller.Token));
                await Wait.Until(() => stalled.TokenRequests == 1);
                caller.Cancel();
                await call.Within();
            }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            Assert.AreEqual(0, Volatile.Read(ref unobserved));
        } finally {
            TaskScheduler.UnobservedTaskException -= count;
        }
    }

    [TestMethod]
    [TestCategory("AUTH-03")]
    [DataRow(3)]
    [DataRow(0)]
    public async Task AUTH_03_Refused_IsResentOnceWithANewToken(int maxRetries) {
        var refused = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(!r.IsToken && Interlocked.Exchange(ref refused, 1) == 0 ? FakeHandler.Json(401) : null) };
        using (var context = new FakturoidContext(handler, TestOptions.Fake(o => o.MaxRetries = maxRetries))) {
            await context.GetAccountInfoAsync().Within();
        }
        Assert.AreEqual("token api token api", handler.Kinds);
        Assert.AreNotEqual(handler.Requests[1].Authorization, handler.Requests[3].Authorization);

        var always = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(401)) };
        using (var context = new FakturoidContext(always, TestOptions.Fake(o => o.MaxRetries = maxRetries))) {
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<FakturoidException>(ex);
            Assert.AreEqual(HttpStatusCode.Unauthorized, ((FakturoidException)ex).StatusCode);
        }
        Assert.AreEqual(2, always.ApiRequests);
    }

    [TestMethod]
    [TestCategory("AUTH-03")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_03_ConcurrentRefusals_NeedOneNewToken(bool withCache) {
        string refused = null;
        var arrived = 0;
        var all = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler = new FakeHandler {
            Script = async (r, ct) => {
                if (r.IsToken || r.Authorization != "Bearer " + Volatile.Read(ref refused)) return null;

                // No refusal is answered before all twenty callers sent the refused token.
                if (Interlocked.Increment(ref arrived) == 20) all.SetResult(true);
                await all.Task.ConfigureAwait(false);
                return FakeHandler.Json(401);
            },
        };
        using var context = new FakturoidContext(handler, Options(withCache));
        Volatile.Write(ref refused, (await context.GetAccessTokenAsync().AsTask().Within()).accessToken);

        await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => context.GetAccountInfoAsync())).Within();
        Assert.AreEqual(2, handler.TokenRequests);
        Assert.AreEqual(40, handler.ApiRequests);
    }

    [TestMethod]
    [TestCategory("AUTH-03")]
    public async Task AUTH_03_Refused_IsRemovedFromTheCacheOnlyWhileItIsThere() {
        // Another process stores a newer token while the refused one is on its way: the newer one stays and is used.
        var cache = new RecordingCache();
        var handler = new FakeHandler();
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.AccessTokenCache = cache));
        var refused = (await context.GetAccessTokenAsync().AsTask().Within()).accessToken;
        var key = cache.Entries.Keys.Single();
        handler.Script = (r, ct) => {
            if (r.Authorization != "Bearer " + refused) return Task.FromResult<HttpResponseMessage>(null);
            cache.Entries[key] = new FakturoidCachedAccessToken { AccessToken = "tok-newer", TokenType = "Bearer", ExpiresAt = DateTimeOffset.UtcNow.AddHours(1) };
            return Task.FromResult<HttpResponseMessage>(FakeHandler.Json(401));
        };

        await context.GetAccountInfoAsync().Within();
        CollectionAssert.Contains(cache.Calls, "remove " + refused);
        Assert.AreEqual("tok-newer", cache.Entries[key].AccessToken);
        Assert.AreEqual("Bearer tok-newer", handler.Requests.Last().Authorization);
        Assert.AreEqual(1, handler.TokenRequests);

        // A cache that cannot remove and keeps returning the refused token: the resend still gets a new one.
        var stuck = new RecordingCache { FailRemove = true, FailSet = true, Fallback = new FakturoidCachedAccessToken { AccessToken = "tok-seeded", TokenType = "Bearer", ExpiresAt = DateTimeOffset.UtcNow.AddHours(1) } };
        var second = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.Authorization == "Bearer tok-seeded" ? FakeHandler.Json(401) : null) };
        using (var other = new FakturoidContext(second, TestOptions.Fake(o => o.AccessTokenCache = stuck))) {
            await other.GetAccountInfoAsync().Within();
        }
        Assert.AreEqual("api token api", second.Kinds);
        Assert.AreEqual("Bearer " + second.LastToken, second.Requests.Last().Authorization);
    }

    [TestMethod]
    [TestCategory("AUTH-03")]
    public async Task AUTH_03_RefusedClientCredentials_AreNotResent() {
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? FakeHandler.Json(401, "{\"error\":\"invalid_client\"}") : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake());
        var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
        Assert.IsInstanceOfType<FakturoidException>(ex);
        Assert.AreEqual(HttpStatusCode.Unauthorized, ((FakturoidException)ex).StatusCode);
        Assert.AreEqual("token", handler.Kinds);
    }

    [TestMethod]
    [TestCategory("AUTH-04")]
    public async Task AUTH_04_TokenRequests_GoThroughTheTransportOfTheOperation() {
        var handlers = new List<FakeHandler>();
        FakeHandler New() {
            var h = new FakeHandler();
            handlers.Add(h);
            return h;
        }
        using (var client = new HttpClient(New()))
        using (var context = new FakturoidContext(client, TestOptions.Fake())) await context.GetAccountInfoAsync().Within();
        using (var context = new FakturoidContext(New(), TestOptions.Fake())) await context.GetAccountInfoAsync().Within();
        using (var client = new HttpClient(New()))
        using (var context = new FakturoidContext(() => client, TestOptions.Fake())) await context.GetAccountInfoAsync().Within();
        using (var client = new HttpClient(New())) await FakturoidContext.GetCurrentUserAsync(TestOptions.Fake(), client).Within();
        foreach (var h in handlers) {
            Assert.AreEqual("token api", h.Kinds);
            Assert.AreEqual(TestOptions.Agent, h.Requests[0].UserAgent);
        }

        // Cancelling during the token request cancels the operation.
        var stalled = new FakeHandler { Script = async (r, ct) => { await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false); return null; } };
        using var caller = new CancellationTokenSource();
        using var held = new FakturoidContext(stalled, TestOptions.Fake());
        var call = Wait.Catch(() => held.GetAccountInfoAsync(caller.Token));
        await Wait.Until(() => stalled.TokenRequests == 1);
        caller.Cancel();
        var ex = await call.Within();
        Assert.IsInstanceOfType<OperationCanceledException>(ex);
        Assert.AreEqual(caller.Token, ((OperationCanceledException)ex).CancellationToken);
    }

    [TestMethod]
    [TestCategory("AUTH-04")]
    public async Task AUTH_04_NoCallerClientIsKept() {
        var fromFactory = await FactoryCallAsync();
        var fromStatic = await StaticCallAsync();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.IsFalse(fromFactory.IsAlive, "factory");
        Assert.IsFalse(fromStatic.IsAlive, "static");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<WeakReference> FactoryCallAsync() {
        var client = new HttpClient(new FakeHandler());
        using (var context = new FakturoidContext(() => client, TestOptions.Fake())) {
            await context.GetAccountInfoAsync().ConfigureAwait(false);
        }
        return new WeakReference(client);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<WeakReference> StaticCallAsync() {
        var client = new HttpClient(new FakeHandler());
        await FakturoidContext.GetCurrentUserAsync(TestOptions.Fake(), client).ConfigureAwait(false);
        return new WeakReference(client);
    }

    [TestMethod]
    [TestCategory("AUTH-03")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_03_TokenIssuedAgain_IsUsedByLaterCalls(bool withCache) {
        // The token endpoint answers with the token the API refused once; after the one resend it is a good token again.
        var refusals = 0;
        var handler = new FakeHandler {
            Script = (r, ct) => Task.FromResult<HttpResponseMessage>(
                r.IsToken ? FakeHandler.Json(200, "{\"access_token\":\"same-token\",\"token_type\":\"Bearer\",\"expires_in\":7200}")
                : Interlocked.Increment(ref refusals) == 1 ? FakeHandler.Json(401)
                : null),
        };
        using var context = new FakturoidContext(handler, Options(withCache));

        await context.GetAccountInfoAsync().Within();
        for (var i = 0; i < 10; i++) await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(2, handler.TokenRequests);
    }

    [TestMethod]
    [TestCategory("AUTH-01")]
    public async Task AUTH_01_SuppliedCacheMiss_DoesNotReuseTheBuiltInToken() {
        var clientId = TestOptions.NewClientId();
        var plain = new FakeHandler();
        using (var context = new FakturoidContext(plain, TestOptions.Fake(o => o.ClientId = clientId))) {
            await context.GetAccessTokenAsync().AsTask().Within();
        }

        // Same credentials, an empty cache of its own: it makes its own token request and publishes the token.
        var cache = new RecordingCache();
        var handler = new FakeHandler();
        using (var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.ClientId = clientId;
            o.AccessTokenCache = cache;
        }))) {
            await context.GetAccessTokenAsync().AsTask().Within();
        }
        Assert.AreEqual(1, plain.TokenRequests);
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.AreEqual(1, cache.Sets);
    }

    [TestMethod]
    [TestCategory("AUTH-02")]
    public async Task AUTH_02_FailedTokenRequest_IsThrownWithoutGrowingTheStackTrace() {
        var handler = new FakeHandler {
            Script = async (r, ct) => {
                if (!r.IsToken) return null;
                await Task.Delay(200, ct).ConfigureAwait(false);
                return FakeHandler.Json(500);
            },
        };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.MaxRetries = 0));

        var thrown = await Task.WhenAll(Enumerable.Range(0, 50).Select(_ => Wait.Catch(() => context.Pipeline.SendAsync(HttpMethod.Get, "subjects/1.json", null, default)))).Within();
        Assert.AreEqual(1, handler.TokenRequests);
        foreach (var ex in thrown) {
            Assert.IsInstanceOfType<FakturoidException>(ex);
            var frames = ex.StackTrace.Split(new[] { "RunAsync" }, StringSplitOptions.None).Length - 1;

            // The exception is shared, so frames of callers that threw at the same moment may mix; one frame per caller is what the trace had before.
            Assert.IsLessThan(25, frames, ex.StackTrace);
        }
    }

    [TestMethod]
    [TestCategory("TIME-02")]
    public async Task TIME_02_RevokeCacheCleanup_EndsLikeACall() {
        // The caller cancels while the cleanup reads the cache, and the cache fails with its own exception.
        using var caller = new CancellationTokenSource();
        var failing = new ScriptedCache((ct) => {
            caller.Cancel();
            throw new IOException("The cache is down.");
        });
        using (var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => {
            o.RefreshToken = "refresh-token-1";
            o.AccessTokenCache = failing;
        }))) {
            Assert.IsInstanceOfType<OperationCanceledException>(await Wait.Catch(() => context.RevokeRefreshTokenAsync(caller.Token)).Within());
        }

        // The cache stalls: the cleanup ends at OperationTimeout.
        var stalled = new ScriptedCache((ct) => Task.Delay(Timeout.Infinite, ct));
        using (var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => {
            o.RefreshToken = "refresh-token-2";
            o.AccessTokenCache = stalled;
            o.OperationTimeout = TimeSpan.FromMilliseconds(300);
        }))) {
            var ex = await Wait.Catch(() => context.RevokeRefreshTokenAsync()).Within();
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "OperationTimeout");
        }
    }

    // A cache whose reads run the script; it never holds a token.
    private sealed class ScriptedCache : IFakturoidAccessTokenCache {
        private readonly Func<CancellationToken, Task> get;

        internal ScriptedCache(Func<CancellationToken, Task> get) {
            this.get = get;
        }

        public async Task<FakturoidCachedAccessToken> GetAsync(string key, CancellationToken cancellationToken = default) {
            await this.get(cancellationToken).ConfigureAwait(false);
            return null;
        }

        public Task SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task RemoveAsync(string key, string accessToken, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private static FakturoidContextOptions Options(bool withCache, Action<FakturoidContextOptions> change = null) => TestOptions.Fake(o => {
        o.AccessTokenCache = withCache ? new RecordingCache() : null;
        change?.Invoke(o);
    });

    [TestMethod]
    [TestCategory("AUTH-01")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_01_Token_BelongsToTheTenantAndTheFlow(bool withCache) {
        // One OAuth application (client ID and secret), three connections: refresh token A, refresh token B and none (client credentials).
        var handler = new FakeHandler();
        var cache = withCache ? new RecordingCache() : null;
        var clientId = TestOptions.NewClientId();
        FakturoidContextOptions Tenant(string refreshToken, string account) => TestOptions.Fake(o => {
            o.ClientId = clientId;
            o.AccessTokenCache = cache;
            o.RefreshToken = refreshToken;
            o.AccountName = account;
        });
        using var a = new FakturoidContext(handler, Tenant("refresh-a", "same"));
        using var b = new FakturoidContext(handler, Tenant("refresh-b", "same"));
        using var credentials = new FakturoidContext(handler, Tenant(null, "same"));

        await a.GetAccountInfoAsync().Within();
        await b.GetAccountInfoAsync().Within();
        await credentials.GetAccountInfoAsync().Within();
        await a.GetAccountInfoAsync().Within();
        await b.GetAccountInfoAsync().Within();
        await credentials.GetAccountInfoAsync().Within();

        Assert.AreEqual(3, handler.TokenRequests);
        var tokens = handler.Requests.Where(r => r.IsToken).ToArray();
        StringAssert.Contains(tokens[0].Body, "refresh-a");
        StringAssert.Contains(tokens[1].Body, "refresh-b");
        StringAssert.Contains(tokens[2].Body, "client_credentials");
        var api = handler.Requests.Where(r => !r.IsToken).Select(r => r.Authorization).ToArray();
        Assert.HasCount(6, api);
        Assert.AreEqual(3, api.Distinct().Count());
        Assert.AreEqual(api[0], api[3]);
        Assert.AreEqual(api[1], api[4]);
        Assert.AreEqual(api[2], api[5]);
    }

    [TestMethod]
    [TestCategory("AUTH-03")]
    [DataRow("POST", 0)]
    [DataRow("POST", 3)]
    [DataRow("PATCH", 0)]
    [DataRow("PATCH", 3)]
    public async Task AUTH_03_RefusedWrite_IsResentOnceWithTheSameBodyAndANewToken(string method, int maxRetries) {
        var refused = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(!r.IsToken && Interlocked.Exchange(ref refused, 1) == 0 ? FakeHandler.Json(401) : null) };
        using (var context = new FakturoidContext(handler, TestOptions.Fake(o => o.MaxRetries = maxRetries))) {
            await context.Pipeline.SendAsync(new HttpMethod(method), "subjects.json", "{\"name\":\"A\"}", default).Within();
        }
        Assert.AreEqual("token api token api", handler.Kinds);
        var sent = handler.Requests.Where(r => !r.IsToken).ToArray();
        Assert.AreEqual(method, sent[1].Method);
        Assert.AreEqual("{\"name\":\"A\"}", sent[0].Body);
        Assert.AreEqual(sent[0].Body, sent[1].Body);
        Assert.AreNotSame(sent[0].Message, sent[1].Message);
        Assert.AreNotEqual(sent[0].Authorization, sent[1].Authorization);

        // Refused again: exactly two requests, whatever the retry settings.
        var always = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(401)) };
        using (var context = new FakturoidContext(always, TestOptions.Fake(o => {
            o.MaxRetries = maxRetries;
            o.AllowWriteRetries = true;
        }))) {
            var ex = await Wait.Catch(() => context.Pipeline.SendAsync(new HttpMethod(method), "subjects.json", "{}", default).Within());
            Assert.IsInstanceOfType<FakturoidException>(ex);
            Assert.AreEqual(HttpStatusCode.Unauthorized, ((FakturoidException)ex).StatusCode);
        }
        Assert.AreEqual(2, always.ApiRequests);
    }

}
