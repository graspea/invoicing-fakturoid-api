using System.Globalization;
using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// RETRY-01 to RETRY-05: a new message per attempt, the retry table, no automatic retry of unsafe methods, the waits the server asks for,
/// and one retry layer.
/// </summary>
[TestClass]
public sealed class RetryTests : TestBase {

    [TestMethod]
    [TestCategory("RETRY-01")]
    public async Task RETRY_01_EveryAttempt_SendsANewMessage() {
        var limited = 0;
        var handler = new FakeHandler {
            Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : Interlocked.Exchange(ref limited, 1) == 0 ? FakeHandler.Json(429) : FakeHandler.Json(201, "{\"id\":7}")),
        };
        using var context = new FakturoidContext(handler, TestOptions.Fake());

        Assert.AreEqual(7, await context.Subjects.CreateAsync(new FakturoidSubject { Name = "A" }).Within());
        var posts = handler.Requests.Where(r => !r.IsToken).ToArray();
        Assert.HasCount(2, posts);
        Assert.AreNotSame(posts[0].Message, posts[1].Message);
        Assert.AreEqual(posts[0].Body, posts[1].Body);
        StringAssert.Contains(posts[0].Body, "\"name\":\"A\"");
    }

    [TestMethod]
    [TestCategory("RETRY-02")]
    [DataRow("GET")]
    [DataRow("PUT")]
    [DataRow("DELETE")]
    public async Task RETRY_02_SafeMethods_RetryTransientOutcomesOnly(string method) {
        var table = new (string Outcome, int Attempts)[] {
            ("302", 1), ("400", 1), ("401", 2), ("403", 1), ("404", 1), ("408", 3), ("422", 1), ("429", 3),
            ("500", 3), ("501", 1), ("502", 3), ("503", 3), ("504", 3), ("no response", 3), ("attempt timeout", 3),
        };
        foreach (var (outcome, attempts) in table) {
            var handler = new FakeHandler { Script = (r, ct) => r.IsToken ? Task.FromResult<HttpResponseMessage>(null) : Fail(outcome, ct) };
            using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
                o.MaxRetries = 2;
                o.AttemptTimeout = TimeSpan.FromMilliseconds(50);
            }));
            var ex = await Wait.Catch(() => context.Pipeline.SendAsync(new HttpMethod(method), "subjects/1.json", method == "PUT" ? "{}" : null, default)).Within();
            AssertOutcome(ex, outcome, method);
            Assert.AreEqual(attempts, handler.ApiRequests, method + " " + outcome);
        }

        // The caller cancels during the first attempt.
        using var caller = new CancellationTokenSource();
        var cancelled = new FakeHandler {
            Script = async (r, ct) => {
                if (r.IsToken) return null;
                caller.Cancel();
                await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false);
                return null;
            },
        };
        using (var context = new FakturoidContext(cancelled, TestOptions.Fake())) {
            var ex = await Wait.Catch(() => context.Pipeline.SendAsync(new HttpMethod(method), "subjects/1.json", null, caller.Token)).Within();
            Assert.IsInstanceOfType<OperationCanceledException>(ex);
        }
        Assert.AreEqual(1, cancelled.ApiRequests);
    }

    [TestMethod]
    [TestCategory("RETRY-03")]
    [DataRow("POST")]
    [DataRow("PATCH")]
    public async Task RETRY_03_UnsafeMethods_RetryOnlyWithTheOptIn(string method) {
        foreach (var allowed in new[] { false, true }) {
            foreach (var outcome in new[] { "attempt timeout", "no response", "500", "503", "429" }) {
                var delays = new List<TimeSpan>();
                var failed = 0;
                var handler = new FakeHandler {
                    Script = (r, ct) => r.IsToken || Interlocked.Exchange(ref failed, 1) != 0 ? Task.FromResult<HttpResponseMessage>(null) : Fail(outcome, ct),
                };
                using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
                    o.AttemptTimeout = TimeSpan.FromMilliseconds(50);
                    o.AllowWriteRetries = allowed;
                    o.Delay = (delay, ct) => {
                        lock (delays) delays.Add(delay);
                        return Task.CompletedTask;
                    };
                }));
                var ex = await Wait.Catch(() => context.Pipeline.SendAsync(new HttpMethod(method), "subjects.json", "{}", default)).Within();
                var name = method + " " + outcome + (allowed ? " with" : " without") + " the opt-in";
                if (!allowed && outcome != "429") AssertOutcome(ex, outcome, method);
                else Assert.IsNull(ex, name);
                Assert.AreEqual(allowed || outcome == "429" ? 2 : 1, handler.ApiRequests, name);
                if (outcome == "429") CollectionAssert.AreEqual(new[] { TimeSpan.FromSeconds(2) }, delays, name);
            }
        }
    }

    [TestMethod]
    [TestCategory("RETRY-03")]
    public async Task RETRY_03_OptIn_BelongsToTheContext() {
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(503)) };
        using var plain = new FakturoidContext(handler, TestOptions.Fake(o => o.MaxRetries = 2));
        using var writes = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.MaxRetries = 2;
            o.AllowWriteRetries = true;
        }));
        int Sent(string name) => handler.Requests.Count(r => r.Uri.AbsolutePath.EndsWith("/" + name, StringComparison.Ordinal));

        // Started together, the two calls do not influence each other.
        await Task.WhenAll(
            Wait.Catch(() => plain.Pipeline.SendAsync(HttpMethod.Post, "plain.json", "{}", default)),
            Wait.Catch(() => writes.Pipeline.SendAsync(HttpMethod.Post, "writes.json", "{}", default))).Within();

        Assert.AreEqual(1, Sent("plain.json"));
        Assert.AreEqual(3, Sent("writes.json"));
        Assert.IsFalse(new FakturoidContextOptions().AllowWriteRetries);
    }

    [TestMethod]
    [TestCategory("RETRY-03")]
    public async Task RETRY_03_TokenRequest_FollowsTheRetryTableOfItsOperation() {
        var failed = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken && Interlocked.Exchange(ref failed, 1) == 0 ? FakeHandler.Json(503) : null) };
        using var context = new FakturoidContext(handler, TestOptions.Fake());

        // A POST does not retry a 503 of the token endpoint, a GET does.
        Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => context.Pipeline.SendAsync(HttpMethod.Post, "subjects.json", "{}", default)).Within());
        Assert.AreEqual("token", handler.Kinds);
        await context.Pipeline.SendAsync(HttpMethod.Get, "subjects/1.json", null, default).Within();
        Assert.AreEqual("token token api", handler.Kinds);
    }

    [TestMethod]
    [TestCategory("RETRY-04")]
    public async Task RETRY_04_Waits_FollowTheServer() {
        var clock = new FakeClock();

        // 429 with the reset time of the rate limit.
        var waits = await WaitsAsync(clock, () => With(FakeHandler.Json(429), "X-RateLimit", "default;r=0;t=3"), 1);
        Assert.HasCount(1, waits);
        Assert.IsGreaterThanOrEqualTo(TimeSpan.FromSeconds(3), waits[0]);

        // Retry-After in seconds and as a date.
        CollectionAssert.AreEqual(new[] { TimeSpan.FromSeconds(2) }, await WaitsAsync(clock, () => With(FakeHandler.Json(503), "Retry-After", "2"), 1));
        CollectionAssert.AreEqual(new[] { TimeSpan.FromSeconds(5) }, await WaitsAsync(clock, () => With(FakeHandler.Json(503), "Retry-After", clock.Now.AddSeconds(5).ToString("r", CultureInfo.InvariantCulture)), 1));

        // A 503 with the rate-limit state but no Retry-After, and a 503 without headers: the back-off with jitter.
        var random = new Random(7);
        var limited = await WaitsAsync(clock, () => With(FakeHandler.Json(503), "X-RateLimit", "default;r=398;t=55"), 1, o => o.Jitter = random.NextDouble);
        Assert.IsTrue(limited[0] >= TimeSpan.FromSeconds(0.5) && limited[0] <= TimeSpan.FromSeconds(1), limited[0].ToString());
        var backOff = await WaitsAsync(clock, () => FakeHandler.Json(503), 3, o => o.Jitter = random.NextDouble);
        Assert.HasCount(3, backOff);
        for (var n = 0; n < 3; n++) {
            var full = TimeSpan.FromSeconds(Math.Pow(2, n));
            Assert.IsTrue(backOff[n] >= TimeSpan.FromTicks(full.Ticks / 2) && backOff[n] <= full, n + ": " + backOff[n]);
        }

        // A wait longer than the time left fails at once.
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : With(FakeHandler.Json(429), "X-RateLimit", "default;r=0;t=30")) };
        var delays = 0;
        using (var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.UtcNow = () => clock.Now;
            o.OperationTimeout = TimeSpan.FromSeconds(1);
            o.Delay = (delay, ct) => {
                delays++;
                return Task.CompletedTask;
            };
        }))) {
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<FakturoidRateLimitException>(ex);
            Assert.AreEqual(TimeSpan.FromSeconds(30), ((FakturoidRateLimitException)ex).RetryAfter);
        }
        Assert.AreEqual(0, delays);
        Assert.AreEqual(1, handler.ApiRequests);
    }

    [TestMethod]
    [TestCategory("RETRY-04")]
    public async Task RETRY_04_CancelDuringARealWait_EndsWithinOneSecond() {
        var waiting = false;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : With(FakeHandler.Json(503), "Retry-After", "30")) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Delay = (delay, ct) => {
            Volatile.Write(ref waiting, true);
            return Task.Delay(delay, ct);
        }));
        using var caller = new CancellationTokenSource();
        var call = Wait.Catch(() => context.GetAccountInfoAsync(caller.Token));
        await Wait.Until(() => Volatile.Read(ref waiting));
        var watch = System.Diagnostics.Stopwatch.StartNew();
        caller.Cancel();
        Assert.IsInstanceOfType<OperationCanceledException>(await call.Within());
        Assert.IsLessThan(1000, watch.ElapsedMilliseconds);
        Assert.AreEqual(1, handler.ApiRequests);
    }

    [TestMethod]
    [TestCategory("RETRY-04")]
    public async Task RETRY_04_GetAccessToken_RetriesLikeARead() {
        var tokens = 0;
        var delays = new List<TimeSpan>();
        var handler = new FakeHandler {
            Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken && Interlocked.Increment(ref tokens) == 1 ? With(FakeHandler.Json(429), "Retry-After", "2") : null),
        };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Delay = (delay, ct) => {
            lock (delays) delays.Add(delay);
            return Task.CompletedTask;
        }));
        await context.GetAccessTokenAsync().AsTask().Within();
        Assert.AreEqual(2, handler.TokenRequests);
        CollectionAssert.AreEqual(new[] { TimeSpan.FromSeconds(2) }, delays);

        // MaxRetries = 0 sends one token request.
        var once = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(With(FakeHandler.Json(429), "Retry-After", "2")) };
        using (var zero = new FakturoidContext(once, TestOptions.Fake(o => o.MaxRetries = 0))) {
            Assert.IsInstanceOfType<FakturoidRateLimitException>(await Wait.Catch(() => zero.GetAccessTokenAsync().AsTask()).Within());
        }
        Assert.AreEqual(1, once.TokenRequests);

        // A wait longer than MaxRetryDelay fails without sleeping.
        delays.Clear();
        var long429 = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(With(FakeHandler.Json(429), "Retry-After", "3600")) };
        using (var limited = new FakturoidContext(long429, TestOptions.Fake(o => o.Delay = (delay, ct) => {
            lock (delays) delays.Add(delay);
            return Task.CompletedTask;
        }))) {
            Assert.IsInstanceOfType<FakturoidRateLimitException>(await Wait.Catch(() => limited.GetAccessTokenAsync().AsTask()).Within());
        }
        Assert.IsEmpty(delays);
        Assert.AreEqual(1, long429.TokenRequests);
    }

    [TestMethod]
    [TestCategory("RETRY-04")]
    public async Task RETRY_04_GetAccessToken_CancelDuringTheWait_Ends() {
        var waiting = false;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(With(FakeHandler.Json(429), "Retry-After", "30")) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.Delay = (delay, ct) => {
            Volatile.Write(ref waiting, true);
            return Task.Delay(delay, ct);
        }));
        using var caller = new CancellationTokenSource();
        var call = Wait.Catch(() => context.GetAccessTokenAsync(caller.Token).AsTask());
        await Wait.Until(() => Volatile.Read(ref waiting));
        caller.Cancel();
        Assert.IsInstanceOfType<OperationCanceledException>(await call.Within());
        Assert.AreEqual(1, handler.TokenRequests);
    }

    [TestMethod]
    [TestCategory("RETRY-05")]
    public async Task RETRY_05_MaxRetriesZero_SendsOnce() {
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(503)) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.MaxRetries = 0));
        Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => context.GetAccountInfoAsync().Within()));
        Assert.AreEqual(1, handler.ApiRequests);
    }

    [TestMethod]
    [TestCategory("RETRY-05")]
    public async Task RETRY_05_HostResilienceHandler_IsTheOnlyRetryLayer() {
        var answers = new Queue<int>();
        var handler = new FakeHandler();
        handler.Script = (r, ct) => {
            lock (answers) return Task.FromResult<HttpResponseMessage>(r.IsToken || answers.Count == 0 ? null : FakeHandler.Json(answers.Dequeue()));
        };
        var services = new ServiceCollection();
        services.AddHttpClient("fakturoid").WithFake(() => handler).AddStandardResilienceHandler(o => {
            o.Retry.Delay = TimeSpan.Zero;
            o.Retry.UseJitter = false;
        });
        using var provider = services.BuildServiceProvider();
        using var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("fakturoid");
        using var events = new EventCollector();
        int[] Attempts() => events.Take().Where(e => e.Id == 1 && ((string)e.Payload[1]).EndsWith("/account.json", StringComparison.Ordinal)).Select(e => (int)e.Payload[2]).ToArray();

        // One 503: the host sends it again, the library made one attempt.
        answers.Enqueue(503);
        using (var context = new FakturoidContext(client, TestOptions.Fake(o => o.MaxRetries = 0))) {
            await context.GetAccountInfoAsync().Within();
        }
        Assert.AreEqual("token api api", handler.Kinds);
        CollectionAssert.AreEqual(new[] { 1 }, Attempts());

        // The host's resend is answered 401: the library resends once with a new token.
        answers.Enqueue(503);
        answers.Enqueue(401);
        using (var context = new FakturoidContext(client, TestOptions.Fake(o => o.MaxRetries = 0))) {
            await context.GetAccountInfoAsync().Within();
        }
        Assert.AreEqual("token api api token api api token api", handler.Kinds);
        Assert.AreEqual("Bearer " + handler.LastToken, handler.Requests.Last().Authorization);
        CollectionAssert.AreEqual(new[] { 1, 2 }, Attempts());
    }

    [TestMethod]
    [TestCategory("RETRY-05")]
    public async Task RETRY_05_AttachedToken_HasMoreThanFiveMinutesLeft() {
        var clock = new FakeClock();
        var handler = new FakeHandler();
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.UtcNow = () => clock.Now));

        await context.GetAccountInfoAsync().Within();
        clock.Advance(TimeSpan.FromSeconds(7200 - 300 - 1));
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, handler.TokenRequests);
        clock.Advance(TimeSpan.FromSeconds(2));
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(2, handler.TokenRequests);
        Assert.AreEqual("Bearer " + handler.LastToken, handler.Requests.Last().Authorization);
    }

    // The waits of one call whose first API requests get the failure, with the injected Delay and clock.
    private static async Task<TimeSpan[]> WaitsAsync(FakeClock clock, Func<HttpResponseMessage> failure, int failures, Action<FakturoidContextOptions> change = null) {
        var delays = new List<TimeSpan>();
        var count = 0;
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult(r.IsToken || Interlocked.Increment(ref count) > failures ? null : failure()) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.UtcNow = () => clock.Now;
            o.Delay = (delay, ct) => {
                lock (delays) delays.Add(delay);
                return Task.CompletedTask;
            };
            change?.Invoke(o);
        }));
        await context.GetAccountInfoAsync().Within();
        return delays.ToArray();
    }

    // What a call that failed with the outcome ends with.
    private static void AssertOutcome(Exception ex, string outcome, string method) {
        var name = method + " " + outcome;
        Assert.IsNotNull(ex, name);
        Assert.IsNotInstanceOfType<AssertFailedException>(ex, name);
        if (int.TryParse(outcome, out var status)) {
            Assert.IsInstanceOfType<FakturoidException>(ex, name);
            Assert.AreEqual(status, (int)((FakturoidException)ex).StatusCode, name);
        } else if (outcome == "attempt timeout") {
            Assert.IsInstanceOfType<TimeoutException>(ex, name);
        } else {
            Assert.IsInstanceOfType<HttpRequestException>(ex, name);
        }
    }

    // One failed attempt: a status code, no response, or a request that runs until its attempt timeout.
    private static async Task<HttpResponseMessage> Fail(string outcome, CancellationToken cancellationToken) {
        if (outcome == "no response") throw new HttpRequestException("Connection reset.", new IOException("Connection reset by peer."));
        if (outcome == "attempt timeout") await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
        var response = FakeHandler.Json(int.Parse(outcome, CultureInfo.InvariantCulture));
        return outcome == "429" ? With(response, "Retry-After", "2") : response;
    }

    private static HttpResponseMessage With(HttpResponseMessage response, string name, string value) {
        response.Headers.TryAddWithoutValidation(name, value);
        return response;
    }

    [TestMethod]
    [TestCategory("RETRY-05")]
    public async Task RETRY_05_MaxRetryDelay_IsTheLongestWait() {
        // A server that asks for 10 s: a cap of 5 s fails at once, a cap of 20 s waits.
        foreach (var cap in new[] { 5, 20 }) {
            var delays = new List<TimeSpan>();
            var limited = 0;
            var handler = new FakeHandler {
                Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken || Interlocked.Exchange(ref limited, 1) != 0 ? null : With(FakeHandler.Json(429), "Retry-After", "10")),
            };
            using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
                o.MaxRetryDelay = TimeSpan.FromSeconds(cap);
                o.Delay = (delay, ct) => {
                    lock (delays) delays.Add(delay);
                    return Task.CompletedTask;
                };
            }));
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            if (cap == 5) {
                Assert.IsInstanceOfType<FakturoidRateLimitException>(ex);
                Assert.AreEqual(TimeSpan.FromSeconds(10), ((FakturoidRateLimitException)ex).RetryAfter);
                Assert.IsEmpty(delays);
                Assert.AreEqual(1, handler.ApiRequests);
            } else {
                Assert.IsNull(ex);
                CollectionAssert.AreEqual(new[] { TimeSpan.FromSeconds(10) }, delays);
                Assert.AreEqual(2, handler.ApiRequests);
            }
        }

        // The back-off never exceeds it either: 1 s, 2 s, then the cap of 2 s instead of 4 s and 8 s.
        var waits = new List<TimeSpan>();
        var down = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : FakeHandler.Json(503)) };
        using var backOff = new FakturoidContext(down, TestOptions.Fake(o => {
            o.MaxRetries = 4;
            o.RetryBaseDelay = TimeSpan.FromSeconds(1);
            o.MaxRetryDelay = TimeSpan.FromSeconds(2);
            o.Delay = (delay, ct) => {
                lock (waits) waits.Add(delay);
                return Task.CompletedTask;
            };
        }));
        Assert.IsInstanceOfType<FakturoidException>(await Wait.Catch(() => backOff.GetAccountInfoAsync().Within()));
        CollectionAssert.AreEqual(new[] { TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(2) }, waits);
    }

    [TestMethod]
    [TestCategory("RETRY-04")]
    public async Task RETRY_04_RetryAfter_WinsOverTheRateLimitReset() {
        var clock = new FakeClock();
        var waits = await WaitsAsync(clock, () => With(With(FakeHandler.Json(429), "Retry-After", "2"), "X-RateLimit", "default;r=0;t=9"), 1);
        CollectionAssert.AreEqual(new[] { TimeSpan.FromSeconds(2) }, waits);
    }

}
