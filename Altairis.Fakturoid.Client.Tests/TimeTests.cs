using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Reflection;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// TIME-01 to TIME-07: the cancellation token on every async method and everywhere inside, timeouts through linked token sources,
/// timeouts told apart from cancellation, large downloads and responses that are always disposed.
/// </summary>
[TestClass]
public sealed class TimeTests : TestBase {
    // A timer may fire up to one tick of the system clock early against Stopwatch.
    private const int TimerSlack = 16;

    [TestMethod]
    [TestCategory("TIME-01")]
    public void TIME_01_EveryAsyncMethod_EndsWithAnOptionalCancellationToken() {
        var methods = typeof(FakturoidContext).Assembly.GetExportedTypes()
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(m => (m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly) && IsTaskLike(m.ReturnType))
            .ToArray();
        var offenders = methods.Where(m => {
            var last = m.GetParameters().LastOrDefault();
            return last == null || last.ParameterType != typeof(CancellationToken) || last.Name != "cancellationToken" || !last.IsOptional;
        }).Select(m => m.DeclaringType.Name + "." + m.Name).ToArray();
        Assert.IsGreaterThan(100, methods.Length);
        Assert.IsEmpty(offenders, string.Join(", ", offenders));
    }

    [TestMethod]
    [TestCategory("TIME-02")]
    public async Task TIME_02_Cancel_EndsEveryWaitWithinOneSecond() {
        using var server = new TestServer();
        var cache = new RecordingCache();
        using var context = new FakturoidContext(TestOptions.For(server, o => o.AccessTokenCache = cache));

        // A stalled token request.
        server.Script = r => r.IsToken ? new TestReply { BeforeHeaders = server.Stall } : null;
        await CancelDuringAsync(server, ct => context.GetAccountInfoAsync(ct), () => server.Requests.Any(r => r.IsToken));

        // A stalled API request.
        server.Script = r => r.IsToken ? null : new TestReply { BeforeHeaders = server.Stall };
        await CancelDuringAsync(server, ct => context.GetAccountInfoAsync(ct), () => server.Requests.Any(r => !r.IsToken));

        // A trickling download body.
        server.Script = r => r.IsToken ? null : new TestReply { Generated = 10 << 20, ChunkPause = 100 };
        var destination = new CountingStream();
        await CancelDuringAsync(server, ct => context.Invoices.DownloadPdfAsync(1, destination, ct), () => destination.Count > 0);

        // A back-off of 30 s with the real wait.
        var waiting = false;
        using var waits = new FakturoidContext(TestOptions.For(server, o => {
            o.AccessTokenCache = cache;
            o.Delay = (delay, ct) => {
                Volatile.Write(ref waiting, true);
                return Task.Delay(delay, ct);
            };
        }));
        server.Script = r => r.IsToken ? null : TestReply.Json(HttpStatusCode.ServiceUnavailable, "{}").With("Retry-After", "30");
        await CancelDuringAsync(server, ct => waits.GetAccountInfoAsync(ct), () => Volatile.Read(ref waiting));

        Assert.IsNotEmpty(cache.Tokens);
        Assert.IsTrue(cache.Tokens.All(t => t.CanBeCanceled && t.IsCancellationRequested));
    }

    [TestMethod]
    [TestCategory("TIME-03")]
    public async Task TIME_03_PrecanceledToken_SendsNothing() {
        var handler = new FakeHandler();
        using var client = new HttpClient(handler);
        var cache = new RecordingCache();
        var factoryCalls = 0;
        var options = TestOptions.Fake(o => o.AccessTokenCache = cache);
        using var context = new FakturoidContext(() => {
            factoryCalls++;
            return client;
        }, options);
        using var source = new CancellationTokenSource();
        source.Cancel();
        var canceled = source.Token;

        var calls = new (string Name, Func<Task> Call)[] {
            ("read", () => context.Subjects.SelectSingleAsync(1, canceled)),
            ("write", () => context.Subjects.CreateAsync(new FakturoidSubject { Name = "A" }, canceled)),
            ("download", () => context.Invoices.DownloadPdfAsync(1, new CountingStream(), canceled)),
            ("download bytes", () => context.Invoices.DownloadPdfAsync(1, canceled)),
            ("current user", () => FakturoidContext.GetCurrentUserAsync(options, client, canceled)),
            ("exchange", () => FakturoidContext.ExchangeAuthorizationCodeAsync(options, "code", "https://example.invalid/callback", client, canceled)),
            ("access token", () => context.GetAccessTokenAsync(canceled).AsTask()),
        };
        foreach (var (name, call) in calls) {
            var task = call();
            await Wait.Catch(() => task.Within());
            Assert.IsTrue(task.IsCanceled, name);
        }
        Assert.IsEmpty(handler.Requests);
        Assert.IsEmpty(cache.Calls);
        Assert.AreEqual(0, factoryCalls);
    }

    [TestMethod]
    [TestCategory("TIME-04")]
    public async Task TIME_04_Timeouts_TheShortestWins() {
        using var server = new TestServer();
        server.Script = r => r.IsToken ? null : new TestReply { BeforeHeaders = server.Stall };

        // The client allows 30 s, the library 200 ms.
        using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) })
        using (var context = new FakturoidContext(client, TestOptions.For(server, o => {
            o.MaxRetries = 0;
            o.AttemptTimeout = TimeSpan.FromMilliseconds(200);
        }))) {
            await context.GetAccessTokenAsync().AsTask().Within();
            var watch = Stopwatch.StartNew();
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "AttemptTimeout");
            Assert.IsGreaterThanOrEqualTo(200 - TimerSlack, watch.ElapsedMilliseconds);
        }

        // The client allows 200 ms, the library 30 s.
        using (var client = new HttpClient { Timeout = TimeSpan.FromMilliseconds(200) })
        using (var context = new FakturoidContext(client, TestOptions.For(server, o => o.MaxRetries = 0))) {
            await context.GetAccessTokenAsync().AsTask().Within();
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "Timeout of the supplied HttpClient");
        }

        // Two contexts on the default transport, 200 ms and 2 s: each keeps its own.
        using var fast = new FakturoidContext(TestOptions.For(server, o => {
            o.MaxRetries = 0;
            o.AttemptTimeout = TimeSpan.FromMilliseconds(200);
        }));
        using var slow = new FakturoidContext(TestOptions.For(server, o => {
            o.MaxRetries = 0;
            o.AttemptTimeout = TimeSpan.FromSeconds(2);
        }));
        await fast.GetAccessTokenAsync().AsTask().Within();
        await slow.GetAccessTokenAsync().AsTask().Within();
        var started = Stopwatch.StartNew();
        var slowCall = Wait.Catch(() => slow.GetAccountInfoAsync());
        var fastError = await Wait.Catch(() => fast.GetAccountInfoAsync().Within());
        Assert.IsInstanceOfType<TimeoutException>(fastError);
        Assert.IsFalse(slowCall.IsCompleted);
        var slowError = await slowCall.Within();
        Assert.IsInstanceOfType<TimeoutException>(slowError);
        StringAssert.Contains(slowError.Message, "AttemptTimeout");
        Assert.IsGreaterThanOrEqualTo(2000 - TimerSlack, started.ElapsedMilliseconds);
    }

    [TestMethod]
    [TestCategory("TIME-04")]
    public async Task TIME_04_Timeouts_LeaveNoSourceTimerOrRegistration() {
        // Token requests succeed, API requests wait until their token is cancelled, a download gives one byte per read.
        var handler = new FakeHandler { Keep = false };
        handler.Script = async (r, ct) => {
            if (r.IsToken) return null;
            if (r.Uri.AbsolutePath.EndsWith(".pdf", StringComparison.Ordinal)) return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(new StallStream(0, reads: int.Parse(r.Uri.Query.Substring(1), System.Globalization.CultureInfo.InvariantCulture))) };
            await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false);
            return null;
        };
        using var timeouts = new FakturoidContext(handler, TestOptions.Fake(o => {
            o.MaxRetries = 0;
            o.AttemptTimeout = TimeSpan.FromMilliseconds(1);
        }));
        using var downloads = new FakturoidContext(handler, TestOptions.Fake());
        var caller = new CancellationTokenSource(); // never cancelled and never disposed, on purpose

        async Task RoundAsync(int calls, int reads) {
            for (var i = 0; i < calls; i += 100) {
                var errors = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => Wait.Catch(() => timeouts.GetAccountInfoAsync(caller.Token)))).ConfigureAwait(false);
                Assert.IsTrue(errors.All(e => e is TimeoutException), errors.FirstOrDefault(e => e is not TimeoutException)?.ToString());
            }
            var destination = new CountingStream();
            await downloads.Pipeline.DownloadAsync("invoices/1/download.pdf?" + reads, destination, caller.Token).ConfigureAwait(false);
            Assert.AreEqual(reads, destination.Count);
        }

        await RoundAsync(200, 200).Within(60000);
        var before = LiveBytes();
#if NET
        var timers = Timer.ActiveCount;
#endif
        await RoundAsync(10000, 10000).Within(120000);
#if NET
        Assert.IsLessThanOrEqualTo(timers, Timer.ActiveCount, "A timer of the library is left behind."); // Not equal: a timer of the runtime or of an earlier test may run out during the round
#endif
        var grown = LiveBytes() - before;
        Assert.IsLessThan(1 << 20, grown, grown + " bytes");
        GC.KeepAlive(caller);
    }

    [TestMethod]
    [TestCategory("TIME-05")]
    public async Task TIME_05_Timeout_IsToldApartFromCancellation_OnTheWire() {
        using var server = new TestServer();
        server.Script = r => r.IsToken ? null : new TestReply { BeforeHeaders = server.Stall };

        // The caller cancels.
        using (var context = new FakturoidContext(TestOptions.For(server))) {
            using var caller = new CancellationTokenSource();
            var call = Wait.Catch(() => context.GetAccountInfoAsync(caller.Token));
            await Wait.Until(() => server.Requests.Any(r => !r.IsToken));
            caller.Cancel();
            var ex = await call.Within();
            Assert.IsInstanceOfType<OperationCanceledException>(ex);
            Assert.AreEqual(caller.Token, ((OperationCanceledException)ex).CancellationToken);
        }

        // The attempt runs out; the caller's token stays as it was.
        using (var context = new FakturoidContext(TestOptions.For(server, o => {
            o.MaxRetries = 0;
            o.AttemptTimeout = TimeSpan.FromMilliseconds(200);
        }))) {
            using var caller = new CancellationTokenSource();
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync(caller.Token).Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "AttemptTimeout");
            Assert.IsFalse(caller.IsCancellationRequested);
        }

        // The supplied client's Timeout.
        using (var client = new HttpClient { Timeout = TimeSpan.FromMilliseconds(200) })
        using (var context = new FakturoidContext(client, TestOptions.For(server, o => o.MaxRetries = 0))) {
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "Timeout of the supplied HttpClient");
        }

        // The operation runs out.
        using (var context = new FakturoidContext(TestOptions.For(server, o => o.OperationTimeout = TimeSpan.FromMilliseconds(300)))) {
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "OperationTimeout");
        }
    }

    [TestMethod]
    [TestCategory("TIME-05")]
    public async Task TIME_05_Timeout_IsToldApartFromCancellation_InEveryPhase() {
        // The handler fails after the caller cancelled: cancellation, no retry.
        foreach (var failure in new Exception[] { new HttpRequestException("Connection reset."), new IOException("Connection reset.") }) {
            using var caller = new CancellationTokenSource();
            var handler = new FakeHandler {
                Script = (r, ct) => {
                    if (r.IsToken) return Task.FromResult<HttpResponseMessage>(null);
                    caller.Cancel();
                    throw failure;
                },
            };
            using var context = new FakturoidContext(handler, TestOptions.Fake());
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync(caller.Token).Within());
            Assert.IsInstanceOfType<OperationCanceledException>(ex, failure.GetType().Name);
            Assert.AreEqual(1, handler.ApiRequests);
        }

        // The handler fails after the attempt ran out: the attempt timeout.
        foreach (var failure in new Exception[] { new HttpRequestException("Connection reset."), new IOException("Connection reset.") }) {
            var handler = new FakeHandler {
                Script = async (r, ct) => {
                    if (r.IsToken) return null;
                    await Wait.Catch(() => Task.Delay(Timeout.Infinite, ct)).ConfigureAwait(false);
                    throw failure;
                },
            };
            using var context = new FakturoidContext(handler, TestOptions.Fake(o => {
                o.MaxRetries = 0;
                o.AttemptTimeout = TimeSpan.FromMilliseconds(100);
            }));
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<TimeoutException>(ex, failure.GetType().Name);
            StringAssert.Contains(ex.Message, "AttemptTimeout");
        }

        // The operation runs out during the token request.
        var stalled = new FakeHandler { Script = async (r, ct) => { await Task.Delay(Timeout.Infinite, ct).ConfigureAwait(false); return null; } };
        using (var context = new FakturoidContext(stalled, TestOptions.Fake(o => o.OperationTimeout = TimeSpan.FromMilliseconds(200)))) {
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "OperationTimeout");
        }

        // The operation runs out while it waits for the token request of another caller.
        var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var held = new FakeHandler {
            Script = async (r, ct) => {
                if (r.IsToken) await gate.Task.ConfigureAwait(false);
                return null;
            },
        };
        var leaderOptions = TestOptions.Fake();
        using (var leader = new FakturoidContext(held, leaderOptions))
        using (var waiter = new FakturoidContext(held, TestOptions.Fake(o => {
            o.ClientId = leaderOptions.ClientId;
            o.OperationTimeout = TimeSpan.FromMilliseconds(200);
        }))) {
            var lead = leader.GetAccountInfoAsync();
            var ex = await Wait.Catch(() => waiter.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "OperationTimeout");
            Assert.AreEqual(1, held.TokenRequests);
            gate.SetResult(true);
            await lead.Within();
        }

        // The operation runs out during a back-off with the real wait (the frozen clock lets the wait start).
        var clock = new FakeClock();
        var waited = false;
        var unavailable = new FakeHandler {
            Script = async (r, ct) => {
                if (r.IsToken) return null;
                await Task.Delay(200, ct).ConfigureAwait(false);
                return FakeHandler.Json(503);
            },
        };
        using (var context = new FakturoidContext(unavailable, TestOptions.Fake(o => {
            o.UtcNow = () => clock.Now;
            o.OperationTimeout = TimeSpan.FromMilliseconds(500);
            o.RetryBaseDelay = TimeSpan.FromMilliseconds(400);
            o.Delay = (delay, ct) => {
                Volatile.Write(ref waited, true);
                return Task.Delay(delay, ct);
            };
        }))) {
            await context.GetAccessTokenAsync().AsTask().Within();
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "OperationTimeout");
            Assert.IsTrue(waited);
        }

        // A cache that throws on a read: the call works and is not retried.
        var plain = new FakeHandler();
        using (var context = new FakturoidContext(plain, TestOptions.Fake(o => o.AccessTokenCache = new RecordingCache { FailGet = true }))) {
            await context.GetAccountInfoAsync().Within();
        }
        Assert.AreEqual("token api", plain.Kinds);
    }

    [TestMethod]
    [TestCategory("TIME-06")]
    public async Task TIME_06_LargeDownload_IsStreamed() {
        using var server = new TestServer();
        const long Size = 200L << 20;
        var samples = new List<long>();
        var destination = new CountingStream(32L << 20, _ => samples.Add(GC.GetTotalMemory(true)));
        // The server holds the last chunk until the destination got its first write: a client that buffers would never get there.
        server.Script = r => r.IsToken ? null : new TestReply { Generated = Size, BeforeLastChunk = () => destination.FirstWrite.Task };
        using var context = new FakturoidContext(TestOptions.For(server));
        await context.GetAccessTokenAsync().AsTask().Within();

        var start = GC.GetTotalMemory(true);
        Assert.IsTrue(await context.Invoices.DownloadPdfAsync(1, destination).Within(120000));
        Assert.AreEqual(Size, destination.Count);
        Assert.IsGreaterThanOrEqualTo(6, samples.Count);
        Assert.IsTrue(samples.All(s => s - start < 16 << 20), string.Join(", ", samples.Select(s => s - start)));
    }

    [TestMethod]
    [TestCategory("TIME-06")]
    public async Task TIME_06_StreamOverloads_WriteIntoTheDestination() {
        var handler = new FakeHandler();
        using var context = new FakturoidContext(handler, TestOptions.Fake());
        var downloads = new Func<Stream, Task<bool>>[] {
            s => context.Invoices.DownloadPdfAsync(1, s),
            s => context.Invoices.DownloadAttachment(1, 2, s),
            s => context.Expenses.DownloadAttachmentAsync(1, 2, s),
            s => context.InboxFiles.DownloadAsync(1, s),
        };
        foreach (var download in downloads) {
            using var destination = new MemoryStream();
            Assert.IsTrue(await download(destination).Within());
            CollectionAssert.AreEqual(new byte[] { 37, 80, 68, 70 }, destination.ToArray());
        }
        CollectionAssert.AreEqual(new byte[] { 37, 80, 68, 70 }, await context.Invoices.DownloadPdfAsync(1).Within());
    }

    [TestMethod]
    [TestCategory("TIME-06")]
    public async Task TIME_06_StalledBody_IsCutOffByTheAttemptTimeout() {
        using var server = new TestServer();

        // A 200 whose body stalls: once the body began, no retry.
        server.Script = r => r.IsToken ? null : new TestReply { Generated = 1000, StallAfterHeaders = true };
        using (var context = new FakturoidContext(TestOptions.For(server, o => o.AttemptTimeout = TimeSpan.FromMilliseconds(300)))) {
            var ex = await Wait.Catch(() => context.Invoices.DownloadPdfAsync(1, new CountingStream()).Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "AttemptTimeout");
            Assert.AreEqual(1, server.Requests.Count(r => !r.IsToken));
        }

        // A 404 whose body stalls.
        server.Script = r => r.IsToken ? null : new TestReply { Status = HttpStatusCode.NotFound, Generated = 1000, StallAfterHeaders = true };
        using (var context = new FakturoidContext(TestOptions.For(server, o => {
            o.AttemptTimeout = TimeSpan.FromMilliseconds(300);
            o.MaxRetries = 0;
        }))) {
            var ex = await Wait.Catch(() => context.Invoices.DownloadPdfAsync(2, new CountingStream()).Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "AttemptTimeout");
            Assert.AreEqual(1, server.Requests.Count(r => r.Path.EndsWith("/2/download.pdf", StringComparison.Ordinal)));
        }
    }

    [TestMethod]
    [TestCategory("TIME-06")]
    public async Task TIME_06_TricklingDownload_EndsAtOperationTimeout() {
        using var server = new TestServer();
        server.Script = r => r.IsToken ? null : new TestReply { Generated = 1 << 20, ChunkPause = 50 };
        using var context = new FakturoidContext(TestOptions.For(server, o => o.OperationTimeout = TimeSpan.FromMilliseconds(300)));
        await context.GetAccessTokenAsync().AsTask().Within();
        var destination = new CountingStream();
        var ex = await Wait.Catch(() => context.Invoices.DownloadPdfAsync(3, destination)).Within();
        Assert.IsInstanceOfType<TimeoutException>(ex);
        StringAssert.Contains(ex.Message, "OperationTimeout");
        Assert.IsLessThan(1 << 20, destination.Count);
        Assert.AreEqual(1, server.Requests.Count(r => !r.IsToken));
    }

    [TestMethod]
    [TestCategory("TIME-06")]
    public async Task TIME_06_StalledDestination_IsCutOffAtOperationTimeout() {
        var handler = new FakeHandler();
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.OperationTimeout = TimeSpan.FromMilliseconds(300)));
        using var destination = new StalledDestination();
        var ex = await Wait.Catch(() => context.Invoices.DownloadPdfAsync(1, destination)).Within();
        Assert.IsInstanceOfType<TimeoutException>(ex);
        StringAssert.Contains(ex.Message, "OperationTimeout");
        Assert.AreEqual(1, handler.ApiRequests);
    }

    [TestMethod]
    [TestCategory("TIME-02")]
    public async Task TIME_02_CancelDuringAStalledBodyRead_EndsTheDownload() {
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : StalledBody()) };
        using var context = new FakturoidContext(handler, TestOptions.Fake());
        using var caller = new CancellationTokenSource();
        var destination = new CountingStream();
        var call = Wait.Catch(() => context.Invoices.DownloadPdfAsync(1, destination, caller.Token));
        await destination.FirstWrite.Task.Within();
        caller.Cancel();
        Assert.IsInstanceOfType<OperationCanceledException>(await call.Within());
        Assert.AreEqual(1, handler.ApiRequests);
    }

    [TestMethod]
    [TestCategory("TIME-06")]
    public async Task TIME_06_StalledBodyRead_IsCutOffByTheAttemptTimeout() {
        var handler = new FakeHandler { Script = (r, ct) => Task.FromResult<HttpResponseMessage>(r.IsToken ? null : StalledBody()) };
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.AttemptTimeout = TimeSpan.FromMilliseconds(200)));
        var ex = await Wait.Catch(() => context.Invoices.DownloadPdfAsync(1, new CountingStream())).Within();
        Assert.IsInstanceOfType<TimeoutException>(ex);
        StringAssert.Contains(ex.Message, "AttemptTimeout");
        Assert.AreEqual(1, handler.ApiRequests);
    }

    // A 200 whose body gives 10 bytes and then reads that ignore their token.
    private static HttpResponseMessage StalledBody() => new(HttpStatusCode.OK) { Content = new StreamContent(new StallStream(10)) };

    // A destination whose write never completes on its own.
    private sealed class StalledDestination : Stream {
        public override bool CanRead => false;

        public override bool CanSeek => false;

        public override bool CanWrite => true;

        public override long Length => throw new NotSupportedException();

        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => Task.Delay(Timeout.Infinite, cancellationToken);

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override void Flush() { }

        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();
    }

    [TestMethod]
    [TestCategory("TIME-07")]
    public async Task TIME_07_EveryResponse_IsDisposed() {
        using var caller = new CancellationTokenSource();
        var counts = new ConcurrentDictionary<string, int>();
        var handler = new FakeHandler();
        handler.Script = (r, ct) => {
            if (r.IsToken) return Task.FromResult<HttpResponseMessage>(null);
            var name = r.Uri.Segments.Last();
            var n = counts.AddOrUpdate(name, 1, (_, v) => v + 1);
            HttpResponseMessage response = name switch {
                "s404.json" => FakeHandler.Json(404),
                "s422.json" => FakeHandler.Json(422, "{\"errors\":{\"name\":[\"is required\"]}}"),
                "r429.json" => n == 1 ? FakeHandler.Json(429) : null,
                "s500.json" => FakeHandler.Json(500),
                "a401.json" => n == 1 ? FakeHandler.Json(401) : null,
                "s302.json" => FakeHandler.Json(302),
                "9.json" => FakeHandler.Json(200, "<html>not JSON</html>"),
                "cancel.json" => Cancel(caller),
                _ => null,
            };
            return Task.FromResult(response);
        };
        using var context = new FakturoidContext(handler, TestOptions.Fake());

        var calls = new Func<Task>[] {
            () => context.Pipeline.SendAsync(HttpMethod.Get, "s200.json", null, default),
            () => context.Pipeline.SendAsync(HttpMethod.Get, "s404.json", null, default),
            () => context.Pipeline.SendAsync(HttpMethod.Post, "s422.json", "{}", default),
            () => context.Pipeline.SendAsync(HttpMethod.Get, "r429.json", null, default),
            () => context.Pipeline.SendAsync(HttpMethod.Get, "s500.json", null, default),
            () => context.Pipeline.SendAsync(HttpMethod.Get, "a401.json", null, default),
            () => context.Pipeline.SendAsync(HttpMethod.Get, "s302.json", null, default),
            () => context.Pipeline.SendAsync(HttpMethod.Get, "cancel.json", null, caller.Token),
            () => context.Subjects.SelectSingleAsync(9),
        };
        foreach (var call in calls) await Wait.Catch(() => call().Within());

        Assert.IsGreaterThanOrEqualTo(15, handler.Responses.Length);
        Assert.IsTrue(handler.Responses.All(r => r.Disposed));
    }

    [TestMethod]
    [TestCategory("TIME-07")]
    public async Task TIME_07_OneConnection_CancelledDownloadsNeverHang() {
        using var server = new TestServer();
        server.Script = r => r.IsToken ? null : new TestReply { Generated = 1 << 20, ChunkPause = 2 };
        using var context = new FakturoidContext(TestOptions.For(server, o => {
            o.MaxConnectionsPerServer = 1;
            o.AttemptTimeout = TimeSpan.FromSeconds(5);
        }));

        for (var i = 0; i < 20; i++) {
            using var caller = new CancellationTokenSource();
            var destination = new CountingStream();
            var cancel = i % 3 == 1;
            if (cancel) _ = destination.FirstWrite.Task.ContinueWith(_ => caller.Cancel(), CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
            var ex = await Wait.Catch(() => context.Invoices.DownloadPdfAsync(1, destination, caller.Token).Within(15000));
            if (cancel) {
                Assert.IsInstanceOfType<OperationCanceledException>(ex, "download " + i);
            } else {
                Assert.IsNull(ex, "download " + i + ": " + ex);
                Assert.AreEqual(1 << 20, destination.Count);
            }
        }
    }

    // Starts the call, cancels it once it reached the given point, and checks that it ended within 1 s without another request.
    private static async Task CancelDuringAsync(TestServer server, Func<CancellationToken, Task> call, Func<bool> reached) {
        using var caller = new CancellationTokenSource();
        var running = Wait.Catch(() => call(caller.Token));
        await Wait.Until(reached);
        var requests = server.Requests.Length;
        var watch = Stopwatch.StartNew();
        caller.Cancel();
        var ex = await running.Within();
        watch.Stop();
        Assert.IsInstanceOfType<OperationCanceledException>(ex);
        Assert.IsLessThan(1000, watch.ElapsedMilliseconds);
        Assert.AreEqual(requests, server.Requests.Length);
    }

    private static TrackingResponse Cancel(CancellationTokenSource caller) {
        caller.Cancel();
        return FakeHandler.Json(503);
    }

    // The bytes of the live objects after forced compacting collections, with the finalizers run in between. GC.GetTotalMemory can count
    // the free gaps that a sweeping collection leaves, and with the segment-based GC of .NET 10 (as on macOS arm64) it counts objects of the older
    // generations twice, so its total moved by megabytes with no object retained. The collection's own figures count neither.
    private static long LiveBytes() {
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
#if NET
        var collection = GC.GetGCMemoryInfo(GCKind.FullBlocking);
        return collection.HeapSizeBytes - collection.FragmentedBytes;
#else
        return GC.GetTotalMemory(false);
#endif
    }

    internal static bool IsTaskLike(Type type) => typeof(Task).IsAssignableFrom(type) || type == typeof(ValueTask) || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(ValueTask<>));

    [TestMethod]
    [TestCategory("TIME-02")]
    public async Task TIME_02_BufferedBodyStalls_EndsByCancellationAndByTheAttemptTimeout() {
        using var server = new TestServer();
        server.Script = r => r.IsToken ? null : new TestReply { Generated = 1000, StallAfterHeaders = true };

        // The caller cancels while the body of a buffered JSON call is stalled.
        using (var context = new FakturoidContext(TestOptions.For(server))) {
            using var caller = new CancellationTokenSource();
            var call = Wait.Catch(() => context.GetAccountInfoAsync(caller.Token));
            await Wait.Until(() => server.Requests.Any(r => !r.IsToken));
            await Wait.Pause(200);
            var watch = Stopwatch.StartNew();
            caller.Cancel();
            Assert.IsInstanceOfType<OperationCanceledException>(await call.Within());
            Assert.IsLessThan(1000, watch.ElapsedMilliseconds);
        }

        // Nobody cancels: the attempt timeout covers the body.
        using (var context = new FakturoidContext(TestOptions.For(server, o => {
            o.MaxRetries = 0;
            o.AttemptTimeout = TimeSpan.FromMilliseconds(300);
        }))) {
            var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
            Assert.IsInstanceOfType<TimeoutException>(ex);
            StringAssert.Contains(ex.Message, "AttemptTimeout");
        }
    }

    [TestMethod]
    [TestCategory("TIME-04")]
    public async Task TIME_04_ClientsOfTheLibrary_HaveNoTimeoutOfTheirOwn_AndTheDefaultsAreFinite() {
        var options = new FakturoidContextOptions();
        Assert.AreEqual(TimeSpan.FromSeconds(30), options.AttemptTimeout);
        Assert.AreEqual(TimeSpan.FromSeconds(100), options.OperationTimeout);

        // The client of the default transport.
        var client = FakturoidDefaultTransport.Rent(out var lease);
        Assert.AreEqual(Timeout.InfiniteTimeSpan, client.Timeout);
        lease?.Dispose();

        // The client around a supplied handler.
        using var context = new FakturoidContext(new FakeHandler(), TestOptions.Fake());
        var owned = (HttpClient)typeof(FakturoidContext).GetField("ownedClient", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(context);
        Assert.AreEqual(Timeout.InfiniteTimeSpan, owned.Timeout);

        // Infinite library timeouts leave nothing that would end a slow call: here 250 ms under both.
        using var server = new TestServer();
        server.Script = r => r.IsToken ? null : new TestReply { BeforeHeaders = () => Wait.Pause(250), Body = new byte[] { 123, 125 } };
        using var patient = new FakturoidContext(TestOptions.For(server, o => {
            o.AttemptTimeout = Timeout.InfiniteTimeSpan;
            o.OperationTimeout = Timeout.InfiniteTimeSpan;
        }));
        await patient.GetAccountInfoAsync().Within();
    }

    [TestMethod]
    [TestCategory("TIME-04")]
    public async Task TIME_04_TokenRequest_HasItsOwnAttemptTimeout() {
        using var server = new TestServer();
        server.Script = r => r.IsToken ? new TestReply { BeforeHeaders = server.Stall } : null;
        using var context = new FakturoidContext(TestOptions.For(server, o => {
            o.MaxRetries = 0;
            o.AttemptTimeout = TimeSpan.FromMilliseconds(300);
        }));
        var watch = Stopwatch.StartNew();
        var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
        Assert.IsInstanceOfType<TimeoutException>(ex);
        StringAssert.Contains(ex.Message, "AttemptTimeout");
        Assert.IsLessThan(10000, watch.ElapsedMilliseconds); // the default operation timeout is 100 s
        Assert.AreEqual(0, server.Requests.Count(r => !r.IsToken));
    }

}
