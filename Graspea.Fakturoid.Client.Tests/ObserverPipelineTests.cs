using System.Collections.Concurrent;
using System.Diagnostics.Tracing;
using System.Net;
using System.Text.RegularExpressions;

namespace Graspea.Fakturoid.Client.Tests;

/// <summary>
/// OTEL-04 and OTEL-05: what the observer sees of the pipeline. Every exit of an operation ends it once, the retries and token requests are reported
/// with their causes and sources, a failing observer changes nothing, and the operation names hold no identifier.
/// </summary>
[TestClass]
public sealed class ObserverPipelineTests : TestBase {

    private const string Slug = "slug-7e3b";
    private const int BigId = 731942;

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Success_OperationAndLeaderTokenRequest() {
        var observer = new SnapshotObserver();
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => o.Observer = observer));

        await context.GetAccountInfoAsync().Within();
        CollectionAssert.AreEqual(new[] { "start", "token-start", "token-end", "end" }, observer.Log);
        var ended = observer.Ended.Single();
        Assert.AreEqual("GET account.json", ended.Name);
        Assert.AreEqual("GET", ended.Method);
        Assert.AreEqual("acc", ended.AccountName);
        Assert.AreEqual(200, ended.StatusCode);
        Assert.AreEqual(0, ended.Retries);
        Assert.IsFalse(ended.TokenRefused);
        Assert.IsNull(ended.Error);
        Assert.IsNull(ended.ErrorType);
        Assert.IsNull(ended.FailureCause);
        Assert.IsFalse(ended.Canceled);
        var token = observer.Tokens.Single();
        Assert.AreEqual("client_credentials", token.GrantType);
        Assert.AreEqual(200, token.StatusCode);
        Assert.IsNull(token.ErrorType);
        Assert.IsFalse(token.Abandoned);
        observer.AssertStatesMatched();

        // The token is in the store now: no token request, the same one operation per call.
        observer.Clear();
        await context.GetAccountInfoAsync().Within();
        CollectionAssert.AreEqual(new[] { "start", "end" }, observer.Log);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_RefreshTokenGrant_AndTokenOnlyOperation() {
        var observer = new SnapshotObserver();
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => {
            o.Observer = observer;
            o.RefreshToken = "refresh-token-3d9a";
        }));

        await context.GetAccessTokenAsync().AsTask().Within();
        var ended = observer.Ended.Single();
        Assert.AreEqual("GetAccessToken", ended.Name);
        Assert.IsNull(ended.Method);
        Assert.IsNull(ended.Event);
        Assert.AreEqual("refresh_token", observer.Tokens.Single().GrantType);
        CollectionAssert.AreEqual(new[] { "start", "token-start", "token-end", "end" }, observer.Log);

        observer.Clear();
        await context.GetAccessTokenAsync().AsTask().Within();
        CollectionAssert.AreEqual(new[] { "start", "end" }, observer.Log);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_StaticCalls_HaveNoAccountName() {
        var observer = new SnapshotObserver();
        var handler = new FakeHandler();
        using var client = new HttpClient(handler);
        var user = await FakturoidContext.GetCurrentUserAsync(TestOptions.Fake(o => o.Observer = observer), client).Within();
        Assert.IsNotNull(user);
        var ended = observer.Ended.Single();
        Assert.AreEqual("GET user.json", ended.Name);
        Assert.IsNull(ended.AccountName);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_ProxyCalls_GiveTheNamesOfTheirShape() {
        var observer = new SnapshotObserver();
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => {
            o.Observer = observer;
            o.AccountName = Slug;
        }));

        await context.Invoices.SelectSingleAsync(BigId).Within();
        await context.Invoices.LockAsync(BigId).Within();
        await context.Invoices.DownloadPdfAsync(BigId).Within();
        await context.Users.SelectCurrentAsync().Within();
        await context.Invoices.DeleteAsync(BigId).Within();

        var names = observer.Ended.Select(e => e.Name).ToArray();
        CollectionAssert.AreEqual(new[] { "GET invoices/{id}.json", "POST invoices/{id}/fire.json", "GET invoices/{id}/download.pdf", "GET user.json", "DELETE invoices/{id}.json" }, names);
        Assert.AreEqual("lock", observer.Ended[1].Event);
        Assert.IsNull(observer.Ended[0].Event);
        foreach (var name in names) AssertAnonymous(name);
        Assert.IsTrue(observer.Ended.All(e => e.AccountName == Slug), "The slug belongs to the payload, never to a name.");
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Revoke_AndExchange_AreOperationsOfTheirOwn() {
        var observer = new SnapshotObserver();
        var handler = new FakeHandler();
        using (var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.Observer = observer;
            o.RefreshToken = "refresh-token-6c2e";
        }))) {
            await context.RevokeRefreshTokenAsync().Within();
        }
        var revoked = observer.Ended.Single();
        Assert.AreEqual("POST oauth/revoke", revoked.Name);
        Assert.IsNull(revoked.ErrorType);
        Assert.AreEqual(0, observer.Tokens.Count, "Revoke uses the client credentials, not a token.");

        observer.Clear();
        using var client = new HttpClient(handler);
        var tokens = await FakturoidContext.ExchangeAuthorizationCodeAsync(TestOptions.Fake(o => o.Observer = observer), "code-1", "https://example.com/callback", client).Within();
        Assert.IsNotNull(tokens);
        var exchanged = observer.Ended.Single();
        Assert.AreEqual("POST oauth/token", exchanged.Name);
        Assert.AreEqual(200, exchanged.StatusCode);
        Assert.AreEqual(0, observer.Tokens.Count, "An exchange is an operation, not a token request of the store.");
    }

    // The exits of an operation: every one ends it once.

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_SecretProviderThrows() {
        var observer = new SnapshotObserver();
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => {
            o.Observer = observer;
            o.ClientSecret = null;
            o.ClientSecretProvider = () => throw new IOException("The vault is down.");
        }));

        var ex = await Wait.Catch(() => context.GetAccountInfoAsync()).Within();
        Assert.IsInstanceOfType<IOException>(ex);
        var ended = observer.AssertOnce();
        Assert.AreSame(ex, ended.Error);
        Assert.AreEqual(typeof(IOException).FullName, ended.ErrorType);
        Assert.AreEqual("not_retryable", ended.FailureCause);
        Assert.IsNull(ended.StatusCode);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_FactoryReturnsNull() {
        var observer = new SnapshotObserver();
        using var context = new FakturoidContext(() => null, TestOptions.Fake(o => o.Observer = observer));

        var ex = await Wait.Catch(() => context.GetAccountInfoAsync()).Within();
        Assert.IsInstanceOfType<InvalidOperationException>(ex);
        var ended = observer.AssertOnce();
        Assert.AreEqual(typeof(InvalidOperationException).FullName, ended.ErrorType);
        Assert.AreEqual("not_retryable", ended.FailureCause);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_UnusableExchangeToken() {
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? FakeHandler.Json(200, "{}") : null) };
        using var client = new HttpClient(handler);

        var ex = await Wait.Catch(() => FakturoidContext.ExchangeAuthorizationCodeAsync(TestOptions.Fake(o => o.Observer = observer), "code-1", "https://example.com/callback", client)).Within();
        Assert.IsInstanceOfType<FakturoidException>(ex);
        var ended = observer.AssertOnce();
        Assert.AreEqual("unusable_token", ended.ErrorType);
        Assert.AreEqual("not_retryable", ended.FailureCause);
        Assert.AreEqual(200, ended.StatusCode);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_InvalidGrantOfTheExchange() {
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? FakeHandler.Json(400, "{\"error\":\"invalid_grant\"}") : null) };
        using var client = new HttpClient(handler);

        var ex = await Wait.Catch(() => FakturoidContext.ExchangeAuthorizationCodeAsync(TestOptions.Fake(o => o.Observer = observer), "code-1", "https://example.com/callback", client)).Within();
        Assert.IsInstanceOfType<FakturoidInvalidGrantException>(ex);
        var ended = observer.AssertOnce();
        Assert.AreEqual("invalid_grant", ended.ErrorType);
        Assert.AreEqual(400, ended.StatusCode);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_RevokeCleanupTimeout() {
        var observer = new SnapshotObserver();
        var stalled = new StalledCache();
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => {
            o.Observer = observer;
            o.RefreshToken = "refresh-token-9f4b";
            o.AccessTokenCache = stalled;
            o.OperationTimeout = TimeSpan.FromMilliseconds(300);
        }));

        var ex = await Wait.Catch(() => context.RevokeRefreshTokenAsync()).Within();
        Assert.IsInstanceOfType<TimeoutException>(ex);
        var ended = observer.AssertOnce();
        Assert.AreEqual("POST oauth/revoke", ended.Name);
        Assert.AreEqual(typeof(TimeoutException).FullName, ended.ErrorType);
        Assert.AreEqual("operation_timeout", ended.FailureCause);
        Assert.IsFalse(ended.Canceled);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_JsonException_AfterA200() {
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(200, "this is not json")) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Observer = observer));

        var ex = await Wait.Catch(() => context.Subjects.SelectSingleAsync(7)).Within();
        Assert.IsInstanceOfType<System.Text.Json.JsonException>(ex);
        var ended = observer.AssertOnce();
        Assert.AreSame(ex, ended.Error);
        Assert.AreEqual(ex.GetType().FullName, ended.ErrorType);
        Assert.AreEqual("not_retryable", ended.FailureCause);
        Assert.AreEqual(200, ended.StatusCode);
        Assert.AreEqual("GET subjects/{id}.json", ended.Name);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_FormatException_AfterA201() {
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(201, "{}")) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Observer = observer));

        var ex = await Wait.Catch(() => context.Subjects.CreateAsync(new FakturoidSubject { Name = "A" })).Within();
        Assert.IsInstanceOfType<FormatException>(ex);
        var ended = observer.AssertOnce();
        Assert.AreEqual(typeof(FormatException).FullName, ended.ErrorType);
        Assert.AreEqual(201, ended.StatusCode);
        Assert.AreEqual("POST subjects.json", ended.Name);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_OperationTimeoutDuringAWait() {
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(503)) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.Observer = observer;
            o.RetryBaseDelay = TimeSpan.FromMilliseconds(1);
            o.OperationTimeout = TimeSpan.FromMilliseconds(300);
            o.Delay = (delay, ct) => Task.Delay(Timeout.Infinite, ct);
        }));

        var ex = await Wait.Catch(() => context.GetAccountInfoAsync()).Within();
        Assert.IsInstanceOfType<TimeoutException>(ex);
        var ended = observer.AssertOnce();
        Assert.AreEqual(typeof(TimeoutException).FullName, ended.ErrorType);
        Assert.AreEqual("operation_timeout", ended.FailureCause);
        Assert.AreEqual(1, ended.Retries);
        Assert.AreEqual(1, observer.Retries.Count);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_CancelDuringTheTokenRequest_AbandonsIt() {
        var observer = new SnapshotObserver();
        using var caller = new CancellationTokenSource();
        var handler = new FakeHandler {
            Script = async (r, ct) => {
                if (!r.IsToken) return null;
                caller.Cancel();
                await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false);
                return null;
            },
        };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Observer = observer));

        var ex = await Wait.Catch(() => context.GetAccountInfoAsync(caller.Token)).Within();
        Assert.IsInstanceOfType<OperationCanceledException>(ex);
        var ended = observer.AssertOnce();
        Assert.IsTrue(ended.Canceled);
        Assert.IsNull(ended.ErrorType);
        Assert.IsNull(ended.FailureCause);
        Assert.AreSame(ex, ended.Error);
        var token = observer.Tokens.Single();
        Assert.IsTrue(token.Abandoned);
        Assert.IsNull(token.ErrorType);
        CollectionAssert.AreEqual(new[] { "start", "token-start", "token-end", "end" }, observer.Log);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_CancelDuringTheWait() {
        var observer = new SnapshotObserver();
        using var caller = new CancellationTokenSource();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(503)) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.Observer = observer;
            o.Delay = (delay, ct) => {
                caller.Cancel();
                return Task.Delay(Timeout.Infinite, ct);
            };
        }));

        var ex = await Wait.Catch(() => context.GetAccountInfoAsync(caller.Token)).Within();
        Assert.IsInstanceOfType<OperationCanceledException>(ex);
        var ended = observer.AssertOnce();
        Assert.IsTrue(ended.Canceled);
        Assert.IsNull(ended.ErrorType);
        Assert.AreEqual(1, ended.Retries);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_CancelDuringADownload() {
        var observer = new SnapshotObserver();
        using var caller = new CancellationTokenSource();
        var handler = new FakeHandler {
            Script = (r, ct) => {
                if (r.IsToken) return Task.FromResult<HttpResponseMessage>(null);
                caller.CancelAfter(100);
                return Task.FromResult<HttpResponseMessage>(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(new StallStream(3)) });
            },
        };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Observer = observer));
        using var destination = new MemoryStream();

        var ex = await Wait.Catch(() => context.Invoices.DownloadPdfAsync(7, destination, caller.Token)).Within();
        Assert.IsInstanceOfType<OperationCanceledException>(ex);
        var ended = observer.AssertOnce();
        Assert.IsTrue(ended.Canceled);
        Assert.AreEqual(200, ended.StatusCode);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_PreCancelledCall_IsNotObserved() {
        var observer = new SnapshotObserver();
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => o.Observer = observer));
        using var caller = new CancellationTokenSource();
        caller.Cancel();

        Assert.IsInstanceOfType<OperationCanceledException>(await Wait.Catch(() => context.GetAccountInfoAsync(caller.Token)).Within());
        Assert.IsInstanceOfType<OperationCanceledException>(await Wait.Catch(() => context.Subjects.SelectSingleAsync(7, caller.Token)).Within());
        Assert.IsInstanceOfType<OperationCanceledException>(await Wait.Catch(() => context.Invoices.DownloadPdfAsync(7, new MemoryStream(), caller.Token)).Within());
        Assert.AreEqual(0, observer.Log.Length);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_Exit_OperationStartingThrows_StillEnds_WithoutState() {
        var observer = new SnapshotObserver { ThrowInStarting = true };
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => o.Observer = observer));

        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, observer.Ended.Count);
        Assert.IsNull(observer.Ended[0].State);
    }

    // Retries, causes and sources.

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_Retries_AreReportedWithTheirSource() {
        var observer = new SnapshotObserver();
        var served = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : Interlocked.Increment(ref served) <= 2 ? FakeHandler.Json(503) : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Observer = observer));

        await context.GetAccountInfoAsync().Within();
        var ended = observer.AssertOnce();
        Assert.AreEqual(2, ended.Retries);
        Assert.AreEqual(200, ended.StatusCode);
        Assert.IsNull(ended.ErrorType);
        Assert.AreEqual(2, observer.Retries.Count);
        Assert.IsTrue(observer.Retries.All(r => r.ErrorType == "503" && r.DelaySource == "back_off" && r.Delay > TimeSpan.Zero));
        CollectionAssert.AreEqual(new[] { 1, 2 }, observer.Retries.Select(r => r.Attempt).ToArray());
        CollectionAssert.AreEqual(new[] { 1, 2 }, observer.Retries.Select(r => r.OperationRetries).ToArray());
        CollectionAssert.AreEqual(new[] { "start", "token-start", "token-end", "retry", "retry", "end" }, observer.Log);
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_DelaySources_RetryAfter_RateLimitReset_BackOff() {
        // 429 with Retry-After; 429 with only the rate-limit reset; 503 with Retry-After; 429 without any signal.
        foreach (var (response, source) in new (Func<HttpResponseMessage>, string)[] {
            (() => Header(FakeHandler.Json(429), "Retry-After", "2"), "retry_after"),
            (() => Header(Header(FakeHandler.Json(429), "Retry-After", "2"), "X-RateLimit", "default;r=0;t=9"), "retry_after"),
            (() => Header(FakeHandler.Json(429), "X-RateLimit", "default;r=0;t=9"), "rate_limit_reset"),
            (() => Header(FakeHandler.Json(503), "Retry-After", "3"), "retry_after"),
            (() => FakeHandler.Json(429), "back_off"),
        }) {
            var observer = new SnapshotObserver();
            var served = 0;
            var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : Interlocked.Increment(ref served) == 1 ? response() : null) };
            using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Observer = observer));

            await context.GetAccountInfoAsync().Within();
            Assert.AreEqual(source, observer.Retries.Single().DelaySource, source);
        }
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_FailureCauses_AreSplit() {
        // not_retryable: a status the retry table does not retry, and a write without the opt-in.
        var notRetryable = await RunAsync(FakeHandler.Json(422), o => { });
        Assert.AreEqual("not_retryable", notRetryable.FailureCause);
        Assert.AreEqual("422", notRetryable.ErrorType);
        Assert.AreEqual(0, notRetryable.Retries);

        // retries_exhausted
        var exhausted = await RunAsync(FakeHandler.Json(503), o => o.MaxRetries = 2);
        Assert.AreEqual("retries_exhausted", exhausted.FailureCause);
        Assert.AreEqual("503", exhausted.ErrorType);
        Assert.AreEqual(2, exhausted.Retries);

        // MaxRetries 0: nothing to retry with, so the retries are used up at once.
        var none = await RunAsync(FakeHandler.Json(503), o => o.MaxRetries = 0);
        Assert.AreEqual("retries_exhausted", none.FailureCause);

        // delay_too_long
        var tooLong = await RunAsync(Header(FakeHandler.Json(429), "Retry-After", "3600"), o => o.MaxRetryDelay = TimeSpan.FromSeconds(10));
        Assert.AreEqual("delay_too_long", tooLong.FailureCause);
        Assert.AreEqual("429", tooLong.ErrorType);
        Assert.AreEqual(0, tooLong.Retries);

        // no_time_left: the wait fits MaxRetryDelay but not the time left.
        var noTime = await RunAsync(Header(FakeHandler.Json(429), "Retry-After", "30"), o => o.OperationTimeout = TimeSpan.FromSeconds(5));
        Assert.AreEqual("no_time_left", noTime.FailureCause);
        Assert.AreEqual("429", noTime.ErrorType);

        // The failure of the request itself (no response): the type name.
        var observer = new SnapshotObserver();
        var down = new FakeHandler { Script = (r, ct) => r.IsToken ? Task.FromResult<HttpResponseMessage>(null) : throw new HttpRequestException("No route to host.") };
        using (var context = new FakturoidContext(down, TestOptions.Fake(o => {
            o.Observer = observer;
            o.MaxRetries = 1;
        }))) {
            Assert.IsInstanceOfType<HttpRequestException>(await Wait.Catch(() => context.GetAccountInfoAsync()).Within());
        }
        var ended = observer.AssertOnce();
        Assert.AreEqual(typeof(HttpRequestException).FullName, ended.ErrorType);
        Assert.AreEqual("retries_exhausted", ended.FailureCause);
        Assert.IsNull(ended.StatusCode);
        Assert.AreEqual(typeof(HttpRequestException).FullName, observer.Retries.Single().ErrorType);

        async Task<OperationSnapshot> RunAsync(HttpResponseMessage response, Action<FakturoidContextOptions> change) {
            var recording = new SnapshotObserver();
            var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : Copy(response)) };
            using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
                o.Observer = recording;
                change(o);
            }));
            Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => context.GetAccountInfoAsync()).Within());
            return recording.AssertOnce();
        }
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_WriteWithoutTheOptIn_IsNotRetryable() {
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(503)) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Observer = observer));

        Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => context.Subjects.CreateAsync(new FakturoidSubject { Name = "A" })).Within());
        var ended = observer.AssertOnce();
        Assert.AreEqual("not_retryable", ended.FailureCause);
        Assert.AreEqual("503", ended.ErrorType);
        Assert.AreEqual(0, observer.Retries.Count);
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_TokenRefused_ResendIsNotARetry() {
        var observer = new SnapshotObserver();
        var refused = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(!r.IsToken && Interlocked.Exchange(ref refused, 1) == 0 ? FakeHandler.Json(401) : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Observer = observer));

        await context.GetAccountInfoAsync().Within();
        var ended = observer.AssertOnce();
        Assert.IsTrue(ended.TokenRefused);
        Assert.AreEqual(0, ended.Retries);
        Assert.AreEqual(0, observer.Retries.Count);
        Assert.AreEqual(200, ended.StatusCode);
        Assert.AreEqual(2, observer.Tokens.Count, "The refused token is replaced by a new token request.");
    }

    [TestMethod]
    [TestCategory("OTEL-04")]
    public async Task OTEL_04_StatusCode_IsOfTheFinalAttempt() {
        var observer = new SnapshotObserver();
        var served = 0;
        var handler = new FakeHandler { Script = (r, ct) => r.IsToken ? Task.FromResult<HttpResponseMessage>(null) : Interlocked.Increment(ref served) == 1 ? Task.FromResult<HttpResponseMessage>(FakeHandler.Json(503)) : throw new HttpRequestException("No route to host.") };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.Observer = observer;
            o.MaxRetries = 1;
        }));

        Assert.IsInstanceOfType<HttpRequestException>(await Wait.Catch(() => context.GetAccountInfoAsync()).Within());
        Assert.IsNull(observer.AssertOnce().StatusCode, "The final attempt got no response, so the 503 of the first one does not count.");
    }

    // The token store.

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_TokenStore_TwentyCallers_OneTokenRequest_OnTheLeadersObserver() {
        var clientId = TestOptions.NewClientId();
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler = new FakeHandler { Script = async (r, ct) => {
            if (r.IsToken) await gate.Task.ConfigureAwait(false);
            return null;
        } };
        var observers = Enumerable.Range(0, 20).Select(i => new SnapshotObserver()).ToArray();
        var contexts = observers.Select(observer => new FakturoidContext(handler, TestOptions.Fake(o => {
            o.ClientId = clientId;
            o.Observer = observer;
        }))).ToArray();
        try {
            var calls = contexts.Select(c => c.GetAccountInfoAsync()).ToArray();
            await Wait.Until(() => handler.TokenRequests == 1).Within();
            await Wait.Pause(100).Within();
            gate.SetResult(true);
            await Task.WhenAll(calls).Within();
        } finally {
            foreach (var context in contexts) context.Dispose();
        }

        Assert.AreEqual(1, handler.TokenRequests);
        Assert.AreEqual(20, observers.Sum(o => o.Ended.Count));
        var leaders = observers.Where(o => o.Tokens.Count > 0).ToArray();
        Assert.HasCount(1, leaders);
        CollectionAssert.AreEqual(new[] { "start", "token-start", "token-end", "end" }, leaders[0].Log);
        Assert.AreEqual(200, leaders[0].Tokens[0].StatusCode);
        foreach (var observer in observers.Except(leaders)) CollectionAssert.AreEqual(new[] { "start", "end" }, observer.Log);
        foreach (var observer in observers) observer.AssertStatesMatched();
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_OneObserver_ConcurrentOperations_EachEndGetsItsOwnState() {
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var handler = new FakeHandler { Script = async (r, ct) => {
            if (!r.IsToken) await gate.Task.ConfigureAwait(false);
            return null;
        } };
        var observer = new SnapshotObserver();
        using var a = new FakturoidContext(handler, TestOptions.Fake(o => { o.ClientId = TestOptions.NewClientId(); o.Observer = observer; }));
        using var b = new FakturoidContext(handler, TestOptions.Fake(o => { o.ClientId = TestOptions.NewClientId(); o.Observer = observer; }));

        var first = a.GetAccountInfoAsync();
        var second = b.GetAccountInfoAsync();
        await Wait.Until(() => handler.ApiRequests == 2).Within();
        gate.SetResult(true);
        await Task.WhenAll(first, second).Within();

        Assert.HasCount(2, observer.Ended);
        observer.AssertStatesMatched();
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_TokenStore_UnclassifiedFailure_IsAFailure_AndAWaiterLeadsAgain() {
        var clientId = TestOptions.NewClientId();
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var tokens = 0;
        var handler = new FakeHandler { Script = async (r, ct) => {
            if (!r.IsToken) return null;
            if (Interlocked.Increment(ref tokens) > 1) return null;
            await gate.Task.ConfigureAwait(false);
            throw new InvalidOperationException("The handler is broken.");
        } };
        var first = new SnapshotObserver();
        var second = new SnapshotObserver();
        using var a = new FakturoidContext(handler, TestOptions.Fake(o => { o.ClientId = clientId; o.Observer = first; }));
        using var b = new FakturoidContext(handler, TestOptions.Fake(o => { o.ClientId = clientId; o.Observer = second; }));

        var leader = Wait.Catch(() => a.GetAccountInfoAsync());
        await Wait.Until(() => handler.TokenRequests == 1).Within();
        var waiter = b.GetAccountInfoAsync();
        await Wait.Pause(100).Within();
        Assert.AreEqual(1, handler.TokenRequests, "The second caller waits for the leader.");
        gate.SetResult(true);

        Assert.IsInstanceOfType<InvalidOperationException>(await leader.Within());
        await waiter.Within();

        var failed = first.Tokens.Single();
        Assert.AreEqual(typeof(InvalidOperationException).FullName, failed.ErrorType);
        Assert.IsFalse(failed.Abandoned, "An exception the library does not classify is a failure of the request, not an abandonment.");
        var ended = first.AssertOnce();
        Assert.AreEqual(typeof(InvalidOperationException).FullName, ended.ErrorType);

        var own = second.Tokens.Single();
        Assert.IsNull(own.ErrorType);
        Assert.IsFalse(own.Abandoned);
        Assert.AreEqual(200, own.StatusCode);
        Assert.AreEqual(2, handler.TokenRequests);
        Assert.IsNull(second.AssertOnce().ErrorType);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_TokenStore_FailedTokenRequest_IsClassified() {
        var observer = new SnapshotObserver();
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? FakeHandler.Json(503) : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.Observer = observer;
            o.MaxRetries = 0;
        }));

        Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => context.GetAccountInfoAsync()).Within());
        var token = observer.Tokens.Single();
        Assert.AreEqual(503, token.StatusCode);
        Assert.AreEqual("503", token.ErrorType);
        Assert.IsFalse(token.Abandoned);
        var ended = observer.AssertOnce();
        Assert.AreEqual("503", ended.ErrorType);
        Assert.IsNull(ended.StatusCode, "The token endpoint's answer is not the API's.");

        var unusable = new SnapshotObserver();
        var empty = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? FakeHandler.Json(200, "{}") : null) };
        using (var other = new FakturoidContext(empty, TestOptions.Fake(o => {
            o.Observer = unusable;
            o.MaxRetries = 0;
        }))) {
            Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => other.GetAccountInfoAsync()).Within());
        }
        Assert.AreEqual("unusable_token", unusable.Tokens.Single().ErrorType);
        Assert.AreEqual("unusable_token", unusable.AssertOnce().ErrorType);
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_TokenCacheFailed_ReportsTheOperation() {
        var observer = new SnapshotObserver();
        var cache = new RecordingCache { FailGet = true, FailSet = true, FailRemove = true };
        var refused = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(!r.IsToken && Interlocked.Exchange(ref refused, 1) == 0 ? FakeHandler.Json(401) : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.Observer = observer;
            o.AccessTokenCache = cache;
        }));

        await context.GetAccountInfoAsync().Within();
        var failures = observer.CacheFailures;
        CollectionAssert.IsSubsetOf(new[] { "get", "set", "remove" }, failures.Select(f => f.Operation).Distinct().ToArray());
        Assert.IsTrue(failures.All(f => f.ErrorType == typeof(IOException).FullName));
        observer.AssertOnce();
    }

    // A failing observer.

    [TestMethod]
    [TestCategory("OTEL-05")]
    public async Task OTEL_05_ThrowingObserver_ChangesNoResult_AndWritesEvent8() {
        using var events = new EventCollector();
        var served = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : Interlocked.Increment(ref served) == 1 ? FakeHandler.Json(503) : null) };
        var cache = new RecordingCache { FailGet = true };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.Observer = new ThrowingObserver();
            o.AccessTokenCache = cache;
        }));

        // Success after a retry.
        var account = await context.GetAccountInfoAsync().Within();
        Assert.AreEqual("Acc", account.Name);
        Assert.AreEqual(2, handler.ApiRequests);

        // The same failure as without an observer.
        var rejecting = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(422, "{\"errors\":{\"name\":[\"is missing\"]}}")) };
        using var failing = new FakturoidContext(rejecting, TestOptions.Fake(o => o.Observer = new ThrowingObserver()));
        var ex = await Wait.Catch(() => failing.Subjects.CreateAsync(new FakturoidSubject { Name = "A" })).Within();
        Assert.IsInstanceOfType<FakturoidException>(ex);
        Assert.AreEqual((HttpStatusCode)422, ((FakturoidException)ex).StatusCode);

        var hooks = events.Take().Where(e => e.Id == 8).Select(e => (string)e.Payload[0]).Distinct().OrderBy(h => h, StringComparer.Ordinal).ToArray();
        CollectionAssert.AreEqual(new[] { "OperationEnded", "OperationStarting", "RetryScheduled", "TokenCacheFailed", "TokenRequestEnded", "TokenRequestStarting" }, hooks);
    }

    // The names.

    [TestMethod]
    [TestCategory("OTEL-05")]
    [DataRow("GET", "bank_accounts.json", "GET bank_accounts.json", null)]
    [DataRow("GET", "events.json?page=2&since=2026-01-01T00%3A00%3A00Z&subject_id=731942", "GET events.json", null)]
    [DataRow("GET", "events/paid.json?page=1", "GET events/paid.json", null)]
    [DataRow("GET", "expenses.json?page=3", "GET expenses.json", null)]
    [DataRow("GET", "expenses/search.json?page=1&query=731942", "GET expenses/search.json", null)]
    [DataRow("GET", "expenses/731942.json", "GET expenses/{id}.json", null)]
    [DataRow("PATCH", "expenses/731942.json", "PATCH expenses/{id}.json", null)]
    [DataRow("DELETE", "expenses/731942.json", "DELETE expenses/{id}.json", null)]
    [DataRow("GET", "expenses/731942/attachments/4421/download", "GET expenses/{id}/attachments/{id}/download", null)]
    [DataRow("POST", "expenses/731942/fire.json?event=lock", "POST expenses/{id}/fire.json", "lock")]
    [DataRow("POST", "expenses/731942/fire.json?event=unlock", "POST expenses/{id}/fire.json", "unlock")]
    [DataRow("POST", "expenses/731942/payments.json", "POST expenses/{id}/payments.json", null)]
    [DataRow("DELETE", "expenses/731942/payments/4421.json", "DELETE expenses/{id}/payments/{id}.json", null)]
    [DataRow("GET", "generators.json?page=1", "GET generators.json", null)]
    [DataRow("PATCH", "generators/731942.json", "PATCH generators/{id}.json", null)]
    [DataRow("GET", "inbox_files.json", "GET inbox_files.json", null)]
    [DataRow("GET", "inbox_files/731942/download", "GET inbox_files/{id}/download", null)]
    [DataRow("POST", "inbox_files/731942/send_to_ocr.json", "POST inbox_files/{id}/send_to_ocr.json", null)]
    [DataRow("GET", "inventory_items/archived.json?page=1", "GET inventory_items/archived.json", null)]
    [DataRow("GET", "inventory_items/low_quantity.json", "GET inventory_items/low_quantity.json", null)]
    [DataRow("GET", "inventory_items/search.json?query=slug-7e3b", "GET inventory_items/search.json", null)]
    [DataRow("POST", "inventory_items/731942/archive.json", "POST inventory_items/{id}/archive.json", null)]
    [DataRow("POST", "inventory_items/731942/unarchive.json", "POST inventory_items/{id}/unarchive.json", null)]
    [DataRow("GET", "inventory_items/731942/inventory_moves/4421.json", "GET inventory_items/{id}/inventory_moves/{id}.json", null)]
    [DataRow("POST", "inventory_items/731942/inventory_moves.json", "POST inventory_items/{id}/inventory_moves.json", null)]
    [DataRow("GET", "inventory_moves.json?page=1", "GET inventory_moves.json", null)]
    [DataRow("GET", "invoices.json?page=1&status=open", "GET invoices.json", null)]
    [DataRow("GET", "invoices/search.json?page=1&query=731942", "GET invoices/search.json", null)]
    [DataRow("GET", "invoices/731942.json", "GET invoices/{id}.json", null)]
    [DataRow("GET", "invoices/731942/download.pdf", "GET invoices/{id}/download.pdf", null)]
    [DataRow("GET", "invoices/731942/attachments/4421/download", "GET invoices/{id}/attachments/{id}/download", null)]
    [DataRow("POST", "invoices/731942/fire.json?event=cancel", "POST invoices/{id}/fire.json", "cancel")]
    [DataRow("POST", "invoices/731942/fire.json?event=lock", "POST invoices/{id}/fire.json", "lock")]
    [DataRow("POST", "invoices/731942/fire.json?event=mark_as_sent", "POST invoices/{id}/fire.json", "mark_as_sent")]
    [DataRow("POST", "invoices/731942/fire.json?event=mark_as_uncollectible", "POST invoices/{id}/fire.json", "mark_as_uncollectible")]
    [DataRow("POST", "invoices/731942/fire.json?event=undo_cancel", "POST invoices/{id}/fire.json", "undo_cancel")]
    [DataRow("POST", "invoices/731942/fire.json?event=undo_uncollectible", "POST invoices/{id}/fire.json", "undo_uncollectible")]
    [DataRow("POST", "invoices/731942/fire.json?event=unlock", "POST invoices/{id}/fire.json", "unlock")]
    [DataRow("POST", "invoices/731942/message.json", "POST invoices/{id}/message.json", null)]
    [DataRow("POST", "invoices/731942/payments.json", "POST invoices/{id}/payments.json", null)]
    [DataRow("DELETE", "invoices/731942/payments/4421.json", "DELETE invoices/{id}/payments/{id}.json", null)]
    [DataRow("POST", "invoices/731942/payments/4421/create_tax_document.json", "POST invoices/{id}/payments/{id}/create_tax_document.json", null)]
    [DataRow("GET", "number_formats/invoices.json", "GET number_formats/invoices.json", null)]
    [DataRow("GET", "recurring_generators.json?page=1", "GET recurring_generators.json", null)]
    [DataRow("POST", "recurring_generators/731942/activate.json", "POST recurring_generators/{id}/activate.json", null)]
    [DataRow("POST", "recurring_generators/731942/pause.json", "POST recurring_generators/{id}/pause.json", null)]
    [DataRow("GET", "subjects.json?page=1&custom_id=slug-7e3b", "GET subjects.json", null)]
    [DataRow("GET", "subjects/search.json?page=1&query=slug-7e3b", "GET subjects/search.json", null)]
    [DataRow("GET", "subjects/731942.json", "GET subjects/{id}.json", null)]
    [DataRow("GET", "todos.json?page=1", "GET todos.json", null)]
    [DataRow("POST", "todos/731942/toggle_completion.json", "POST todos/{id}/toggle_completion.json", null)]
    [DataRow("GET", "users.json", "GET users.json", null)]
    [DataRow("GET", "webhooks.json?page=1", "GET webhooks.json", null)]
    [DataRow("GET", "webhooks/731942.json", "GET webhooks/{id}.json", null)]
    [DataRow("GET", "webhooks/3f2504e0-4f89-11d3-9a0c-0305e82c3301/failed_deliveries.json", "GET webhooks/{uuid}/failed_deliveries.json", null)]
    [DataRow("GET", "account.json", "GET account.json", null)]
    [DataRow("GET", "../../user.json", "GET user.json", null)]
    [DataRow("POST", "../../oauth/token", "POST oauth/token", null)]
    [DataRow("POST", "../../oauth/revoke", "POST oauth/revoke", null)]
    public void OTEL_05_Name_OfEveryBuiltInShape(string method, string relative, string expected, string expectedEvent) {
        var baseAddress = TestOptions.FakeBase;
        var accountBase = new Uri(baseAddress, "accounts/" + Slug + "/");
        var target = new Uri(accountBase, relative);

        var name = FakturoidOperationName.Create(method, target, baseAddress, accountBase);
        Assert.AreEqual(expected, name);
        Assert.AreEqual(expectedEvent, FakturoidOperationName.Event(target));
        AssertAnonymous(name);

        // A static call has no account: the same shapes, under the API root.
        var rooted = new Uri(baseAddress, relative.Replace("../../", string.Empty));
        if (!relative.StartsWith("../../", StringComparison.Ordinal)) return;
        Assert.AreEqual(expected, FakturoidOperationName.Create(method, rooted, baseAddress, baseAddress));
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_Name_EveryPathLiteralOfTheBuiltInProxiesHasAPlaceholderFreeName() {
        // The path literals of the proxies (strings with .json, or ending in /download); an interpolated part becomes an id, or a uuid when it is named so.
        var paths = new SortedSet<string>(StringComparer.Ordinal);
        var files = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Proxies"), "*Proxy.cs").Where(f => !f.EndsWith("FakturoidEntityProxy.cs", StringComparison.Ordinal)).ToArray();
        Assert.IsGreaterThan(10, files.Length, "The proxy sources are copied to the test output.");
        foreach (var file in files) {
            foreach (Match match in Regex.Matches(File.ReadAllText(file), "\"([a-z_{][^\"\\s]*)\"")) {
                var text = match.Groups[1].Value;
                if (!text.Contains(".json") && !text.EndsWith("/download", StringComparison.Ordinal) && !text.Contains("/download.")) continue;
                text = Regex.Replace(text, "\\{[^}]*[Uu]uid[^}]*\\}", "3f2504e0-4f89-11d3-9a0c-0305e82c3301");
                paths.Add(Regex.Replace(text, "\\{[^}]*\\}", BigId.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            }
        }
        Assert.IsGreaterThan(40, paths.Count, "The sweep found the shapes.");

        var baseAddress = TestOptions.FakeBase;
        var accountBase = new Uri(baseAddress, "accounts/" + Slug + "/");
        foreach (var path in paths) {
            var name = FakturoidOperationName.Create("GET", new Uri(accountBase, path), baseAddress, accountBase);
            AssertAnonymous(name);
        }
    }

    [TestMethod]
    [TestCategory("OTEL-05")]
    public void OTEL_05_Name_PlaceholdersForEverythingElse() {
        var baseAddress = TestOptions.FakeBase;
        var accountBase = new Uri(baseAddress, "accounts/" + Slug + "/");

        // A data segment of a custom proxy is a placeholder, even in lower case; an unknown event action too.
        Assert.AreEqual("GET {value}/{id}.json", FakturoidOperationName.Create("GET", new Uri(accountBase, "private-ledger/731942.json"), baseAddress, accountBase));
        Assert.AreEqual("GET invoices/{value}", FakturoidOperationName.Create("GET", new Uri(accountBase, "invoices/slug-7e3b"), baseAddress, accountBase));
        Assert.AreEqual("GET {value}.json", FakturoidOperationName.Create("GET", new Uri(accountBase, ".json"), baseAddress, accountBase));
        var fire = new Uri(accountBase, "invoices/731942/fire.json?event=slug-7e3b");
        Assert.AreEqual("{value}", FakturoidOperationName.Event(fire));
        Assert.AreEqual("POST invoices/{id}/fire.json", FakturoidOperationName.Create("POST", fire, baseAddress, accountBase));
        Assert.IsNull(FakturoidOperationName.Event(new Uri(accountBase, "invoices/731942/fire.json")));
        Assert.IsNull(FakturoidOperationName.Event(new Uri(accountBase, "invoices/731942.json?event=lock")));

        // Another account under the API root, and an id with a different length.
        Assert.AreEqual("GET accounts/{account}/invoices/{id}.json", FakturoidOperationName.Create("GET", new Uri(baseAddress, "accounts/other-slug/invoices/12.json"), baseAddress, accountBase));
        Assert.AreEqual("GET invoices/{id}.json", FakturoidOperationName.Create("GET", new Uri(accountBase, "invoices/7.json"), baseAddress, accountBase));
        Assert.AreEqual("GET invoices/{uuid}.json", FakturoidOperationName.Create("GET", new Uri(accountBase, "invoices/3f2504e0-4f89-11d3-9a0c-0305e82c3301.json"), baseAddress, accountBase));
    }

    private static void AssertAnonymous(string name) {
        Assert.DoesNotContain("{value}", name);
        Assert.DoesNotContain("?", name);
        Assert.DoesNotContain(Slug, name);
        Assert.IsFalse(Regex.IsMatch(name, "[0-9]"), "No digit in " + name);
    }

    private static HttpResponseMessage Header(HttpResponseMessage response, string name, string value) {
        response.Headers.TryAddWithoutValidation(name, value);
        return response;
    }

    // The scripts above ask for a response to hand out again for every attempt.
    private static HttpResponseMessage Copy(HttpResponseMessage response) {
        var copy = new HttpResponseMessage(response.StatusCode) { Content = new StringContent("{}") };
        foreach (var header in response.Headers) copy.Headers.TryAddWithoutValidation(header.Key, header.Value);
        return copy;
    }

    private sealed class StalledCache : IFakturoidAccessTokenCache {
        public async Task<FakturoidCachedAccessToken> GetAsync(string key, CancellationToken cancellationToken = default) {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return null;
        }

        public Task SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task RemoveAsync(string key, string accessToken, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class ThrowingObserver : FakturoidObserver {
        public override object OperationStarting(FakturoidOperation operation) => throw new InvalidOperationException();

        public override void RetryScheduled(FakturoidOperation operation, object state, FakturoidRetry retry) => throw new InvalidOperationException();

        public override void OperationEnded(FakturoidOperation operation, object state) => throw new InvalidOperationException();

        public override object TokenRequestStarting(FakturoidTokenRequest request) => throw new InvalidOperationException();

        public override void TokenRequestEnded(FakturoidTokenRequest request, object state) => throw new InvalidOperationException();

        public override void TokenCacheFailed(FakturoidTokenCacheFailure failure) => throw new InvalidOperationException();
    }
}

/// <summary>
/// What an operation looked like when it ended, copied at the hook.
/// </summary>
internal sealed class OperationSnapshot {
    internal string Name { get; set; }

    internal string Method { get; set; }

    internal string Event { get; set; }

    internal string AccountName { get; set; }

    internal int? StatusCode { get; set; }

    internal int Retries { get; set; }

    internal bool TokenRefused { get; set; }

    internal Exception Error { get; set; }

    internal string ErrorType { get; set; }

    internal string FailureCause { get; set; }

    internal bool Canceled { get; set; }

    internal object State { get; set; }
}

internal sealed class RetrySnapshot {
    internal int Attempt { get; set; }

    internal string ErrorType { get; set; }

    internal TimeSpan Delay { get; set; }

    internal string DelaySource { get; set; }

    internal int OperationRetries { get; set; }
}

internal sealed class TokenSnapshot {
    internal string GrantType { get; set; }

    internal int? StatusCode { get; set; }

    internal string ErrorType { get; set; }

    internal bool Abandoned { get; set; }

    internal bool RefreshTokenRotated { get; set; }
}

/// <summary>
/// An observer that copies what every hook sees, keeps the order of the calls and checks that each end gets the state of its start.
/// </summary>
internal sealed class SnapshotObserver : FakturoidObserver {
    private readonly object gate = new();
    private readonly List<string> log = new();
    private readonly List<OperationSnapshot> ended = new();
    private readonly List<RetrySnapshot> retries = new();
    private readonly List<TokenSnapshot> tokens = new();
    private readonly List<FakturoidTokenCacheFailure> cacheFailures = new();
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, object> started = new();
    private int starts;
    private int mismatched;

    internal bool ThrowInStarting { get; set; }

    internal string[] Log { get { lock (this.gate) return this.log.ToArray(); } }

    internal List<OperationSnapshot> Ended { get { lock (this.gate) return this.ended.ToList(); } }

    internal List<RetrySnapshot> Retries { get { lock (this.gate) return this.retries.ToList(); } }

    internal List<TokenSnapshot> Tokens { get { lock (this.gate) return this.tokens.ToList(); } }

    internal List<FakturoidTokenCacheFailure> CacheFailures { get { lock (this.gate) return this.cacheFailures.ToList(); } }

    internal void Clear() {
        lock (this.gate) {
            this.log.Clear();
            this.ended.Clear();
            this.retries.Clear();
            this.tokens.Clear();
            this.cacheFailures.Clear();
            this.starts = 0;
        }
    }

    /// <summary>
    /// Asserts exactly one start and one end of an operation, with the state of the start, and returns the end.
    /// </summary>
    internal OperationSnapshot AssertOnce() {
        lock (this.gate) {
            Assert.AreEqual(1, this.starts, "OperationStarting");
            Assert.HasCount(1, this.ended);
            Assert.AreEqual(0, this.mismatched, "OperationEnded got another state than OperationStarting returned.");
            return this.ended[0];
        }
    }

    private object Remember(object payload) {
        var state = new object();
        lock (this.gate) {
            this.started.Remove(payload);
            this.started.Add(payload, state);
        }
        return state;
    }

    private bool Matches(object payload, object state) => state != null && this.started.TryGetValue(payload, out var expected) && ReferenceEquals(expected, state);

    internal void AssertStatesMatched() {
        lock (this.gate) Assert.AreEqual(0, this.mismatched);
    }

    public override object OperationStarting(FakturoidOperation operation) {
        lock (this.gate) {
            this.log.Add("start");
            this.starts++;
        }
        if (this.ThrowInStarting) throw new InvalidOperationException();
        return this.Remember(operation);
    }

    public override void RetryScheduled(FakturoidOperation operation, object state, FakturoidRetry retry) {
        lock (this.gate) {
            this.log.Add("retry");
            this.retries.Add(new RetrySnapshot { Attempt = retry.Attempt, ErrorType = retry.ErrorType, Delay = retry.Delay, DelaySource = retry.DelaySource, OperationRetries = operation.Retries });
        }
    }

    public override void OperationEnded(FakturoidOperation operation, object state) {
        lock (this.gate) {
            this.log.Add("end");
            if (!this.ThrowInStarting && !this.Matches(operation, state)) this.mismatched++;
            this.ended.Add(new OperationSnapshot {
                Name = operation.Name,
                Method = operation.Method,
                Event = operation.Event,
                AccountName = operation.AccountName,
                StatusCode = operation.StatusCode,
                Retries = operation.Retries,
                TokenRefused = operation.TokenRefused,
                Error = operation.Error,
                ErrorType = operation.ErrorType,
                FailureCause = operation.FailureCause,
                Canceled = operation.Canceled,
                State = state,
            });
        }
    }

    public override object TokenRequestStarting(FakturoidTokenRequest request) {
        lock (this.gate) this.log.Add("token-start");
        return this.Remember(request);
    }

    public override void TokenRequestEnded(FakturoidTokenRequest request, object state) {
        lock (this.gate) {
            this.log.Add("token-end");
            if (!this.Matches(request, state)) this.mismatched++;
            this.tokens.Add(new TokenSnapshot { GrantType = request.GrantType, StatusCode = request.StatusCode, ErrorType = request.ErrorType, Abandoned = request.Abandoned, RefreshTokenRotated = request.RefreshTokenRotated });
        }
    }

    public override void TokenCacheFailed(FakturoidTokenCacheFailure failure) {
        lock (this.gate) {
            this.log.Add("cache-failed");
            this.cacheFailures.Add(failure);
        }
    }
}
