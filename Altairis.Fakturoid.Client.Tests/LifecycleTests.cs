using System.Diagnostics;
using System.Net;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// LIFE-01 to LIFE-06: one transport per process, ownership of supplied transports, injection, and connections that are renewed.
/// </summary>
[TestClass]
public sealed class LifecycleTests : TestBase {

    [TestMethod]
    [TestCategory("LIFE-01")]
    public async Task LIFE_01_DefaultTransport_OneHandlerForAllContexts() {
        var now = 0L;
        FakturoidDefaultTransport.Ticks = () => Volatile.Read(ref now);
        using var server = new TestServer();
#if NETFRAMEWORK
        // On .NET Framework the host's limit applies, and a loopback host has none; set the 20 of modern .NET, as a host would.
        var servicePoint = ServicePointManager.FindServicePoint(server.Root);
        servicePoint.ConnectionLimit = 20;
#endif
        var contexts = Enumerable.Range(0, 50).Select(_ => new FakturoidContext(TestOptions.For(server))).ToArray();

        await Task.WhenAll(Enumerable.Range(0, 1000).Select(i => contexts[i % 50].GetAccountInfoAsync())).Within();
        await FakturoidContext.GetCurrentUserAsync(TestOptions.For(server)).Within();
        Assert.AreEqual(1, FakturoidDefaultTransport.HandlersCreated);

        // The netstandard2.0 assembly renews its handler once per lifetime; the net10.0 assembly never needs another one.
        for (var k = 0; k < 3; k++) {
            Interlocked.Add(ref now, Stopwatch.Frequency * 301);
            await contexts[k].GetAccountInfoAsync().Within();
        }
        Assert.AreEqual(Library.IsNetStandard ? 4 : 1, FakturoidDefaultTransport.HandlersCreated);
        Assert.AreEqual(1004, server.Requests.Count(r => !r.IsToken));
        // A handler made anywhere else (for example one per token request) would open connections of its own.
        Assert.IsLessThanOrEqualTo(20 * FakturoidDefaultTransport.HandlersCreated, server.Accepted);
        Assert.AreEqual(51, server.Requests.Count(r => r.IsToken));
#if NETFRAMEWORK
        GC.KeepAlive(servicePoint); // ServicePointManager holds it weakly
#endif
    }

    [TestMethod]
    [TestCategory("LIFE-01")]
    public async Task LIFE_01_OtherTransportSettings_Throw() {
        using var server = new TestServer();
        using var first = new FakturoidContext(TestOptions.For(server, o => o.ConnectionLifetime = TimeSpan.FromMinutes(1)));
        for (var minutes = 2; minutes <= 50; minutes++) {
            var lifetime = TimeSpan.FromMinutes(minutes);
            var ex = Wait.Catch(() => new FakturoidContext(TestOptions.For(server, o => o.ConnectionLifetime = lifetime)));
            Assert.IsInstanceOfType<ArgumentException>(ex, "ConnectionLifetime " + lifetime);
        }
        Assert.IsInstanceOfType<ArgumentException>(Wait.Catch(() => new FakturoidContext(TestOptions.For(server, o => {
            o.ConnectionLifetime = TimeSpan.FromMinutes(1);
            o.MaxConnectionsPerServer = 7;
        }))));
        Assert.IsInstanceOfType<ArgumentException>(await Wait.Catch(() => FakturoidContext.GetCurrentUserAsync(TestOptions.For(server))));

        await first.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, FakturoidDefaultTransport.HandlersCreated);
    }

    [TestMethod]
    [TestCategory("LIFE-01")]
    public async Task LIFE_01_SuppliedTransports_CreateNoHandler() {
        var handler = new FakeHandler();
        using var client = new HttpClient(handler);
        using var withClient = new FakturoidContext(client, TestOptions.Fake());
        using var withHandler = new FakturoidContext(handler, TestOptions.Fake());
        using var withFactory = new FakturoidContext(() => client, TestOptions.Fake());

        await withClient.GetAccountInfoAsync().Within();
        await withHandler.GetAccountInfoAsync().Within();
        await withFactory.GetAccountInfoAsync().Within();
        await FakturoidContext.GetCurrentUserAsync(TestOptions.Fake(), client).Within();
        Assert.AreEqual(0, FakturoidDefaultTransport.HandlersCreated);
        Assert.AreEqual(8, handler.Requests.Length);
    }

    [TestMethod]
    [TestCategory("LIFE-02")]
    public async Task LIFE_02_Dispose_LeavesSuppliedTransportsAlone() {
        // (a) A supplied client still sends after the context is disposed.
        var clientHandler = new FakeHandler();
        using var client = new HttpClient(clientHandler);
        var withClient = new FakturoidContext(client, TestOptions.Fake());
        await withClient.GetAccountInfoAsync().Within();
        withClient.Dispose();
        using (var response = await client.GetAsync(new Uri(TestOptions.FakeBase, "accounts/acc/account.json")).Within()) {
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        // (b) A supplied handler is never disposed, (d) and a second Dispose does not throw.
        var handler = new FakeHandler();
        var withHandler = new FakturoidContext(handler, TestOptions.Fake());
        await withHandler.GetAccountInfoAsync().Within();
        withHandler.Dispose();
        withHandler.Dispose();
        Assert.IsFalse(handler.Disposed);

        // A factory's clients are never disposed.
        var factoryHandler = new FakeHandler();
        using var factoryClient = new HttpClient(factoryHandler);
        var withFactory = new FakturoidContext(() => factoryClient, TestOptions.Fake());
        await withFactory.GetAccountInfoAsync().Within();
        withFactory.Dispose();
        Assert.IsFalse(factoryHandler.Disposed);
        Assert.IsFalse(clientHandler.Disposed);

        // (c) Disposing one context of the default transport leaves another one working.
        using var server = new TestServer();
        var one = new FakturoidContext(TestOptions.For(server));
        using var other = new FakturoidContext(TestOptions.For(server));
        await one.GetAccountInfoAsync().Within();
        one.Dispose();
        one.Dispose();
        Assert.AreEqual("Test Account", (await other.GetAccountInfoAsync().Within()).Name);
    }

    [TestMethod]
    [TestCategory("LIFE-03")]
    public async Task LIFE_03_EveryForm_SendsThroughTheSuppliedTransport() {
        var clientHandler = new FakeHandler();
        using (var client = new HttpClient(clientHandler))
        using (var context = new FakturoidContext(client, TestOptions.Fake())) {
            await context.GetAccountInfoAsync().Within();
        }
        Assert.AreEqual("token api", clientHandler.Kinds);

        var handler = new FakeHandler();
        using (var context = new FakturoidContext(handler, TestOptions.Fake())) {
            await context.GetAccountInfoAsync().Within();
        }
        Assert.AreEqual("token api", handler.Kinds);

        // Form 3: one factory call per operation; the token request goes through the client of its operation, and a retry asks for none.
        var handlers = new List<FakeHandler>();
        var clients = new List<HttpClient>();
        var first503 = 0;
        using var withFactory = new FakturoidContext(() => {
            var h = new FakeHandler {
                Script = (r, ct) => Task.FromResult<HttpResponseMessage>(!r.IsToken && r.Uri.AbsolutePath.EndsWith("/subjects/3.json", StringComparison.Ordinal) && Interlocked.Exchange(ref first503, 1) == 0 ? FakeHandler.Json(503) : null),
            };
            handlers.Add(h);
            var c = new HttpClient(h);
            clients.Add(c);
            return c;
        }, TestOptions.Fake());
        await withFactory.GetAccountInfoAsync().Within();
        await withFactory.Subjects.SelectSingleAsync(2).Within();
        await withFactory.Subjects.SelectSingleAsync(3).Within();
        Assert.HasCount(3, handlers);
        CollectionAssert.AreEqual(new[] { "token api", "api", "api api" }, handlers.Select(h => h.Kinds).ToArray());
        foreach (var c in clients) c.Dispose();

        // The static methods.
        var staticHandler = new FakeHandler();
        using (var client = new HttpClient(staticHandler)) {
            await FakturoidContext.GetCurrentUserAsync(TestOptions.Fake(), client).Within();
            await FakturoidContext.ExchangeAuthorizationCodeAsync(TestOptions.Fake(), "code-1", "https://example.invalid/callback", client).Within();
        }
        Assert.AreEqual("token api token", staticHandler.Kinds);
        StringAssert.Contains(staticHandler.Requests[2].Body, "authorization_code");
    }

    [TestMethod]
    [TestCategory("LIFE-03")]
    public async Task LIFE_03_TypedClient_ResolvesAndUsesTheHostPipeline() {
        var services = new ServiceCollection();
        services.AddSingleton(TestOptions.Fake());
        MarkerHandler marker = null;
        var handler = new FakeHandler();
        services.AddHttpClient<FakturoidContext>().AddHttpMessageHandler(() => marker = new MarkerHandler()).WithFake(() => handler);
        using var provider = services.BuildServiceProvider();

        var context = provider.GetRequiredService<FakturoidContext>();
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(2, marker.Hits);
        Assert.AreEqual("token api", handler.Kinds);
    }

    [TestMethod]
    [TestCategory("LIFE-04")]
    public async Task LIFE_04_FactoryForm_PicksUpRenewedHandlers() {
        var created = 0;
        var services = new ServiceCollection();
        services.AddHttpClient("fakturoid").SetHandlerLifetime(TimeSpan.FromSeconds(1)).WithFake(() => {
            Interlocked.Increment(ref created);
            return new FakeHandler();
        });
        using var provider = services.BuildServiceProvider();
        var factory = provider.GetRequiredService<IHttpClientFactory>();
        using var context = new FakturoidContext(() => factory.CreateClient("fakturoid"), TestOptions.Fake());

        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(1, Volatile.Read(ref created));

        // The factory renews the handler a moment after its lifetime; the singleton context picks the new one up.
        for (var waited = 0; Volatile.Read(ref created) < 2 && waited < 10000; waited += 250) {
            await Wait.Pause(250);
            await context.GetAccountInfoAsync().Within();
        }
        Assert.IsGreaterThan(1, Volatile.Read(ref created));
    }

    [TestMethod]
    [TestCategory("LIFE-04")]
    public void LIFE_04_NoStaticFieldHoldsAHandler() {
        var holders = typeof(FakturoidContext).Assembly.GetTypes()
            .Where(t => t != typeof(FakturoidDefaultTransport) && t.DeclaringType != typeof(FakturoidDefaultTransport))
            .SelectMany(t => t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            .Where(f => typeof(HttpMessageInvoker).IsAssignableFrom(f.FieldType) || typeof(HttpMessageHandler).IsAssignableFrom(f.FieldType))
            .Select(f => f.DeclaringType.Name + "." + f.Name)
            .ToArray();
        Assert.IsEmpty(holders, string.Join(", ", holders));
    }

#if NET
    [TestMethod]
    [TestCategory("LIFE-05")]
    public async Task LIFE_05_DefaultTransport_OpensANewConnectionAfterTheLifetime() {
        using var server = new TestServer();
        await NewConnectionAfterLifetimeAsync(server);
    }
#endif

#if NETFRAMEWORK
    [TestMethod]
    [TestCategory("LIFE-06")]
    public async Task LIFE_06_DefaultTransport_OpensANewConnectionAfterTheLifetime() {
        using var server = new TestServer();
        var servicePoint = ServicePointManager.FindServicePoint(server.Root);
        servicePoint.ConnectionLeaseTimeout = 123456;
        await NewConnectionAfterLifetimeAsync(server);
        Assert.AreEqual(123456, servicePoint.ConnectionLeaseTimeout);
    }
#endif

    [TestMethod]
    [TestCategory("LIFE-06")]
    public async Task LIFE_06_Lease_HeldRequestKeepsItsHandlerAcrossRecycles() {
        if (!Library.IsNetStandard) Assert.Inconclusive("Only the netstandard2.0 assembly recycles its handler; the net10.0 assembly is LIFE_05.");
        var now = 0L;
        FakturoidDefaultTransport.Ticks = () => Volatile.Read(ref now);
        var held = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var server = new TestServer();
        server.Script = r => r.Path.EndsWith("/held.json", StringComparison.Ordinal) ? new TestReply { BeforeHeaders = () => held.Task } : null;
        using var context = new FakturoidContext(TestOptions.For(server));

        await context.GetAccountInfoAsync().Within();
        var call = context.Pipeline.SendAsync(HttpMethod.Get, "held.json", null, default);
        await Wait.Until(() => server.Requests.Any(r => r.Path.EndsWith("/held.json", StringComparison.Ordinal)));

        Interlocked.Add(ref now, Stopwatch.Frequency * 301);
        await context.GetAccountInfoAsync().Within(); // the second handler; the first is retired and still held
        Interlocked.Add(ref now, Stopwatch.Frequency * 301);
        await context.GetAccountInfoAsync().Within(); // the third; the second goes at the swap
        Assert.AreEqual(3, FakturoidDefaultTransport.HandlersCreated);
        Assert.AreEqual(1, FakturoidDefaultTransport.HandlersDisposed);

        held.SetResult(true);
        await call.Within();
        Assert.AreEqual(2, FakturoidDefaultTransport.HandlersDisposed);
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual(2, FakturoidDefaultTransport.HandlersDisposed);
    }

    // A request, a wait longer than the lifetime, a request: the second one comes on a connection the server had not seen before the wait.
    private static async Task NewConnectionAfterLifetimeAsync(TestServer server) {
        using var context = new FakturoidContext(TestOptions.For(server, o => o.ConnectionLifetime = TimeSpan.FromMilliseconds(300)));
        await context.GetAccountInfoAsync().Within();
        var seen = server.Accepted;
        await Wait.Pause(600);
        await context.GetAccountInfoAsync().Within();
        Assert.IsGreaterThanOrEqualTo(2, server.Accepted);
        Assert.IsGreaterThan(seen, server.Requests.Last().Connection);

        // A connection in continuous use is retired as well: requests every 20 ms for 1.5 s (five lifetimes) never stay on one connection for long.
        var spans = new Dictionary<int, (long First, long Last)>();
        var watch = Stopwatch.StartNew();
        while (watch.ElapsedMilliseconds < 1500) {
            await context.GetAccountInfoAsync().Within();
            var connection = server.Requests.Last().Connection;
            var now = watch.ElapsedMilliseconds;
            spans[connection] = spans.TryGetValue(connection, out var span) ? (span.First, now) : (now, now);
            await Wait.Pause(20);
        }
        Assert.IsGreaterThanOrEqualTo(3, spans.Count);
        Assert.IsTrue(spans.Values.All(s => s.Last - s.First < 900), string.Join(", ", spans.Select(s => s.Key + ": " + (s.Value.Last - s.Value.First))));
    }

    [TestMethod]
    [TestCategory("LIFE-05")]
    public void LIFE_05_ConnectionLifetime_DefaultsToFiveMinutes() {
        Assert.AreEqual(TimeSpan.FromMinutes(5), new FakturoidContextOptions().ConnectionLifetime);
    }

}
