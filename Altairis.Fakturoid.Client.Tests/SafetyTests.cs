using System.Net;
using System.Reflection;
using System.Text;

namespace Altairis.Fakturoid.Client.Tests;

/// <summary>
/// SAFE-01 to SAFE-08, API-01 and API-02: shared use, per-request headers, supplied clients left alone, no cookies, no process-wide settings,
/// the connection bound, HTTP versions, the proxy, the User-Agent and https only.
/// </summary>
[TestClass]
public sealed class SafetyTests : TestBase {

    [TestMethod]
    [TestCategory("SAFE-01")]
    public async Task SAFE_01_ParallelCalls_EachGetsItsOwnResult() {
        var handler = new FakeHandler { Script = async (r, ct) => { await Task.Yield(); return null; } };
        using var context = new FakturoidContext(handler, TestOptions.Fake());

        var calls = Enumerable.Range(1, 200).Select(async i => {
            if (i % 3 == 0) return (await context.GetAccountInfoAsync().ConfigureAwait(false)).Name;
            var subject = await context.Subjects.SelectSingleAsync(i).ConfigureAwait(false);
            return subject.Id + " " + subject.Name;
        }).ToArray();
        var results = await Task.WhenAll(calls).Within();

        for (var i = 1; i <= 200; i++) Assert.AreEqual(i % 3 == 0 ? "Acc" : i + " Subject " + i, results[i - 1]);
        Assert.AreEqual(1, handler.TokenRequests);
    }

    [TestMethod]
    [TestCategory("SAFE-01")]
    public void SAFE_01_PublicTypes_HaveNoPublicSetters() {
        var setters = typeof(FakturoidContext).Assembly.GetExportedTypes()
            .Where(t => t != typeof(FakturoidContextOptions) && t.Namespace != "Altairis.Fakturoid.Client.Models")
            .SelectMany(t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(p => p.SetMethod != null && p.SetMethod.IsPublic)
            .Select(p => p.DeclaringType.Name + "." + p.Name)
            .ToArray();
        Assert.IsEmpty(setters, string.Join(", ", setters));
    }

    [TestMethod]
    [TestCategory("SAFE-01")]
    public void SAFE_01_Options_EveryCheck() {
        var cases = new (string Name, Action<FakturoidContextOptions> Change, string Parameter)[] {
            ("no account", o => o.AccountName = " ", "AccountName"),
            ("no client id", o => o.ClientId = null, "ClientId"),
            ("no secret", o => o.ClientSecret = "", "ClientSecret"),
            ("secret and provider", o => o.ClientSecretProvider = () => "s", "ClientSecretProvider"),
            ("no user agent", o => o.UserAgent = null, "UserAgent"),
            ("bad user agent", o => o.UserAgent = "MyApp", "UserAgent"),
            ("no base address", o => o.BaseAddress = null, "BaseAddress"),
            ("relative base address", o => o.BaseAddress = new Uri("api/v3/", UriKind.Relative), "BaseAddress"),
            ("http", o => o.BaseAddress = new Uri("http://fakturoid.invalid/api/v3/"), "BaseAddress"),
            ("user info", o => o.BaseAddress = new Uri("https://user:pass@fakturoid.invalid/api/v3/"), "BaseAddress"),
            ("query", o => o.BaseAddress = new Uri("https://fakturoid.invalid/api/v3/?a=1"), "BaseAddress"),
            ("fragment", o => o.BaseAddress = new Uri("https://fakturoid.invalid/api/v3/#a"), "BaseAddress"),
            ("attempt timeout zero", o => o.AttemptTimeout = TimeSpan.Zero, "AttemptTimeout"),
            ("attempt timeout negative", o => o.AttemptTimeout = TimeSpan.FromSeconds(-2), "AttemptTimeout"),
            ("attempt timeout too long", o => o.AttemptTimeout = TimeSpan.FromDays(25), "AttemptTimeout"),
            ("operation timeout zero", o => o.OperationTimeout = TimeSpan.Zero, "OperationTimeout"),
            ("operation timeout too long", o => o.OperationTimeout = TimeSpan.FromDays(25), "OperationTimeout"),
            ("negative base delay", o => o.RetryBaseDelay = TimeSpan.FromSeconds(-1), "RetryBaseDelay"),
            ("negative max delay", o => o.MaxRetryDelay = TimeSpan.FromSeconds(-1), "MaxRetryDelay"),
            ("max delay too long", o => o.MaxRetryDelay = TimeSpan.FromDays(25), "MaxRetryDelay"),
            ("negative retries", o => o.MaxRetries = -1, "MaxRetries"),
            ("lifetime zero", o => o.ConnectionLifetime = TimeSpan.Zero, "ConnectionLifetime"),
            ("lifetime too long", o => o.ConnectionLifetime = TimeSpan.FromDays(25), "ConnectionLifetime"),
            ("lifetime infinite", o => o.ConnectionLifetime = Timeout.InfiniteTimeSpan, "ConnectionLifetime"),
            ("no connections", o => o.MaxConnectionsPerServer = 0, "MaxConnectionsPerServer"),
        };
        foreach (var (name, change, parameter) in cases) {
            var ex = Wait.Catch(() => new FakturoidContext(new FakeHandler(), TestOptions.Fake(change)));
            Assert.IsInstanceOfType<ArgumentException>(ex, name);
            Assert.AreEqual(parameter, ((ArgumentException)ex).ParamName, name);
        }
        Assert.IsInstanceOfType<ArgumentNullException>(Wait.Catch(() => new FakturoidContext(new FakeHandler(), null)));

        // The limits themselves are valid.
        using var valid = new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => {
            o.AttemptTimeout = Timeout.InfiniteTimeSpan;
            o.OperationTimeout = Timeout.InfiniteTimeSpan;
            o.RetryBaseDelay = TimeSpan.Zero;
            o.MaxRetryDelay = TimeSpan.Zero;
            o.MaxRetries = 0;
            o.MaxConnectionsPerServer = 1;
        }));
    }

    [TestMethod]
    [TestCategory("SAFE-02")]
    public async Task SAFE_02_TwoTenantsOnOneClient_EachRequestCarriesItsOwnHeaders() {
        var handler = new FakeHandler { Script = async (r, ct) => { await Task.Yield(); return null; } };
        using var client = new HttpClient(handler);
        var a = TestOptions.Fake(o => {
            o.AccountName = "a";
            o.UserAgent = "TenantA (a@example.com)";
        });
        var b = TestOptions.Fake(o => {
            o.AccountName = "b";
            o.UserAgent = "TenantB (b@example.com)";
        });
        using var contextA = new FakturoidContext(client, a);
        using var contextB = new FakturoidContext(client, b);
        Assert.IsEmpty(client.DefaultRequestHeaders);

        await Task.WhenAll(Enumerable.Range(0, 1000).Select(i => (i % 2 == 0 ? contextA : contextB).GetAccountInfoAsync())).Within();

        Assert.IsEmpty(client.DefaultRequestHeaders);
        Assert.AreEqual(2, handler.TokenRequests);
        foreach (var request in handler.Requests) {
            var tenant = request.IsToken ? (request.ClientId == a.ClientId ? a : b) : (request.Uri.AbsolutePath.Contains("/accounts/a/") ? a : b);
            Assert.AreEqual(tenant.UserAgent, request.UserAgent);
            if (!request.IsToken) StringAssert.StartsWith(request.Authorization, "Bearer tok-" + tenant.ClientId + "-");
        }
    }

    [TestMethod]
    [TestCategory("SAFE-02")]
    public async Task SAFE_02_RotatedSecret_IsUsedByTheNextCall() {
        var handler = new FakeHandler();
        var secret = "secret-one";
        var options = TestOptions.Fake(o => {
            o.ClientSecret = null;
            o.ClientSecretProvider = () => Volatile.Read(ref secret);
        });
        using var context = new FakturoidContext(handler, options);
        await context.GetAccountInfoAsync().Within();

        Volatile.Write(ref secret, "secret-two");
        await context.GetAccountInfoAsync().Within();
        Assert.AreEqual("token api token api", handler.Kinds);
        Assert.AreEqual("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(options.ClientId + ":secret-two")), handler.Requests[2].Authorization);
        Assert.AreEqual("Bearer " + handler.LastToken, handler.Requests[3].Authorization);

        Volatile.Write(ref secret, null);
        Assert.IsInstanceOfType<InvalidOperationException>(await Wait.Catch(() => context.GetAccountInfoAsync()));
        Assert.HasCount(4, handler.Requests);
    }

    [TestMethod]
    [TestCategory("SAFE-03")]
    public async Task SAFE_03_SuppliedClient_IsNeverChanged() {
        // (a) A client that already sent a request, so that any change of it would throw.
        var handler = new FakeHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("https://other.fakturoid.invalid/elsewhere/"), Timeout = TimeSpan.FromSeconds(77), MaxResponseContentBufferSize = 1234567 };
        client.DefaultRequestHeaders.Add("X-Host", "1");
        using (await client.GetAsync(new Uri("ping", UriKind.Relative)).Within()) { }
        using var context = new FakturoidContext(client, TestOptions.Fake());

        await context.GetAccountInfoAsync().Within();
        await context.Subjects.SelectSingleAsync(4).Within();

        Assert.AreEqual(new Uri("https://other.fakturoid.invalid/elsewhere/"), client.BaseAddress);
        Assert.AreEqual(TimeSpan.FromSeconds(77), client.Timeout);
        Assert.AreEqual(1234567, client.MaxResponseContentBufferSize);
        Assert.AreEqual("X-Host: 1", client.DefaultRequestHeaders.ToString().Trim());

        // (b) The client's BaseAddress points elsewhere; the requests go to the configured API base.
        CollectionAssert.AreEqual(new[] {
            "https://other.fakturoid.invalid/elsewhere/ping",
            "https://fakturoid.invalid/api/v3/oauth/token",
            "https://fakturoid.invalid/api/v3/accounts/acc/account.json",
            "https://fakturoid.invalid/api/v3/accounts/acc/subjects/4.json",
        }, handler.Requests.Select(r => r.Uri.AbsoluteUri).ToArray());
    }

    [TestMethod]
    [TestCategory("SAFE-04")]
    public async Task SAFE_04_DefaultTransport_KeepsNoCookies() {
        using var server = new TestServer();
        server.Script = r => r.Path.Contains("/accounts/a/") ? server.Answer(r).With("Set-Cookie", "session=tenant-a; Path=/") : null;
        using var a = new FakturoidContext(TestOptions.For(server, o => o.AccountName = "a"));
        using var b = new FakturoidContext(TestOptions.For(server, o => o.AccountName = "b"));

        await a.GetAccountInfoAsync().Within();
        await b.GetAccountInfoAsync().Within();
        await a.GetAccountInfoAsync().Within();

        Assert.AreEqual(3, server.Requests.Count(r => !r.IsToken));
        Assert.IsTrue(server.Requests.All(r => r.Header("Cookie") == null));
    }

    [TestMethod]
    [TestCategory("SAFE-05")]
    public async Task SAFE_05_DefaultTransport_WritesNoProcessWideSetting() {
        var before = ServicePointSettings();
#if NETFRAMEWORK
        var proxy = WebRequest.DefaultWebProxy;
#else
        var proxy = HttpClient.DefaultProxy;
#endif
        using var server = new TestServer();
        using var context = new FakturoidContext(TestOptions.For(server));
        await Task.WhenAll(Enumerable.Range(0, 20).Select(i => context.GetAccountInfoAsync())).Within();

        CollectionAssert.AreEqual(before, ServicePointSettings());
#if NETFRAMEWORK
        Assert.AreSame(proxy, WebRequest.DefaultWebProxy);
#else
        Assert.AreSame(proxy, HttpClient.DefaultProxy);
#endif
    }

    [TestMethod]
    [TestCategory("SAFE-06")]
    public async Task SAFE_06_DefaultTransport_BoundsItsConnections() {
#if NETFRAMEWORK
        // The host sets its own limit, which the library leaves alone. An untouched loopback ServicePoint is no baseline:
        // its limit is a guess (unlimited) until the first connection. The System.Net.Http 4.2.0.0 that the SDK copies beside
        // apps for net461 to net471 (not from the GAC) writes its own limit, ServicePointManager.DefaultConnectionLimit, on every
        // request of any HttpClientHandler; the one in the GAC (net472 and later) writes only a MaxConnectionsPerServer that was set.
        var expected = typeof(HttpClientHandler).Assembly.GlobalAssemblyCache ? 37 : ServicePointManager.DefaultConnectionLimit;
        using (var server = new TestServer()) {
            var servicePoint = ServicePointManager.FindServicePoint(server.Root);
            servicePoint.ConnectionLimit = 37;
            await ManyCallsAsync(server, null);
            Assert.AreEqual(expected, servicePoint.ConnectionLimit);
            Assert.IsLessThanOrEqualTo(expected, server.MaxOpen);
        }
#else
        using (var server = new TestServer()) {
            await ManyCallsAsync(server, null);
            Assert.IsLessThanOrEqualTo(20, server.MaxOpen);
            Assert.IsGreaterThan(1, server.MaxOpen);
        }
#endif
        FakturoidDefaultTransport.ResetForTests();
        using (var server = new TestServer()) {
            await ManyCallsAsync(server, 4);
            Assert.IsLessThanOrEqualTo(4, server.MaxOpen);
        }
    }

    [TestMethod]
    [TestCategory("SAFE-07")]
    public async Task SAFE_07_Requests_AreHttp11_AndAHostVersionChangeStillWorks() {
        var handler = new FakeHandler();
        using (var context = new FakturoidContext(handler, TestOptions.Fake())) {
            await context.GetAccountInfoAsync().Within();
        }
        Assert.IsTrue(handler.Requests.All(r => r.Version == new Version(1, 1)));

        // A host handler that sets HTTP/2: the 401 resend and the 429 retry of a POST still work.
        var inner = new FakeHandler();
        var refused = 0;
        var limited = 0;
        inner.Script = (r, ct) => Task.FromResult<HttpResponseMessage>(
            r.IsToken ? null
            : r.Method == "GET" && Interlocked.Exchange(ref refused, 1) == 0 ? FakeHandler.Json(401)
            : r.Method == "POST" && Interlocked.Exchange(ref limited, 1) == 0 ? FakeHandler.Json(429)
            : r.Method == "POST" ? FakeHandler.Json(201, "{\"id\":5}")
            : null);
        using var client = new HttpClient(new MarkerHandler(r => r.Version = new Version(2, 0)) { InnerHandler = inner });
        using var versioned = new FakturoidContext(client, TestOptions.Fake());
        await versioned.GetAccountInfoAsync().Within();
        Assert.AreEqual(5, await versioned.Subjects.CreateAsync(new FakturoidSubject { Name = "A" }).Within());
        Assert.AreEqual("token api token api api api", inner.Kinds);
        Assert.IsTrue(inner.Requests.All(r => r.Version == new Version(2, 0)));
    }

#if NET
    [TestMethod]
    [TestCategory("SAFE-08")]
    public async Task SAFE_08_DefaultTransport_UsesTheHostProxy_ForTokenAndApiRequests() {
        var proxy = HttpClient.DefaultProxy;
        var before = Guard.Proxy.Connects.Length;
        var cache = new RecordingCache();
        using var context = new FakturoidContext(TestOptions.Fake(o => {
            o.BaseAddress = new Uri("https://127.0.0.1:9/api/v3/");
            o.MaxRetries = 0;
            o.AccessTokenCache = cache;
        }));

        // No token yet: the token request goes to the proxy.
        Assert.IsInstanceOfType<HttpRequestException>(await Wait.Catch(() => context.GetAccountInfoAsync().Within()));
        Assert.AreEqual(0, cache.Sets);

        // A token in the cache: the API request goes to the proxy.
        cache.Fallback = new FakturoidCachedAccessToken { AccessToken = "tok-seeded", TokenType = "Bearer", ExpiresAt = DateTimeOffset.UtcNow.AddHours(1) };
        Assert.IsInstanceOfType<HttpRequestException>(await Wait.Catch(() => context.GetAccountInfoAsync().Within()));

        CollectionAssert.AreEqual(new[] { "127.0.0.1:9", "127.0.0.1:9" }, Guard.Proxy.Connects.Skip(before).ToArray());
        Assert.AreSame(proxy, HttpClient.DefaultProxy);
    }
#endif

    [TestMethod]
    [TestCategory("API-01")]
    public async Task API_01_UserAgent_IsRequiredAndChecked() {
        var invalid = new[] { null, "", "   ", "MyApp", "(admin@example.com)", "MyApp ()", "MyApp (x)", "MyApp (contact)", "MyApp (a@b)", "MyApp (@example.com)", "MyApp (a@b@example.com)", "MyApp (admin@example.)", "Aplikace Žluť (admin@example.com)", "MyApp (admin@example.com)\r\nX-Other: 1", "MyApp (admin@example.com)\n" };
        foreach (var agent in invalid) {
            var options = TestOptions.Fake(o => o.UserAgent = agent);
            Assert.IsInstanceOfType<ArgumentException>(Wait.Catch(() => new FakturoidContext(new FakeHandler(), options)), agent);
            Assert.IsInstanceOfType<ArgumentException>(await Wait.Catch(() => FakturoidContext.GetCurrentUserAsync(options, new HttpClient(new FakeHandler()))), agent);
            Assert.IsInstanceOfType<ArgumentException>(await Wait.Catch(() => FakturoidContext.ExchangeAuthorizationCodeAsync(options, "code", "https://example.invalid/callback", new HttpClient(new FakeHandler()))), agent);
        }
    }

    [TestMethod]
    [TestCategory("API-01")]
    public async Task API_01_UserAgent_OnEveryRequest() {
        // A token request, a 429 retry, a 401 resend: every request has exactly the configured value.
        var responses = new Queue<int>(new[] { 429, 401, 200 });
        var handler = new FakeHandler();
        handler.Script = (r, ct) => {
            lock (responses) return Task.FromResult<HttpResponseMessage>(r.IsToken || responses.Count == 0 ? null : FakeHandler.Json(responses.Dequeue()));
        };
        using (var context = new FakturoidContext(handler, TestOptions.Fake())) {
            await context.GetAccountInfoAsync().Within();
        }
        Assert.AreEqual("token api api token api", handler.Kinds);
        Assert.IsTrue(handler.Requests.All(r => r.UserAgent == TestOptions.Agent));

        // On the wire, through the default transport.
        using var server = new TestServer();
        using (var context = new FakturoidContext(TestOptions.For(server))) {
            await context.GetAccountInfoAsync().Within();
        }
        Assert.HasCount(2, server.Requests);
        Assert.IsTrue(server.Requests.All(r => r.Header("User-Agent") == TestOptions.Agent));
    }

    [TestMethod]
    [TestCategory("API-02")]
    public async Task API_02_BaseAddress_HttpsOnly() {
        Assert.AreEqual(new Uri("https://app.fakturoid.cz/api/v3/"), new FakturoidContextOptions().BaseAddress);
        foreach (var address in new[] { "http://app.fakturoid.cz/api/v3", "https://user:secret@fakturoid.invalid/api/v3/", "http://example.invalid/", "http://localhost:5000/" }) {
            var options = TestOptions.Fake(o => {
                o.BaseAddress = new Uri(address);
                o.AllowInsecureBaseAddress = address.StartsWith("http://", StringComparison.Ordinal) && !address.Contains("fakturoid");
            });
            Assert.IsInstanceOfType<ArgumentException>(Wait.Catch(() => new FakturoidContext(new FakeHandler(), options)), address);
        }

        // http on a loopback address is refused without the seam of the tests.
        foreach (var address in new[] { "http://127.0.0.1:5000/api/v3/", "http://[::1]:5000/api/v3/" }) {
            Assert.IsInstanceOfType<ArgumentException>(Wait.Catch(() => new FakturoidContext(new FakeHandler(), TestOptions.Fake(o => o.BaseAddress = new Uri(address)))), address);
        }

        // Without the trailing slash the last segment stays.
        var handler = new FakeHandler();
        using (var context = new FakturoidContext(handler, TestOptions.Fake(o => o.BaseAddress = new Uri("https://fakturoid.invalid/api/v3")))) {
            await context.GetAccountInfoAsync().Within();
            await context.Users.SelectCurrentAsync().Within();
        }
        CollectionAssert.AreEqual(new[] {
            "https://fakturoid.invalid/api/v3/oauth/token",
            "https://fakturoid.invalid/api/v3/accounts/acc/account.json",
            "https://fakturoid.invalid/api/v3/user.json",
        }, handler.Requests.Select(r => r.Uri.AbsoluteUri).ToArray());
    }

    [TestMethod]
    [TestCategory("API-02")]
    public async Task API_02_RequestUriOutsideTheBase_IsRefusedBeforeAnyRequest() {
        var handler = new FakeHandler();
        var cache = new RecordingCache();
        using var context = new FakturoidContext(handler, TestOptions.Fake(o => o.AccessTokenCache = cache));
        var proxy = new AnyUriProxy(context);
        var outside = new[] {
            "http://fakturoid.invalid/api/v3/accounts/acc/account.json",
            "https://other.invalid/api/v3/accounts/acc/account.json",
            "//other.invalid/api/v3/account.json",
            "../../../x.json",
            "https://fakturoid.invalid/api/v3-other/x.json",
            "https://user@fakturoid.invalid/api/v3/accounts/acc/account.json",
        };
        foreach (var uri in outside) {
            Assert.IsInstanceOfType<ArgumentException>(await Wait.Catch(() => proxy.GetAsync(uri)), uri);
        }
        Assert.IsEmpty(handler.Requests);
        Assert.IsEmpty(cache.Calls);

        // Under the base, also with dot segments that stay inside it.
        await proxy.GetAsync("../../user.json").Within();
        Assert.IsTrue(handler.Requests.All(r => r.Uri.Scheme == "https"));
    }

    [TestMethod]
    [TestCategory("API-02")]
    public async Task API_02_Redirect_IsNotFollowed() {
        using var target = new TestServer();
        using var server = new TestServer();
        server.Script = r => r.IsToken ? null : new TestReply { Status = HttpStatusCode.Found }.With("Location", target.BaseAddress.AbsoluteUri + "accounts/acc/account.json");
        using var context = new FakturoidContext(TestOptions.For(server));

        var ex = await Wait.Catch(() => context.GetAccountInfoAsync().Within());
        Assert.IsInstanceOfType<FakturoidException>(ex);
        Assert.AreEqual(HttpStatusCode.Found, ((FakturoidException)ex).StatusCode);
        Assert.IsEmpty(target.Requests);
    }

    private static async Task ManyCallsAsync(TestServer server, int? maxConnections) {
        server.Script = r => r.IsToken ? null : new TestReply { BeforeHeaders = () => Wait.Pause(20) };
        using var context = new FakturoidContext(TestOptions.For(server, o => o.MaxConnectionsPerServer = maxConnections));
        await context.GetAccessTokenAsync().AsTask().Within();
        await Task.WhenAll(Enumerable.Range(0, 500).Select(i => context.Pipeline.SendAsync(HttpMethod.Get, "held.json", null, default))).Within(60000);
    }

    // Every static setting of ServicePointManager. It is obsolete on modern .NET, where HttpClient ignores it; the snapshot still catches a write by the netstandard2.0 assembly.
#pragma warning disable SYSLIB0014
    private static object[] ServicePointSettings() => typeof(ServicePointManager).GetProperties(BindingFlags.Public | BindingFlags.Static)
        .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
        .OrderBy(p => p.Name, StringComparer.Ordinal)
        .Select(p => {
            try {
                return p.Name + "=" + p.GetValue(null);
            } catch (TargetInvocationException ex) {
                return p.Name + "!" + ex.InnerException.GetType().Name;
            }
        })
        .ToArray();
#pragma warning restore SYSLIB0014

    /// <summary>
    /// A derived proxy that passes any URI, as a third-party proxy could.
    /// </summary>
    private sealed class AnyUriProxy : Proxies.FakturoidEntityProxy {
        internal AnyUriProxy(FakturoidContext context) : base(context) { }

        internal Task<FakturoidSubject> GetAsync(string uri) => this.GetSingleEntityAsync<FakturoidSubject>(uri);
    }

    [TestMethod]
    [TestCategory("SAFE-01")]
    public async Task SAFE_01_ChangingTheOptionsAfterwards_ChangesNothing() {
        var cache = new RecordingCache();
        var options = TestOptions.Fake(o => {
            o.RefreshToken = "refresh-original";
            o.AccessTokenCache = cache;
        });
        var clientId = options.ClientId;
        var served = 0;
        var handler = new FakeHandler {
            Script = async (r, ct) => {
                if (r.IsToken) return null;
                await Task.Delay(50, ct).ConfigureAwait(false);
                return Interlocked.Increment(ref served) == 1 ? FakeHandler.Json(503) : null;
            },
        };
        using var context = new FakturoidContext(handler, options);

        // Every setting of the caller's object changes; the context keeps what it was given.
        options.AccountName = "changed";
        options.ClientId = "changed-id";
        options.ClientSecret = "changed-secret";
        options.ClientSecretProvider = () => "changed-provider";
        options.RefreshToken = "refresh-changed";
        options.UserAgent = "Changed (changed@example.com)";
        options.AccessTokenCache = new RecordingCache();
        options.BaseAddress = new Uri("https://changed.invalid/api/v3/");
        options.AttemptTimeout = TimeSpan.FromMilliseconds(1);
        options.OperationTimeout = TimeSpan.FromMilliseconds(1);
        options.MaxRetries = 0;
        options.AllowWriteRetries = true;
        options.RetryBaseDelay = TimeSpan.FromDays(1);
        options.MaxRetryDelay = TimeSpan.Zero;
        options.ConnectionLifetime = TimeSpan.FromSeconds(1);
        options.MaxConnectionsPerServer = 1;

        Assert.AreEqual("acc", context.AccountName);
        Assert.AreEqual(clientId, context.ClientId);
        Assert.AreEqual(TestOptions.Agent, context.UserAgent);
        await context.GetAccountInfoAsync().Within();

        Assert.AreEqual("token api api", handler.Kinds); // the original MaxRetries (3) and timeouts: the 503 was retried
        var token = handler.Requests[0];
        Assert.AreEqual(new Uri(TestOptions.FakeBase, "oauth/token"), token.Uri);
        Assert.AreEqual("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(clientId + ":" + TestOptions.Secret)), token.Authorization);
        StringAssert.Contains(token.Body, "refresh-original");
        Assert.IsTrue(handler.Requests.All(r => r.UserAgent == TestOptions.Agent));
        Assert.AreEqual(new Uri(TestOptions.FakeBase, "accounts/acc/account.json"), handler.Requests[1].Uri);
        Assert.AreEqual("Bearer " + handler.LastToken, handler.Requests[2].Authorization);
        Assert.AreEqual(1, cache.Sets);
    }

    [TestMethod]
    [TestCategory("SAFE-05")]
    public async Task SAFE_05_Requests_SetNoExpectContinue() {
        var handler = new FakeHandler();
        using var context = new FakturoidContext(handler, TestOptions.Fake());
        await context.GetAccountInfoAsync().Within();
        await context.Pipeline.SendAsync(HttpMethod.Post, "subjects.json", "{}", default).Within();
        await context.Pipeline.SendAsync(new HttpMethod("PATCH"), "subjects/1.json", "{}", default).Within();
        Assert.HasCount(4, handler.Requests);
        Assert.IsTrue(handler.Requests.All(r => r.ExpectContinue == null), "A request sets Expect: 100-continue.");
    }

}
