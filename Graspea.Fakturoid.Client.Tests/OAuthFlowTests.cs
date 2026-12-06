namespace Graspea.Fakturoid.Client.Tests;

/// <summary>
/// AUTH-06 and AUTH-07: an explicit OAuth flow is checked before any request, and a refresh token is revoked without a context.
/// </summary>
[TestClass]
public sealed class OAuthFlowTests : TestBase {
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

    // The entry points that need a refresh token or none for the flow: the four constructors and the current user.
    private static (string Name, Func<FakturoidContextOptions, Task> Call)[] ContextEntryPoints(FakeHandler handler) => new (string, Func<FakturoidContextOptions, Task>)[] {
        ("constructor", o => { using var c = new FakturoidContext(o); return Task.CompletedTask; }),
        ("constructor with client", o => { using var c = new FakturoidContext(new HttpClient(handler), o); return Task.CompletedTask; }),
        ("constructor with handler", o => { using var c = new FakturoidContext(handler, o); return Task.CompletedTask; }),
        ("constructor with factory", o => { using var c = new FakturoidContext(() => new HttpClient(handler), o); return Task.CompletedTask; }),
        ("current user", o => FakturoidContext.GetCurrentUserAsync(o, new HttpClient(handler))),
    };

    [TestMethod]
    [TestCategory("AUTH-06")]
    public async Task AUTH_06_Automatic_IsUnchanged() {
        Assert.AreEqual(FakturoidOAuthFlow.Automatic, new FakturoidContextOptions().OAuthFlow);

        // No refresh token: client credentials; a refresh token: the refresh grant; a white-space one still sends the refresh grant, as in 3.4.
        var handler = new FakeHandler();
        using var client = new HttpClient(handler);
        foreach (var refresh in new string[] { null, "", Refresh, "  " }) {
            var options = TestOptions.Fake(o => o.RefreshToken = refresh);
            using var context = new FakturoidContext(client, options);
            await context.GetAccountInfoAsync().Within();
            var token = handler.Requests.Last(r => r.IsToken && r.ClientId == options.ClientId);
            StringAssert.Contains(token.Body, string.IsNullOrEmpty(refresh) ? "client_credentials" : "refresh_token");
        }
    }

    [TestMethod]
    [TestCategory("AUTH-06")]
    public async Task AUTH_06_AuthorizationCode_RequiresRefreshToken() {
        var handler = new FakeHandler();
        foreach (var refresh in new string[] { null, "", "  " }) {
            foreach (var (name, call) in ContextEntryPoints(handler)) {
                var ex = await Wait.Catch(() => call(AuthorizationCode(refresh))).Within();
                Assert.IsInstanceOfType<ArgumentException>(ex, name);
                Assert.AreEqual("RefreshToken", ((ArgumentException)ex).ParamName, name);
            }
        }
        Assert.IsEmpty(handler.Requests);
    }

    [TestMethod]
    [TestCategory("AUTH-06")]
    public async Task AUTH_06_AuthorizationCode_UsesTheRefreshGrant_AndTheKeyOfAutomatic() {
        var handler = new FakeHandler();
        using var client = new HttpClient(handler);
        var automatic = TestOptions.Fake(o => o.RefreshToken = Refresh);
        var explicitFlow = AuthorizationCode(Refresh, o => o.ClientId = automatic.ClientId);
        using (var context = new FakturoidContext(client, automatic)) await context.GetAccountInfoAsync().Within();
        using (var context = new FakturoidContext(client, explicitFlow)) await context.GetAccountInfoAsync().Within();

        // One token request: both contexts resolve to the same flow, so they share the token.
        Assert.AreEqual(1, handler.TokenRequests);
        StringAssert.Contains(handler.Requests.First(r => r.IsToken).Body, "refresh_token");
    }

    [TestMethod]
    [TestCategory("AUTH-06")]
    public async Task AUTH_06_ClientCredentials_ForbidsRefreshToken() {
        var handler = new FakeHandler();
        foreach (var refresh in new[] { Refresh, "  " }) {
            foreach (var (name, call) in ContextEntryPoints(handler)) {
                var ex = await Wait.Catch(() => call(ClientCredentials(refresh))).Within();
                Assert.IsInstanceOfType<ArgumentException>(ex, name);
                Assert.AreEqual("RefreshToken", ((ArgumentException)ex).ParamName, name);
                Assert.IsFalse(ex.Message.Contains(Refresh), "The message holds the value.");
            }
        }
        Assert.IsEmpty(handler.Requests);

        // Without a refresh token (null or empty) it sends the client credentials grant.
        using var client = new HttpClient(handler);
        foreach (var refresh in new string[] { null, "" }) {
            using var context = new FakturoidContext(client, ClientCredentials(refresh));
            await context.GetAccountInfoAsync().Within();
        }
        Assert.IsTrue(handler.Requests.Where(r => r.IsToken).All(r => r.Body.Contains("client_credentials")));
        await FakturoidContext.GetCurrentUserAsync(ClientCredentials(null), client).Within();
    }

    [TestMethod]
    [TestCategory("AUTH-06")]
    public async Task AUTH_06_UndefinedValue_IsRejectedEverywhere() {
        var handler = new FakeHandler();
        var undefined = (FakturoidOAuthFlow)7;
        Action<FakturoidContextOptions> set = o => {
            o.OAuthFlow = undefined;
            o.RefreshToken = Refresh;
        };
        foreach (var (name, call) in ContextEntryPoints(handler)) {
            var ex = await Wait.Catch(() => call(TestOptions.Fake(set))).Within();
            Assert.IsInstanceOfType<ArgumentException>(ex, name);
            Assert.AreEqual("OAuthFlow", ((ArgumentException)ex).ParamName, name);
        }
        var exchange = await Wait.Catch(() => FakturoidContext.ExchangeAuthorizationCodeAsync(TestOptions.Fake(set), "code", "https://example.invalid/callback", new HttpClient(handler))).Within();
        Assert.IsInstanceOfType<ArgumentException>(exchange);
        Assert.AreEqual("OAuthFlow", ((ArgumentException)exchange).ParamName);
        Assert.IsEmpty(handler.Requests);
    }

    [TestMethod]
    [TestCategory("AUTH-06")]
    public async Task AUTH_06_Exchange_FlowRules() {
        var handler = new FakeHandler();
        using var client = new HttpClient(handler);

        // Client credentials have no code to exchange.
        var ex = await Wait.Catch(() => FakturoidContext.ExchangeAuthorizationCodeAsync(ClientCredentials(null), "code-1", "https://example.invalid/callback", client)).Within();
        Assert.IsInstanceOfType<ArgumentException>(ex);
        Assert.AreEqual("OAuthFlow", ((ArgumentException)ex).ParamName);
        Assert.IsEmpty(handler.Requests);

        // The exchange obtains the refresh token, so it needs none; a refresh token in the options is ignored, as before.
        foreach (var options in new[] { AuthorizationCode(null), AuthorizationCode(Refresh), TestOptions.Fake(), TestOptions.Fake(o => o.RefreshToken = Refresh) }) {
            await FakturoidContext.ExchangeAuthorizationCodeAsync(options, "code-1", "https://example.invalid/callback", client).Within();
        }
        Assert.AreEqual(4, handler.TokenRequests);
        Assert.IsTrue(handler.Requests.All(r => r.Body.Contains("authorization_code") && !r.Body.Contains(Refresh)));
    }

    [TestMethod]
    [TestCategory("SAFE-01")]
    public async Task SAFE_01_Context_CopiesTheFlow() {
        var handler = new FakeHandler();
        var options = AuthorizationCode(Refresh);
        using var context = new FakturoidContext(handler, options);

        // A change after the context was created has no effect on it.
        options.OAuthFlow = FakturoidOAuthFlow.ClientCredentials;
        options.RefreshToken = null;
        await context.GetAccountInfoAsync().Within();
        StringAssert.Contains(handler.Requests.First(r => r.IsToken).Body, "refresh_token");
    }

    [TestMethod]
    [TestCategory("AUTH-06")]
    public void AUTH_06_InstanceRevoke_WithoutRefreshToken_IsInvalidOperation() {
        using var context = new FakturoidContext(new FakeHandler(), ClientCredentials(null));
        Assert.IsInstanceOfType<InvalidOperationException>(Wait.Catch(() => context.RevokeRefreshTokenAsync().GetAwaiter().GetResult()));
    }
}
