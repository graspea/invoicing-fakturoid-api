using System.Diagnostics.Tracing;
using System.Globalization;

namespace Graspea.Fakturoid.Client.Tests;

/// <summary>
/// AUTH-05: a refresh token returned in the answer to a refresh_token grant is handed to the application, by the call that led the token request,
/// after the access token is published; the documented answer hands over nothing.
/// </summary>
[TestClass]
public sealed class RefreshTokenHandoverTests : TestBase {
    private const string Refresh = "refresh-token-4d9a";
    private const string Rotated = "rotated-token-8c1e";
    private const string RotatedField = "\"" + Rotated + "\"";

    private sealed class Calls {
        private readonly List<FakturoidRefreshTokenRotation> seen = new();
        private readonly List<CancellationToken> tokens = new();

        internal FakturoidRefreshTokenRotation[] Seen { get { lock (this.seen) return this.seen.ToArray(); } }

        internal CancellationToken[] Tokens { get { lock (this.seen) return this.tokens.ToArray(); } }

        internal Func<FakturoidRefreshTokenRotation, CancellationToken, Task> Handler(Func<CancellationToken, Task> inside = null) => async (rotation, token) => {
            lock (this.seen) {
                this.seen.Add(rotation);
                this.tokens.Add(token);
            }
            if (inside != null) await inside(token).ConfigureAwait(false);
        };
    }

    private static FakturoidContextOptions Options(Calls calls, bool withCache, Action<FakturoidContextOptions> change = null, Func<CancellationToken, Task> inside = null) => TestOptions.Fake(o => {
        o.RefreshToken = Refresh;
        o.AccessTokenCache = withCache ? new RecordingCache() : null;
        if (calls != null) o.OnRefreshTokenRotated = calls.Handler(inside);
        change?.Invoke(o);
    });

    [TestMethod]
    [TestCategory("AUTH-05")]
    [DataRow(null, false)]
    [DataRow("null", false)]
    [DataRow("\"\"", false)]
    [DataRow("\"   \"", false)]
    [DataRow("\"" + Refresh + "\"", true)]
    [DataRow("\"" + Refresh + "\"", false)]
    public async Task AUTH_05_DocumentedAnswer_HandsNothingOver(string field, bool withCache) {
        var calls = new Calls();
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { RefreshTokenField = field };
        using var context = new FakturoidContext(handler, Options(calls, withCache, o => o.Observer = observer));
        await context.GetAccountInfoAsync().Within();
        Assert.IsEmpty(calls.Seen);
        Assert.IsFalse(observer.Tokens.Single().RefreshTokenRotated);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    public async Task AUTH_05_CaseOnlyDifference_IsARotation() {
        var calls = new Calls();
        var observer = new SnapshotObserver();
        var upper = Refresh.ToUpperInvariant();
        var handler = new FakeHandler { RefreshTokenField = "\"" + upper + "\"" };
        using var context = new FakturoidContext(handler, Options(calls, false, o => o.Observer = observer));
        await context.GetAccountInfoAsync().Within();
        var seen = calls.Seen.Single();
        Assert.AreEqual(Refresh, seen.PreviousRefreshToken);
        Assert.AreEqual(upper, seen.RefreshToken);
        Assert.IsTrue(observer.Tokens.Single().RefreshTokenRotated);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_05_Rotated_HandsOverBothValues_AndTheCallContinues(bool withCache) {
        var calls = new Calls();
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        var options = Options(calls, withCache, o => o.Observer = observer);
        using var context = new FakturoidContext(handler, options);
        await context.GetAccountInfoAsync().Within();
        var seen = calls.Seen.Single();
        Assert.AreEqual(Refresh, seen.PreviousRefreshToken);
        Assert.AreEqual(Rotated, seen.RefreshToken);
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.AreEqual(1, handler.ApiRequests);
        Assert.IsTrue(observer.Tokens.Single().RefreshTokenRotated);
        Assert.IsNull(observer.AssertOnce().Error);

        // The token is in use afterwards, and the context keeps its own refresh token.
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.HasCount(1, calls.Seen);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_05_Rotated_NoHandler_KeepsTheBehaviourOfEarlierVersions(bool withCache) {
        var clock = new FakeClock();
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        using var context = new FakturoidContext(handler, Options(null, withCache, o => {
            o.Observer = observer;
            o.UtcNow = () => clock.Now;
        }));
        await context.GetAccountInfoAsync().Within();
        Assert.IsTrue(observer.Tokens.Single().RefreshTokenRotated);

        // Two hours later the original refresh token is sent again.
        clock.Advance(TimeSpan.FromHours(2));
        await context.GetAccountInfoAsync().Within();
        var tokens = handler.Requests.Where(r => r.IsToken).ToArray();
        Assert.HasCount(2, tokens);
        Assert.IsTrue(tokens.All(r => r.Body.Contains(Refresh) && !r.Body.Contains(Rotated)));
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_05_HandedOverOnce_ByTheLeader(bool withCache) {
        var calls = new Calls();
        var handler = new FakeHandler {
            RefreshTokenField = RotatedField,
            Script = async (r, ct) => {
                if (r.IsToken) await Task.Delay(50, ct).ConfigureAwait(false);
                return null;
            },
        };
        var cache = withCache ? new RecordingCache() : null;
        var first = Options(calls, false, o => {
            o.AccessTokenCache = cache;
            o.AccountName = "first";
        });
        var second = Options(calls, false, o => {
            o.AccessTokenCache = cache;
            o.AccountName = "second";
            o.ClientId = first.ClientId;
        });
        using var a = new FakturoidContext(handler, first);
        using var b = new FakturoidContext(handler, second);
        await Task.WhenAll(Enumerable.Range(0, 50).Select(i => (i % 2 == 0 ? a : b).GetAccountInfoAsync())).Within();
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.AreEqual(50, handler.ApiRequests);
        var seen = calls.Seen.Single();
        Assert.AreEqual(Refresh, seen.PreviousRefreshToken);
        Assert.AreEqual(Rotated, seen.RefreshToken);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    public async Task AUTH_05_HandlerOfTheLeaderRuns() {
        // The call that led the token request has no function: nothing is handed over, although another context of the credential has one.
        var calls = new Calls();
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        var plain = Options(null, false);
        var armed = Options(calls, false, o => o.ClientId = plain.ClientId);
        using var a = new FakturoidContext(handler, plain);
        using var b = new FakturoidContext(handler, armed);
        await a.GetAccountInfoAsync().Within();
        await b.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.IsEmpty(calls.Seen);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_05_WaitersDoNotWaitForTheHandler(bool withCache) {
        var calls = new Calls();
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        using var context = new FakturoidContext(handler, Options(calls, withCache, inside: _ => gate.Task));
        var leader = context.GetAccountInfoAsync();
        await Wait.Until(() => calls.Seen.Length == 1);

        // The leader is inside the function; the access token is already published.
        await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => context.GetAccountInfoAsync())).Within(5000);
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.IsFalse(leader.IsCompleted);

        gate.SetResult(true);
        await leader.Within();
        Assert.HasCount(1, calls.Seen);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_05_FollowersOfAPendingFlight_DoNotWaitForTheHandler(bool handlerFails) {
        var calls = new Calls();
        var tokenGate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handlerGate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler = new FakeHandler {
            RefreshTokenField = RotatedField,
            Script = async (r, ct) => {
                if (r.IsToken) await tokenGate.Task.ConfigureAwait(false);
                return null;
            },
        };
        using var context = new FakturoidContext(handler, Options(calls, false, inside: async _ => {
            await handlerGate.Task.ConfigureAwait(false);
            if (handlerFails) throw new InvalidOperationException("no store");
        }));
        var leader = Wait.Catch(() => context.GetAccountInfoAsync());
        await Wait.Until(() => handler.TokenRequests == 1);

        // The followers join the flight while the token request is pending.
        var followers = Task.WhenAll(Enumerable.Range(0, 10).Select(_ => context.GetAccountInfoAsync()));
        await Wait.Pause(100);
        Assert.IsFalse(followers.IsCompleted);
        tokenGate.SetResult(true);
        await followers.Within(5000);
        Assert.IsFalse(leader.IsCompleted);
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.AreEqual(10, handler.ApiRequests);

        handlerGate.SetResult(true);
        var ex = await leader.Within();
        if (handlerFails) Assert.IsInstanceOfType<FakturoidRefreshTokenHandoverException>(ex);
        else Assert.IsNull(ex);
        Assert.HasCount(1, calls.Seen);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_05_ReentrantHandler_DoesNotDeadlock(bool withCache) {
        var calls = new Calls();
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        var cache = withCache ? new RecordingCache() : null;
        var inner = 0;
        var outer = Options(calls, false, o => o.AccessTokenCache = cache, async token => {
            if (Interlocked.Exchange(ref inner, 1) != 0) return;

            // A context with the refresh token that was sent finds the published token; one with the new refresh token requests its own: the token of the answer is not carried over to the new refresh token.
            var sameKey = Options(null, false, o => {
                o.AccessTokenCache = cache;
                o.ClientId = currentClient.ClientId;
            });
            using var withOld = new FakturoidContext(handler, sameKey);
            await withOld.GetAccountInfoAsync(token).ConfigureAwait(false);
            var other = Options(null, false, o => {
                o.AccessTokenCache = cache;
                o.ClientId = currentClient.ClientId;
                o.RefreshToken = Rotated;
            });
            using var withNew = new FakturoidContext(handler, other);
            await withNew.GetAccountInfoAsync(token).ConfigureAwait(false);
        });
        currentClient = outer;
        using var context = new FakturoidContext(handler, outer);
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(2, handler.TokenRequests);
    }

    private static FakturoidContextOptions currentClient;

    [TestMethod]
    [TestCategory("AUTH-05")]
    public async Task AUTH_05_HandlerFails_OnlyTheLeaderFails_NotRetried() {
        var calls = new Calls();
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        var failure = new HttpRequestException("The store is down.");
        using var context = new FakturoidContext(handler, Options(calls, false, o => {
            o.MaxRetries = 3;
            o.Observer = observer;
        }, async _ => {
            await gate.Task.ConfigureAwait(false);
            throw failure;
        }));
        var leader = Wait.Catch(() => context.GetAccountInfoAsync());
        await Wait.Until(() => calls.Seen.Length == 1);

        // The others keep the access token while the leader's function is still running.
        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => context.GetAccountInfoAsync())).Within(5000);
        gate.SetResult(true);
        var ex = (await leader.Within()) as FakturoidRefreshTokenHandoverException;
        Assert.IsNotNull(ex);
        Assert.AreSame(failure, ex.InnerException);
        Assert.IsNotNull(ex.Errors);
        Assert.IsEmpty(ex.Errors);
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.AreEqual(5, handler.ApiRequests);
        var ended = observer.Ended.Single(o => o.Error != null);
        Assert.AreEqual("refresh_token_handover", ended.ErrorType);
        Assert.AreEqual("not_retryable", ended.FailureCause);
        Assert.AreEqual(0, ended.Retries);

        // Later calls need no token request and the function is not called again for that answer.
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, handler.TokenRequests);
        Assert.HasCount(1, calls.Seen);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    public async Task AUTH_05_HandlerThrowsSynchronously_OrReturnsNull() {
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        var throwing = TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.OnRefreshTokenRotated = (rotation, token) => throw new InvalidOperationException("no store");
        });
        using (var context = new FakturoidContext(handler, throwing)) {
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync()).Within();
            Assert.IsInstanceOfType<FakturoidRefreshTokenHandoverException>(ex);
            Assert.IsInstanceOfType<InvalidOperationException>(ex.InnerException);
            Assert.IsNotNull(((FakturoidException)ex).Errors);
            Assert.IsEmpty(((FakturoidException)ex).Errors);
            StringAssert.DoesNotMatch(ex.Message, new System.Text.RegularExpressions.Regex(Rotated + "|" + Refresh));
        }

        var nothing = TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.OnRefreshTokenRotated = (rotation, token) => null;
        });
        using (var context = new FakturoidContext(handler, nothing)) await context.GetAccountInfoAsync().Within();
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_05_CancelDuringHandler_EndsTheCallAsCancelled(bool ignoresToken) {
        var calls = new Calls();
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        using var source = new CancellationTokenSource();
        using var context = new FakturoidContext(handler, Options(calls, false, o => o.Observer = observer, token => ignoresToken ? gate.Task : Task.Delay(Timeout.Infinite, token)));
        var call = Wait.Catch(() => context.GetAccountInfoAsync(source.Token));
        await Wait.Until(() => calls.Seen.Length == 1);
        source.Cancel();
        var ex = await call.Within(1000);
        Assert.IsInstanceOfType<OperationCanceledException>(ex);

        // The function got the token of the call, not a token that cannot be cancelled.
        var given = calls.Tokens.Single();
        Assert.IsTrue(given.CanBeCanceled);
        Assert.IsTrue(given.IsCancellationRequested);
        Assert.IsTrue(observer.Ended.Single().Canceled);
        Assert.AreEqual(0, handler.ApiRequests);

        // The access token stays in use for the others.
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, handler.TokenRequests);
        gate.SetResult(true);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    public async Task AUTH_05_CancelDuringHandlerThatCompletesAtOnce_EndsTheCall() {
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        using var source = new CancellationTokenSource();
        var options = TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.OnRefreshTokenRotated = (rotation, token) => {
                source.Cancel();
                return Task.CompletedTask;
            };
        });
        using var context = new FakturoidContext(handler, options);
        var ex = await Wait.Catch(() => context.GetAccessTokenAsync(source.Token).AsTask()).Within();
        Assert.IsInstanceOfType<OperationCanceledException>(ex);
    }

    // Without a function the cancel check after the hand-over does not run: a cancel while the cache stores the token keeps the behaviour of 3.4.
    [TestMethod]
    [TestCategory("AUTH-05")]
    public async Task AUTH_05_NoHandler_CancelWhileCaching_ReturnsTheToken() {
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        using var source = new CancellationTokenSource();
        var options = TestOptions.Fake(o => {
            o.RefreshToken = Refresh;
            o.AccessTokenCache = new CancelOnSetCache(source);
        });
        using var context = new FakturoidContext(handler, options);
        var token = await context.GetAccessTokenAsync(source.Token).AsTask().Within();
        Assert.IsTrue(source.IsCancellationRequested);
        Assert.IsFalse(string.IsNullOrEmpty(token.accessToken));
    }

    private sealed class CancelOnSetCache : IFakturoidAccessTokenCache {
        private readonly CancellationTokenSource caller;

        internal CancelOnSetCache(CancellationTokenSource caller) {
            this.caller = caller;
        }

        public Task<FakturoidCachedAccessToken> GetAsync(string key, CancellationToken cancellationToken = default) => Task.FromResult<FakturoidCachedAccessToken>(null);

        public Task SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken = default) {
            this.caller.Cancel();
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key, string accessToken, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    public async Task AUTH_05_ClientCredentialsAnswer_IsIgnored() {
        var calls = new Calls();
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        using var context = new FakturoidContext(handler, Options(calls, false, o => {
            o.RefreshToken = null;
            o.Observer = observer;
        }));
        await context.GetAccountInfoAsync().Within();
        Assert.IsEmpty(calls.Seen);
        Assert.AreEqual("client_credentials", observer.Tokens.Single().GrantType);
        Assert.IsFalse(observer.Tokens.Single().RefreshTokenRotated);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    public async Task AUTH_05_ExchangeNeverCallsTheHandler_StaticCurrentUserDoes() {
        var calls = new Calls();
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        using var client = new HttpClient(handler);
        var token = await FakturoidContext.ExchangeAuthorizationCodeAsync(Options(calls, false, o => o.RefreshToken = null), "code-1", "https://example.invalid/callback", client).Within();
        Assert.AreEqual(Rotated, token.RefreshToken);
        Assert.IsEmpty(calls.Seen);

        await FakturoidContext.GetCurrentUserAsync(Options(calls, false), client).Within();
        Assert.AreEqual(Rotated, calls.Seen.Single().RefreshToken);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    public void AUTH_05_Rotation_ToStringHoldsNoToken() {
        var text = new FakturoidRefreshTokenRotation(Refresh, Rotated).ToString();
        Assert.AreEqual(nameof(FakturoidRefreshTokenRotation), text);
    }

    [TestMethod]
    [TestCategory("AUTH-05")]
    [TestCategory("LOG-01")]
    [DataRow(false)]
    [DataRow(true)]
    public async Task AUTH_05_RotatedToken_NeverAppearsInPayloadsTelemetryEventsOrCache(bool fails) {
        using var events = new EventCollector();
        using var spans = new ActivityCollector();
        using var metrics = new MetricCollector();
        var cache = new RecordingCache();
        var calls = new Calls();
        var handler = new FakeHandler { RefreshTokenField = RotatedField };
        var options = Options(calls, false, o => {
            o.AccessTokenCache = cache;
            o.UseOpenTelemetry();
        }, _ => fails ? throw new InvalidOperationException("no store") : Task.CompletedTask);
        using var context = new FakturoidContext(handler, options);
        var ex = await Wait.Catch(() => context.GetAccountInfoAsync()).Within();
        await context.GetAccountInfoAsync().Within();

        var texts = new List<string>();
        if (ex != null) {
            texts.Add(ex.Message);
            texts.Add(ex.ToString());
        }
        foreach (var e in events.Events) texts.AddRange(e.Payload.Select(p => Convert.ToString(p, CultureInfo.InvariantCulture)));
        foreach (var span in spans.Own) {
            texts.Add(span.DisplayName);
            texts.Add(span.StatusDescription);
            texts.AddRange(span.TagObjects.Select(t => t.Key + "=" + Convert.ToString(t.Value, CultureInfo.InvariantCulture)));
        }
        foreach (var measure in metrics.Measurements) texts.AddRange(measure.Tags.Select(t => t.Key + "=" + Convert.ToString(t.Value, CultureInfo.InvariantCulture)));
        texts.AddRange(cache.Entries.Select(e => e.Key + e.Value.AccessToken + e.Value.TokenType));
        texts.Add(new FakturoidRefreshTokenRotation(Refresh, Rotated).ToString());
        texts.RemoveAll(t => t == null);
        Assert.IsGreaterThan(5, texts.Count);
        Assert.IsFalse(texts.Any(t => t.Contains(Rotated)), "The rotated refresh token is in an event, a span, a metric, an exception or the cache.");
        Assert.AreEqual(fails, ex != null);
    }
}
