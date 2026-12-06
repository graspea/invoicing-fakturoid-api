# Graspea.Fakturoid.Client

[![NuGet](https://img.shields.io/nuget/v/Graspea.Fakturoid.Client?label=nuget)](https://www.nuget.org/packages/Graspea.Fakturoid.Client)
[![CI](https://img.shields.io/github/actions/workflow/status/graspea/invoicing-fakturoid-api/ci.yml?branch=master&label=ci)](https://github.com/graspea/invoicing-fakturoid-api/actions/workflows/ci.yml)

Unofficial .NET client for the API v3 of [Fakturoid](https://www.fakturoid.cz), the Czech online invoicing and accounting service. It targets .NET 10 and .NET Standard 2.0, so it runs on current .NET and on .NET Framework 4.6.2 and later; its only dependency is System.Text.Json (on .NET 10 none, as it is part of the runtime), an optional add-on package adds [OpenTelemetry traces and metrics](#opentelemetry), and every call is asynchronous and cancellable. This project has no official relation to Fakturoid or its owner, and the original author of the library is not involved in this fork.

It is a fork of [Fakturoid-API](https://github.com/ridercz/Fakturoid-API) (the `Altairis.Fakturoid.Client` package) by [Michal A. Valášek](https://github.com/ridercz) of Altairis, maintained by GRASPEA s.r.o. under a new package id. Since 3.4.0 the namespaces and the assembly are named `Graspea.Fakturoid.Client`, like the package; see the migration sections below.

## Install

```shell
dotnet add package Graspea.Fakturoid.Client
```

The types live in `Graspea.Fakturoid.Client` (the context and the exceptions), `Graspea.Fakturoid.Client.Models` (the models) and `Graspea.Fakturoid.Client.Proxies` (the resource proxies and the filter enums). The package can sit next to the original `Altairis.Fakturoid.Client` package in one project, because the namespaces and the assemblies differ.

## Quick start

You need the account name (the slug in `https://app.fakturoid.cz/<slug>/...`) and the Client ID and Client Secret from Settings → User account in Fakturoid. Fakturoid also requires every request to carry a `User-Agent` with your application name and a technical contact, `YourAppName (admin@example.com)`, and rejects requests without it. The library has no default: `UserAgent` is required, in printable ASCII and of the form `name (contact e-mail)`, and the constructor throws `ArgumentException` without it.

```csharp
using Graspea.Fakturoid.Client;
using Graspea.Fakturoid.Client.Models;

var context = new FakturoidContext(new FakturoidContextOptions {
	AccountName = "your-account",
	ClientId = "your-client-id",
	ClientSecret = "your-client-secret",
	UserAgent = "YourAppName (admin@example.com)",
});

var account = await context.GetAccountInfoAsync();
Console.WriteLine($"Connected to {account.Name}");

foreach (FakturoidSubject subject in await context.Subjects.SelectAsync(page: 1)) {
	Console.WriteLine($"{subject.Id}: {subject.Name}");
}
```

The context copies the options, so changing the object later has no effect on it. It gets an OAuth access token on the first call and a new one five minutes before it expires (see Sharing access tokens). Every asynchronous method also takes a `CancellationToken` as its last parameter (see Cancellation and timeouts). Each resource has a proxy on the context (`context.Subjects`, `context.Invoices`, ...); see the list of supported endpoints below. The other examples in this README assume the two `using` directives and the `context` of this one, in a current .NET project (implicit usings, top-level `await`).

## Authentication

Fakturoid has two OAuth 2 flows, and the library supports both. The flow is chosen by the options (see Choosing the flow); the library gets the access tokens, renews them and shares them between contexts (see Sharing access tokens). Fakturoid's own description is in its [authorization documentation](https://www.fakturoid.cz/api/v3/authorization).

### Choosing the flow

| | Client credentials | Authorization code |
|---|---|---|
| For | Scripts and your own service that works with just your Fakturoid account | An app that users connect their own Fakturoid accounts to |
| Client ID and Client Secret from | Settings → User account | The integration, under Settings → Connect other apps → OAuth 2 for app developers |
| Refresh token | None. Fakturoid has no refresh endpoint for this flow; the library requests a new access token. | Required: the exchange of the authorization code returns it |

By default the options decide: a `RefreshToken` selects the authorization code flow, none (null or empty) the client credentials flow. That is the behaviour of earlier versions, and a forgotten refresh token then silently changes the flow. Set `OAuthFlow` to have the settings checked before any request:

```csharp
// Your own account: a refresh token in these options is an error (ArgumentException).
var own = new FakturoidContextOptions {
	OAuthFlow = FakturoidOAuthFlow.ClientCredentials,
	AccountName = "example-account",
	ClientId = "example-client-id",
	ClientSecret = "example-client-secret",
	UserAgent = "ExampleApp (dev@example.com)",
};

// A connected user: no refresh token is an error, so a lost token never turns into a client credentials call.
var connected = new FakturoidContextOptions {
	OAuthFlow = FakturoidOAuthFlow.AuthorizationCode,
	AccountName = "example-account",
	ClientId = "example-client-id",
	ClientSecret = "example-client-secret",
	RefreshToken = "example-refresh-token",
	UserAgent = "ExampleApp (dev@example.com)",
};
```

| `OAuthFlow` | Contexts, `GetCurrentUserAsync` | `ExchangeAuthorizationCodeAsync` | Static `RevokeRefreshTokenAsync` |
|---|---|---|---|
| `Automatic` (default) | As in earlier versions | As in earlier versions | A refresh token is required |
| `ClientCredentials` | A refresh token throws `ArgumentException` | `ArgumentException` | `ArgumentException` |
| `AuthorizationCode` | No refresh token throws `ArgumentException` | A refresh token is not needed: the exchange obtains it | A refresh token is required |

The message of the exception names the setting and never holds its value. The library names the flow in three places in three ways: the option (`ClientCredentials`, `AuthorizationCode`), the grant type of the token request that the observer sees (`client_credentials`, `refresh_token`) and the `flow` of the event source (`cc`, `rt`). A context in the authorization code flow reports the grant `refresh_token`, because that is the request it sends.

### Client credentials

Use it for your own account: scripts and your own services. Set the Client ID and Client Secret from Settings → User account in the options, as in the quick start. Fakturoid says the flow suits "scripts without server component" and "your own service to access just your Fakturoid account"; for multi-tenant applications it "is not recommended and can lead to removal of access to your integration". Several credentials can be generated in one account. Whether Fakturoid accepts the Client ID and Client Secret of an integration with this flow is not documented, so use the credentials from the user settings.

### Registering an integration

Create the integration under Settings → Connect other apps → OAuth 2 for app developers. It has its own Client ID and Client Secret, and you register your redirect URI there.

* Fakturoid recommends at least two integrations, one for testing and one for production.
* `redirect_uri` must match the integration's "URL for redirect". It is required on the authorization URL and on the code exchange.
* Fakturoid does not permit `localhost` as the redirect URL; point a custom domain to localhost in your hosts file.
* `state` is optional and Fakturoid returns it on the callback, "for user identification and CSRF prevention". The authorization request has no scope parameter. `state` travels in the URL, so use an unguessable value that is bound to the session and holds no personal data.
* The code expires after 5 minutes. Exchange it within 5 minutes, otherwise the user has to allow access again.

### Authorization code flow

Use it when users connect their own Fakturoid accounts to your app.

```csharp
const string clientId = "your-client-id";
const string clientSecret = "your-client-secret";
const string userAgent = "YourAppName (admin@example.com)";
const string redirectUri = "https://example.com/fakturoid/callback";

// The settings of one connection. The static methods ignore the account name.
FakturoidContextOptions Options(string? accountName = null, string? refreshToken = null) => new() {
	OAuthFlow = FakturoidOAuthFlow.AuthorizationCode, // the exchange needs no refresh token; the other calls require it
	AccountName = accountName,
	ClientId = clientId,
	ClientSecret = clientSecret,
	RefreshToken = refreshToken,
	UserAgent = userAgent,
};

// 1. Send the user to this URL. Keep `state` (for example in the session) to compare it on the callback.
string GetLoginUrl(string state) => FakturoidContext.GetAuthorizationUrl(clientId, redirectUri, state);

// 2. On the redirect URI, after checking `state`, exchange the code within 5 minutes.
async Task<string> ExchangeCodeAsync(string code) {
	FakturoidAccessToken token = await FakturoidContext.ExchangeAuthorizationCodeAsync(Options(), code, redirectUri);
	return token.RefreshToken; // store it securely
}

// 3. Work with the account: the context gets access tokens from the refresh token.
FakturoidContext Connect(string accountName, string refreshToken) => new FakturoidContext(Options(accountName, refreshToken));
```

`GetAuthorizationUrl` builds the address from `FakturoidContext.AUTHORIZATION_URL`; the token and revoke endpoints are `FakturoidContext.ACCESS_TOKEN_URL` and `FakturoidContext.REVOKE_TOKEN_URL`. `ExchangeAuthorizationCodeAsync` and `GetCurrentUserAsync` are static, so they take the options (and optionally an `HttpClient`) themselves. A changed refresh token needs a new context; a rotated Client Secret does not, when you set `ClientSecretProvider` instead of `ClientSecret`: the library calls it before every request.

### Tokens and lifetimes

The access token is valid for 2 hours, and refreshing it needs no new consent. The refresh token has no expiry date and can be deleted through revoke. The library renews the access token five minutes before it expires. `GetAccessTokenAsync()` returns the current access token, its expiry and its type, renewing it first when it expires within five minutes, if you need to call an endpoint yourself.

### Secrets on the wire

A token request carries the `code` or the `refresh_token` in its body and `Authorization: Basic base64(client_id:client_secret)`. The revoke request carries the refresh token as `token`. The library sends them only in the JSON body and the Authorization header, over https to `BaseAddress`, never in a URL, and they never appear in its events, observer payloads or telemetry. Do not log the bodies of `POST oauth/token` and `POST oauth/revoke`, and redact the `Authorization` header in your own logs.

The raw answer of an OAuth endpoint can repeat what the library sent. So for an error answer of the token request (client credentials and refresh token), the authorization-code exchange and the revoke call, `ResponseBody` is null and `Errors` is empty. `ErrorCode` is kept when it has 1 to 64 letters, digits, underscores, dots or hyphens and holds none of the secrets the library sent, otherwise it is null. `ErrorDescription` has every occurrence of those secrets replaced with `***`, and the whole value is `***` if a secret is still found after percent-decoding. A header value that holds a secret is replaced whole with `***`, and a header whose name holds one is left out. `Message` is the status followed by the masked `ErrorDescription`. The secrets are the Client Secret, the refresh token, the authorization code and the base64 value of the Basic header; they are looked for as they are and percent-decoded, nothing else (no JSON, no double encoding). Errors of the other endpoints are not changed.

### Users and accounts

After the code exchange the account slug is not known yet. `FakturoidContext.GetCurrentUserAsync` returns the user and the accounts they can access, and needs no account name; `user.DefaultAccount` is the slug of the user's default account and may be null; choose from `user.Accounts` then. It returns the user that Fakturoid answers for the access token of the options; each API request then names the account by its slug. With merged logins, use the slug of the account the request concerns (see Fakturoid's [advice on merged logins](https://www.fakturoid.cz/podpora/automatizace/api#pozor-na-slouceni-prihlaseni) and its [current user endpoint](https://www.fakturoid.cz/api/v3/users#current-user)). Fakturoid does not document an account choice on its consent page. `Connect` and `Options` are the functions above and `refreshToken` the value that `ExchangeCodeAsync` returned.

```csharp
// The accounts the user can access; no account name is needed.
var user = await FakturoidContext.GetCurrentUserAsync(Options(refreshToken: refreshToken));
foreach (var userAccount in user.Accounts) {
	Console.WriteLine($"{userAccount.Slug}: {userAccount.Name}");
}

// Work with the chosen account.
var userContext = Connect(user.Accounts[0].Slug, refreshToken);
```

`FakturoidUser` and `FakturoidUserAccount` have `Permission` (a string) and `AllowedScope` (a list of strings). `FakturoidAllowedScopes` has the values Fakturoid's [documentation of the user attributes](https://www.fakturoid.cz/api/v3/users#attributes) lists (`reports`, `expenses`, `invoices`), and `FakturoidUserPermissions` the two that appear in its [examples](https://www.fakturoid.cz/api/v3/users#users-index) (`owner`, `read`). The constants are not exhaustive: Fakturoid's [user settings](https://www.fakturoid.cz/podpora/nastaveni/uzivatele-a-opravneni) have four permission levels, and its documentation does not give the API values of the others or say how permission and scope restrict API calls. Compare ordinally and handle a value that is not listed.

```csharp
var current = await FakturoidContext.GetCurrentUserAsync(Options(refreshToken: refreshToken));
foreach (var userAccount in current.Accounts) {
	string description = userAccount.Permission == FakturoidUserPermissions.Owner ? "owner"
		: userAccount.Permission == FakturoidUserPermissions.Read ? "read"
		: "another value: " + userAccount.Permission;
	bool listsInvoices = userAccount.AllowedScope?.Contains(FakturoidAllowedScopes.Invoices) == true;
	Console.WriteLine($"{userAccount.Slug}: {description}; scope lists invoices: {listsInvoices}");
}
```

### Disconnecting and webhooks

```csharp
// Disconnect with a context: the refresh token of its options.
await userContext.RevokeRefreshTokenAsync();

// Or without a context and without an account name, when the application holds only the stored refresh token.
await FakturoidContext.RevokeRefreshTokenAsync(Options(refreshToken: refreshToken));
```

Fakturoid documents: "Revoking deletes both access and refresh tokens (the user will need to allow integration access again if needed)." The library forgets the access token of these credentials as well, in the process and in your `AccessTokenCache`, for every context with these credentials, whatever its account name. The instance method throws `InvalidOperationException` on a context without a refresh token; the static one throws `ArgumentException` for options without one, and for `OAuthFlow.ClientCredentials`. Fakturoid does not document the errors of the revoke endpoint, so a rejected revoke is a plain `FakturoidException`, also when the answer says `invalid_grant`. A refresh in flight during a revoke may store a token after it; the next HTTP 401 drops it.

Fakturoid's webhook events include no event for a revoked or removed connection. Fakturoid's webhook documentation says: "When an OAuth integration or client credentials are revoked, all associated webhooks are automatically deleted." Webhook management in the authorization code flow needs Fakturoid's prior authorization, otherwise it answers 403, and webhooks are only available in paid plans. See the Fakturoid [webhook documentation](https://www.fakturoid.cz/api/v3/webhooks).

### When the token endpoint answers invalid_grant

When the token endpoint answers `invalid_grant`, the calls of the context throw `FakturoidInvalidGrantException`, a subclass of `FakturoidException`, and `ExchangeAuthorizationCodeAsync` and `GetCurrentUserAsync` throw it too. The library does not retry it. After a revoke Fakturoid documents that the user will need to allow integration access again; it does not document which situations produce `invalid_grant` or `invalid_client`.

```csharp
try {
	await userContext.Invoices.SelectAsync(page: 1);
} catch (FakturoidInvalidGrantException) {
	// The token endpoint answered invalid_grant; the library does not retry it.
} catch (FakturoidException ex) when (ex.ErrorCode == "invalid_client") {
	// The token endpoint answered invalid_client; Fakturoid does not document its token errors.
}
```

When the API answers HTTP 401, the context drops that token and requests a new one once; if the token endpoint then answers `invalid_grant`, the call ends with `FakturoidInvalidGrantException`.

### If Fakturoid returns a new refresh token

Fakturoid's documented refresh response contains `access_token`, `token_type` and `expires_in`, but no refresh token, and its documentation does not describe rotation. The library keeps what is documented. As a safeguard, `OnRefreshTokenRotated` receives a refresh token that an answer to a refresh does carry when it is not blank and differs from the one sent. Without the function nothing changes: the returned value is not used.

```csharp
// Your own storage: replace the stored refresh token of a connection, but only while it still is `previous`.
Task ReplaceStoredRefreshTokenAsync(string previous, string next, CancellationToken cancellationToken) => Task.CompletedTask;

var withHandover = new FakturoidContextOptions {
	AccountName = "example-account",
	ClientId = "example-client-id",
	ClientSecret = "example-client-secret",
	RefreshToken = "example-refresh-token",
	UserAgent = "ExampleApp (dev@example.com)",
	OnRefreshTokenRotated = (rotation, cancellationToken) =>
		ReplaceStoredRefreshTokenAsync(rotation.PreviousRefreshToken, rotation.RefreshToken, cancellationToken),
};
```

* Only the call that led the token request runs the function, once per such answer, after the new access token is stored and released to the calls that waited for it. Those calls never wait for the function, and a function that calls the library cannot deadlock on its token request.
* The function gets the cancellation token of the call that runs it. A cancel or `OperationTimeout` during the function ends that call as usual, and then the new refresh token can be lost. Store it first, and do the rest afterwards.
* When the function throws, that call throws `FakturoidRefreshTokenHandoverException` (inner exception: yours) without sending its API request and without a retry. The other calls keep using the access token.
* The function is not called for the client credentials flow, or by `ExchangeAuthorizationCodeAsync`, which returns its refresh token to you.
* A context never changes its own refresh token. Store the new value, then create contexts with it. Give every options object with the same refresh token the same function, and make it thread-safe and idempotent.
* The observer's `FakturoidTokenRequest.RefreshTokenRotated` is true for such an answer. The tokens are in no event, observer payload or telemetry; `FakturoidRefreshTokenRotation.ToString()` returns no token, and neither does a message of the library. The inner exception of `FakturoidRefreshTokenHandoverException` (also in `FakturoidOperation.Error`) is the exception of your function and holds whatever it put there: do not put the token into it, and log the `Message` of the wrapper rather than its `ToString()`.

## HttpClient and lifetime

Create one context per Fakturoid connection: one per account with client credentials, one per connected user and account with the authorization code flow. A context is cheap. It owns no connection pool and no access token (see Sharing access tokens below), it cannot be changed after construction, and any number of threads can use it at once. Keep it as long as you like, or create one per request or job.

By default all contexts send their requests through one transport that the library creates once per process:

* On .NET 10 and later it is a `SocketsHttpHandler` that retires its connections after `ConnectionLifetime` (5 minutes by default), so a long-running process follows a changed DNS record.
* On .NET Framework and on .NET 8 and 9 (the .NET Standard 2.0 build) the library replaces its `HttpClientHandler` at the same interval for the same reason, and disposes the old one only after its requests finish.
* Cookies are off, so nothing a response sets for one account travels with the request of another.
* It does not follow redirects: a 3xx answer throws `FakturoidException`, so the access token never goes to another address.
* `ConnectionLifetime` and `MaxConnectionsPerServer` belong to this one transport. The first context or static call of the process that uses it sets them, and a later one with other values throws `ArgumentException`; set them the same way everywhere, or leave them at their defaults.

For most applications, servers included, this default is all you need: pass no transport.

### Why the library never sets up a client per tenant

`HttpClient` is safe for concurrent requests, but not for changing its `DefaultRequestHeaders`, `BaseAddress` or `Timeout` while requests run. Taking a shared client, setting it up for one tenant and handing it on would sooner or later send one tenant's `Authorization` with another tenant's request. The library therefore puts everything that belongs to one connection on each request message: the `Authorization` header, read from the token store right before each attempt, the account in the absolute request URL, `User-Agent` and `Accept`. It never writes to an `HttpClient` you give it and never touches its handler, so one client can serve every tenant at the same time and needs no setup. The requests keep the default HTTP version, 1.1: the client's `DefaultRequestVersion` does not apply to them, and a handler of yours may change the version of a request.

There is nothing to hand back either. `HttpClient` is not a pooled object: `IHttpClientFactory` pools the handlers, which hold the connections, and `CreateClient` returns a new lightweight `HttpClient` over one of them on every call. Use it for one operation and drop it; disposing it leaves the pooled connections open.

### Your own transport

Pass a transport to the constructor when you need control over the handler, for example a proxy, logging or a test handler. The context uses it for its API calls and for its token requests. Switch cookies (`UseCookies = false`) and automatic redirects (`AllowAutoRedirect = false`) off on a handler you supply, as the default transport does: the contexts of all tenants share it.

| Constructor | How the library uses the transport | How long the context may live |
|---|---|---|
| `new FakturoidContext(options)` | the shared transport described above | any time, a singleton too |
| `new FakturoidContext(() => factory.CreateClient("fakturoid"), options)` | calls the delegate once per operation (an API call with its retries and its token request) and then drops the client | any time, a singleton too: the factory keeps rotating its handlers |
| `new FakturoidContext(httpClient, options)` | sends every request through that client; you own and dispose it | as long as the client may live. A client from `IHttpClientFactory` keeps the handler it was created with, so neither the client nor the context should outlive the factory's handler lifetime (two minutes by default) |
| `new FakturoidContext(handler, options)` | wraps the handler in its own `HttpClient` and never disposes the handler | as long as the handler lives; dispose the context when you are done |

All contexts on one transport share its connections, so the limit on connections per server applies to all tenants together. On current .NET the default transport allows 20 (`MaxConnectionsPerServer`) per connection pool; where the library replaces the pool after `ConnectionLifetime` (the netstandard2.0 assembly on .NET 8 and 9), the old pool drains while the new one opens connections, so the total can briefly exceed the limit. On .NET Framework the limit is `ServicePointManager.DefaultConnectionLimit` (2 outside ASP.NET), which the library leaves to your application unless you set `MaxConnectionsPerServer`. There a value you set is written to the API host's `ServicePoint`, so it also applies to other code that calls that host. An app that targets .NET Framework 4.6.1 to 4.7.1 and references a .NET Standard library, such as this one, gets its own `System.Net.Http` (4.2.0.0) from the build; its `HttpClientHandler` writes its limit (`MaxConnectionsPerServer`, by default `DefaultConnectionLimit`) to the host's `ServicePoint` on every request, so there the latest request to the host sets the limit.

With `IHttpClientFactory` (ASP.NET Core, or the `Microsoft.Extensions.Http` package) use the delegate form:

```csharp
using Microsoft.Extensions.DependencyInjection;

// Configure the handler, a proxy or logging here. Leave BaseAddress and the default headers unset: requests use absolute
// URLs and set their own headers. Add no resilience handler unless MaxRetries is 0: two retry layers multiply the attempts.
services.AddHttpClient("fakturoid")
	.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { UseCookies = false, AllowAutoRedirect = false })
	.RedactLoggedHeaders(new[] { "Authorization" }); // keeps the bearer tokens out of the factory's logs

// Later, one context per connection, kept as long as you like:
FakturoidContext CreateContext(IHttpClientFactory factory, string accountName, string refreshToken) =>
	new FakturoidContext(() => factory.CreateClient("fakturoid"), new FakturoidContextOptions {
		AccountName = accountName,
		ClientId = "your-client-id",
		ClientSecret = "your-client-secret",
		RefreshToken = refreshToken,
		UserAgent = "YourAppName (admin@example.com)",
	});
```

## Sharing access tokens

Every API request carries an OAuth access token. Fakturoid issues it for the credentials of a connection (the Client ID and Client Secret, plus the refresh token in the authorization code flow), and it is valid for two hours. The library looks after the token:

* It requests a token when there is none, and a new one five minutes before the current one expires.
* Concurrent calls in one process that need a token for the same credentials wait for a single token request instead of each making their own.
* When the API answers HTTP 401, it drops that token, gets a new one and sends the request once more.

Where the tokens are kept is up to you, through `IFakturoidAccessTokenCache`:

* Without it, the library keeps the tokens in memory, shared by all contexts of the process. The library keeps one token per set of credentials, whatever the account name.
* With it, the library keeps no copy of its own. Before every attempt it reads the token from your implementation (`GetAsync`), stores each new token there (`SetAsync`) and removes a refused one (`RemoveAsync`). Your implementation alone decides how and where the tokens live: in memory, in a database, in Redis, or in memory in front of one of them. Use it when your application runs in several processes, so that they share the tokens instead of each requesting its own.

Because `GetAsync` runs before every request, a store across the network costs one round trip per Fakturoid call; keep a memory layer in front of it. This implementation keeps the tokens in `IMemoryCache` in front of a SQL Server table, through ADO.NET: only `System.Data.Common` types, with the connection supplied by your application as a `Func<DbConnection>`, so no provider package is needed beyond the one your application already uses.

```sql
CREATE TABLE FakturoidTokens (
	CacheKey nvarchar(100) NOT NULL PRIMARY KEY,
	AccessToken nvarchar(2000) NOT NULL,
	TokenType nvarchar(32) NOT NULL,
	ExpiresAt datetimeoffset NOT NULL
);
```

```csharp
using System.Data.Common;
using Microsoft.Extensions.Caching.Memory;

sealed class DatabaseTokenCache(IMemoryCache memory, Func<DbConnection> createConnection) : IFakturoidAccessTokenCache {
	public async Task<FakturoidCachedAccessToken?> GetAsync(string key, CancellationToken cancellationToken) {
		if (memory.TryGetValue(key, out FakturoidCachedAccessToken? cached)) return cached;
		await using var connection = createConnection();
		await connection.OpenAsync(cancellationToken);
		await using var command = Command(connection,
			"SELECT AccessToken, TokenType, ExpiresAt FROM FakturoidTokens WHERE CacheKey = @key AND ExpiresAt > SYSDATETIMEOFFSET()",
			("@key", key));
		await using var reader = await command.ExecuteReaderAsync(cancellationToken);
		if (!await reader.ReadAsync(cancellationToken)) return null;
		var token = new FakturoidCachedAccessToken {
			AccessToken = reader.GetString(0),
			TokenType = reader.GetString(1),
			ExpiresAt = reader.GetFieldValue<DateTimeOffset>(2),
		};
		memory.Set(key, token, token.ExpiresAt);
		return token;
	}

	public async Task SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken) {
		await using var connection = createConnection();
		await connection.OpenAsync(cancellationToken);
		await using var command = Command(connection,
			"""
			MERGE FakturoidTokens WITH (HOLDLOCK) AS t
			USING (SELECT @key AS CacheKey) AS s ON t.CacheKey = s.CacheKey
			WHEN MATCHED THEN UPDATE SET AccessToken = @accessToken, TokenType = @tokenType, ExpiresAt = @expiresAt
			WHEN NOT MATCHED THEN INSERT (CacheKey, AccessToken, TokenType, ExpiresAt) VALUES (@key, @accessToken, @tokenType, @expiresAt);
			""",
			("@key", key), ("@accessToken", token.AccessToken), ("@tokenType", token.TokenType), ("@expiresAt", token.ExpiresAt));
		await command.ExecuteNonQueryAsync(cancellationToken);
		memory.Set(key, token, token.ExpiresAt);
	}

	// One statement removes the row only while it still holds the refused token, so a newer token stays.
	public async Task RemoveAsync(string key, string accessToken, CancellationToken cancellationToken) {
		if (memory.TryGetValue(key, out FakturoidCachedAccessToken? cached) && cached!.AccessToken == accessToken) memory.Remove(key);
		await using var connection = createConnection();
		await connection.OpenAsync(cancellationToken);
		await using var command = Command(connection,
			"DELETE FROM FakturoidTokens WHERE CacheKey = @key AND AccessToken = @accessToken",
			("@key", key), ("@accessToken", accessToken));
		await command.ExecuteNonQueryAsync(cancellationToken);
	}

	static DbCommand Command(DbConnection connection, string sql, params (string Name, object Value)[] parameters) {
		var command = connection.CreateCommand();
		command.CommandText = sql;
		foreach (var (name, value) in parameters) {
			var parameter = command.CreateParameter();
			parameter.ParameterName = name;
			parameter.Value = value;
			command.Parameters.Add(parameter);
		}
		return command;
	}
}
```

The table is the source of truth; the memory layer is a copy. When a race removes a newer token from the memory layer, it costs only a database read, because the next `GetAsync` finds the newer token in the table. Redis does the same with a compare-and-delete script.

Register it as a singleton and set it as `AccessTokenCache` in the options of every context and of `GetCurrentUserAsync`:

```csharp
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

services.AddMemoryCache();
// SqlConnection comes from Microsoft.Data.SqlClient, a dependency of your application, not of this library.
services.AddSingleton<IFakturoidAccessTokenCache>(provider => new DatabaseTokenCache(
	provider.GetRequiredService<IMemoryCache>(), () => new SqlConnection("your-connection-string")));

// Later, one context per connection, with the "fakturoid" client from HttpClient and lifetime above:
FakturoidContext CreateSharingContext(IServiceProvider provider, string accountName, string refreshToken) {
	var factory = provider.GetRequiredService<IHttpClientFactory>();
	return new FakturoidContext(() => factory.CreateClient("fakturoid"), new FakturoidContextOptions {
		AccountName = accountName,
		ClientId = "your-client-id",
		ClientSecret = "your-client-secret",
		RefreshToken = refreshToken,
		UserAgent = "YourAppName (admin@example.com)",
		AccessTokenCache = provider.GetRequiredService<IFakturoidAccessTokenCache>(),
	});
}
```

* The keys are opaque, fixed-length ASCII strings (83 characters: `fakturoid:token:`, the flow `cc` or `rt`, a colon and 64 hex digits; size the column for at least that) with no secret in clear: the Client Secret and the refresh token enter them only through an HMAC. A key never contains the account name.
* The values are bearer tokens valid for up to two hours. Protect the store as you protect the refresh tokens, for example by encrypting the values in a shared database or Redis.
* `ExpiresAt` is the expiry the server reported (UTC). Use it as the absolute expiration of the entry; the library asks for a new token five minutes before it.
* `RemoveAsync` gets the refused access token. Remove the entry only while it still holds that token, so that a newer token stored by another process stays. The sample does it in one statement, `DELETE FROM FakturoidTokens WHERE CacheKey = @key AND AccessToken = @accessToken`. A store without a compare-and-delete (`IDistributedCache`, a plain Redis `DEL`) can remove a newer token between your check and your delete; give it an atomic primitive, for example a Lua script in Redis.
* Every method gets the cancellation token of the call; pass it on.
* The cache is an optimization. When a method throws, the library works as without a cache, except that a cancellation of the call still cancels it: it keeps the token it has just obtained in memory and uses it while your implementation returns none, so a broken cache costs one token request, not one per call. The library reports the failure on its event source by the exception type only (see Diagnostics); log the details in your implementation.
* The single token request per set of credentials holds within one process: processes that miss the token at the same moment may each request one, and the token stored last wins.
* `RevokeRefreshTokenAsync` removes the entry too.

## Common tasks

Later examples reuse the `subjectId` and `invoiceId` that the first two create. Every `CreateAsync` returns the id of the new record; `UpdateAsync` returns the record as stored.

### Subjects (contacts)

```csharp
var subjectId = await context.Subjects.CreateAsync(new FakturoidSubject {
	Name = "Example Ltd.",
	Street = "Main Street 1",
	City = "Prague",
	Zip = "110 00",
	Country = "CZ",
	Email = "billing@example.com",
	CustomId = "customer-42", // your own id
});

var subject = await context.Subjects.SelectSingleAsync(subjectId);
var byName = await context.Subjects.SearchAsync("Example");
var byCustomId = await context.Subjects.SelectAsync(customId: "customer-42");
```

### Invoices

There is no draft state: a created invoice is issued at once and gets its number.

```csharp
var invoiceId = await context.Invoices.CreateAsync(new FakturoidInvoice {
	SubjectId = subjectId,
	IssuedOn = DateTime.Today,
	Due = 14, // days
	Lines = new List<FakturoidLine> {
		new FakturoidLine { Name = "Consulting", Quantity = 8, UnitName = "h", UnitPrice = 1500m, VatRate = 21 },
		new FakturoidLine { Name = "Travel", Quantity = 1, UnitPrice = 900m, VatRate = 21 },
	},
});

// E-mail it to the client with the account's default texts (paid plans only) ...
await context.InvoiceMessage.SendAsync(invoiceId);
// ... or, if you delivered it yourself, only mark it as sent.
await context.Invoices.MarkAsSent(invoiceId);

var invoice = await context.Invoices.SelectSingleAsync(invoiceId);
Console.WriteLine($"{invoice.Number}: {invoice.Total} {invoice.Currency}, {invoice.Status}");
```

The other actions are `Cancel`, `UndoCancelAsync`, `LockAsync`, `UnlockAsync`, `MarkAsUncollectibleAsync` and `UndoUncollectibleAsync`. A `FakturoidInvoiceMessage` passed to `SendAsync` overrides the e-mail address, subject and text. Set `DocumentType = "proforma"` on create for a proforma. A line with `InventoryItemId` or `Sku` refers to an inventory item.

### Payments

```csharp
// A partial payment.
var paymentId = await context.InvoicePayments.CreateAsync(invoiceId, new FakturoidInvoicePayment {
	PaidOn = DateTime.Today,
	Amount = 500m,
});

// Remove a payment.
await context.InvoicePayments.DeleteAsync(invoiceId, paymentId);

// Only paid_on is sent: Fakturoid records the remaining amount and marks the invoice paid.
await context.InvoicePayments.CreateAsync(invoiceId, new FakturoidInvoicePayment { PaidOn = DateTime.Today });
```

Fakturoid refuses a payment on an invoice that is already paid. On another invoice that is still unpaid, here `unpaidInvoiceId`, a zero-amount payment leaves it unpaid:

```csharp
// amount and mark_document_as_paid are sent because they are set.
// Altairis.Fakturoid.Client 3.1.0 sent these two values even when left unset.
await context.InvoicePayments.CreateAsync(unpaidInvoiceId, new FakturoidInvoicePayment {
	PaidOn = DateTime.Today,
	Amount = 0m,
	MarkDocumentAsPaid = false,
});
```

For a paid proforma, `ProformaFollowupDocument` (`final_invoice_paid`, `final_invoice`, `tax_document` or `none`) decides what Fakturoid issues next, and `CreateTaxDocumentAsync(invoiceId, paymentId)` issues a tax document for an existing payment. Expense payments work the same way through `context.ExpensePayments` and `FakturoidExpensePayment`.

### PDF and attachments

Fakturoid renders the PDF in the background: until it is ready, the API answers 204 and `DownloadPdfAsync` returns `null`.

```csharp
var pdf = await context.Invoices.DownloadPdfAsync(invoiceId);
for (var attempt = 1; pdf == null && attempt < 10; attempt++) {
	await Task.Delay(TimeSpan.FromSeconds(2));
	pdf = await context.Invoices.DownloadPdfAsync(invoiceId);
}
if (pdf != null) File.WriteAllBytes("invoice.pdf", pdf);

// A new invoice with a file attached as a data URL.
var withAttachmentId = await context.Invoices.CreateAsync(new FakturoidInvoice {
	SubjectId = subjectId,
	Lines = new List<FakturoidLine> { new FakturoidLine { Name = "Support", Quantity = 1, UnitPrice = 2000m, VatRate = 21 } },
	Attachments = new List<FakturoidAttachment> {
		new FakturoidAttachment {
			Filename = "timesheet.pdf",
			DataUrl = "data:application/pdf;base64," + Convert.ToBase64String(File.ReadAllBytes("timesheet.pdf")),
		},
	},
});
```

`context.Invoices.DownloadAttachment(invoiceId, attachmentId)` and `context.Expenses.DownloadAttachmentAsync(expenseId, attachmentId)` return the file, or `null` when the server answers 204.

Each download also has an overload that writes into a `Stream` of yours instead of returning the bytes, so a large file is never held in memory: `DownloadPdfAsync(invoiceId, stream)`, `DownloadAttachment(invoiceId, attachmentId, stream)`, `Expenses.DownloadAttachmentAsync(expenseId, attachmentId, stream)` and `InboxFiles.DownloadAsync(inboxFileId, stream)`. They return `false` for 204. Once the content begins to arrive the download is not retried. `OperationTimeout` covers the whole download, including the copy into your stream, and the writes to your stream get the token of the call; a single stalled read of the server is still bounded by `AttemptTimeout`. The stream is written to, never disposed.

```csharp
await using (var file = File.Create("invoice.pdf")) {
	if (!await context.Invoices.DownloadPdfAsync(invoiceId, file)) Console.WriteLine("The PDF is not ready yet.");
}
```

### Listing, paging and search

Every listing of a paged endpoint has two overloads. Without `page` it requests page after page (40 records each) until an empty one and returns them all; with `page` (1-based) it returns one page. Each page is one request and counts towards the rate limit, and a record changed while the pages are read can appear twice.

```csharp
using Graspea.Fakturoid.Client.Proxies; // InvoiceStatusCondition, InvoiceTypeCondition

var overdue = await context.Invoices.SelectAsync(status: InvoiceStatusCondition.Overdue);
var firstProformas = await context.Invoices.SelectAsync(page: 1, documentType: InvoiceTypeCondition.Proforma);

// Incremental sync: what changed since the last run.
var lastSync = DateTimeOffset.UtcNow.AddDays(-1);
var changed = await context.Invoices.SelectAsync(updatedSince: lastSync);
var events = await context.Events.SelectAsync(since: lastSync);

// Full-text search and tags.
var found = await context.Invoices.SearchAsync(query: "consulting", tags: new[] { "project-x" });
```

`Invoices.SearchAsync` throws `ArgumentException` when neither `query` nor `tags` is given. The expense listing has the same filters with `ExpenseStatusCondition` and `ExpenseTypeCondition`.

### Webhooks

```csharp
// Register once: Fakturoid then POSTs the chosen events to the URL with this Authorization header.
var webhookId = await context.Webhooks.CreateAsync(new FakturoidWebhook {
	WebhookUrl = "https://example.com/fakturoid/webhook",
	AuthHeader = "Bearer your-random-secret",
	Active = true,
	Events = new List<string> { FakturoidWebhookEvents.InvoicePaid, FakturoidWebhookEvents.InvoiceCreated },
});

// In your endpoint: check the header, parse the body and answer 2xx within 30 seconds.
void HandleWebhook(string authorizationHeader, string requestBody) {
	if (!FakturoidWebhookPayload.VerifyAuthorizationHeader(authorizationHeader, "Bearer your-random-secret")) throw new UnauthorizedAccessException();

	var payload = FakturoidWebhookPayload.Parse(requestBody);
	if (payload.EventName == FakturoidWebhookEvents.InvoicePaid) {
		var paidInvoice = payload.GetBodyObject<FakturoidInvoice>("invoice");
		var payment = payload.GetBodyObject<FakturoidInvoicePayment>("payment");
		Console.WriteLine($"{paidInvoice.Number} paid: {payment?.Amount} {paidInvoice.Currency}");
	}
}
```

`VerifyAuthorizationHeader` compares the whole value, `Bearer` included, character for character and in constant time, so the time it takes does not reveal how close a guess was. Failed deliveries are retried, so deduplicate by the `Idempotency-Key` header of the request. Deliveries that failed every retry are listed by `context.Webhooks.SelectFailedDeliveriesAsync(uuid)`, where `uuid` is the webhook's `FailedDeliveriesUuid`.

### Inventory

```csharp
var itemId = await context.InventoryItems.CreateAsync(new FakturoidInventoryItem {
	Name = "USB-C cable",
	Sku = "CBL-USBC-1M",
	TrackQuantity = true,
	Quantity = 10, // initial stock, sent on create only
	NativePurchasePrice = 80m,
	NativeRetailPrice = 199m,
	VatRate = "standard",
});

// Restock: an incoming move with its purchase price.
await context.InventoryMoves.CreateAsync(itemId, new FakturoidInventoryMove {
	Direction = "in",
	MovedOn = DateTime.Today,
	QuantityChange = 5,
	PurchasePrice = 80m,
});

var lowStock = await context.InventoryItems.SelectLowQuantityAsync();
```

### Expenses

```csharp
var supplierId = await context.Subjects.CreateAsync(new FakturoidSubject { Name = "Hosting Provider Ltd." });

var expenseId = await context.Expenses.CreateAsync(new FakturoidExpense {
	SubjectId = supplierId,
	OriginalNumber = "2026-0042", // the supplier's invoice number
	IssuedOn = new DateTime(2026, 12, 1),
	DueOn = new DateTime(2026, 12, 15),
	Lines = new List<FakturoidLine> {
		new FakturoidLine { Name = "Hosting 12/2026", Quantity = 1, UnitPrice = 1000m, VatRate = 21 },
	},
});

await context.ExpensePayments.CreateAsync(expenseId, new FakturoidExpensePayment { PaidOn = DateTime.Today });
await context.Expenses.LockAsync(expenseId);
```

Scanned receipts go to `context.InboxFiles.CreateAsync` (a `FakturoidInboxFile` with a data URL in `Attachment`) and to OCR with `SendToOcrAsync`.

## Partial updates and null values

The models mirror the API attributes (`PascalCase` in C#, `snake_case` in JSON). When the library sends a model:

* `null` means "not sent". The writable value-type members are nullable (`bool?`, `int?`, `decimal?`, `DateTime?`), so an unset member takes the server default on create and keeps the stored value on update. A member cannot be set to JSON `null` through the models; an empty list is sent as `[]` (except `Attachments`, see below).
* Read-only members (`Id`, `CreatedAt`, `UpdatedAt`, totals, `Status`, URLs, ...) are never sent. Create-only members are sent by `CreateAsync` only: invoice `DocumentType`, `NumberFormatId` and `BankAccountId`, inventory item `Quantity`, inventory move `Direction`.
* `UpdateAsync` sends a PATCH with every non-null writable member; nothing tracks which members you changed. `Id` only selects the record. To change one attribute, send a new object with `Id` and that attribute; an object read from the API sends all its writable values back.
* Lines: a line without `Id` is added, a line with `Id` is changed, and a line with `Id` and `Destroy = true` is removed. Send the `Id` of an existing line, or Fakturoid adds the line again.
* Attachments: only the entries that carry `DataUrl` are sent, each as `data_url` and, when set, `filename`. Entries read from the API (which have no `DataUrl`) are never sent, and when no entry carries `DataUrl` the `attachments` member is left out. A fetched invoice or expense can therefore be sent back with its list unchanged or with new attachments added to it: only the new ones are sent. On update, Fakturoid adds the uploaded files to the attachments the document already has; it does not replace them.

```csharp
// Sends {"email":"accounts@example.com"}; the other attributes of the subject stay as they are.
await context.Subjects.UpdateAsync(new FakturoidSubject { Id = subjectId, Email = "accounts@example.com" });

// Adds one line and removes the first one.
var current = await context.Invoices.SelectSingleAsync(invoiceId);
await context.Invoices.UpdateAsync(new FakturoidInvoice {
	Id = invoiceId,
	Lines = new List<FakturoidLine> {
		new FakturoidLine { Name = "Extra hour", Quantity = 1, UnitName = "h", UnitPrice = 1500m, VatRate = 21 },
		new FakturoidLine { Id = current.Lines[0].Id, Destroy = true },
	},
});
```

### Dates

* Date-only attributes, such as invoice and expense `IssuedOn`, expense `DueOn`, payment `PaidOn` and inventory move `MovedOn`, are `DateTime?` and are sent as `yyyy-MM-dd`. Pass the local calendar date; the time of day and the `DateTimeKind` are ignored. Invoice `TaxableFulfillmentDue` is a `string` in that format.
* Timestamps returned by the API (`CreatedAt`, `UpdatedAt`) are `DateTimeOffset`.
* Filters such as `since` and `updatedSince` take a `DateTimeOffset?` and are sent in ISO 8601 with the offset. `Subjects.SelectAsync` takes its `createdSince` as a `DateTime?`.

## Errors and rate limits

Every unsuccessful response throws `FakturoidException`, also when a token request fails (for example a wrong client secret). It carries:

* `StatusCode`, `ResponseHeaders` (a copy of the response and content headers, keyed case-insensitively) and `ResponseBody`, the body as the server sent it; for an error answer of an OAuth endpoint it is null, see Secrets on the wire under Authentication; the response itself is disposed before the exception is thrown;
* `Errors`, the validation errors as attribute and message pairs (`KeyValuePair<string, string>`), filled whenever the body has an `errors` object (typically with 422) and never null;
* `ErrorCode` and `ErrorDescription`, from bodies such as `{ "error": "forbidden", "error_description": "..." }` (for example 403 for a locked document or an invoice that is already paid);
* `Message`, the status code followed by the server's description when there is one.

`Message`, `ErrorDescription`, `ResponseBody` and `Errors` are the server's text: `Message` includes its `error_description`, and `ResponseBody` and `Errors` can repeat values you sent. Where personal data must stay out of logs, log `StatusCode` and `ErrorCode`.

HTTP 429 throws `FakturoidRateLimitException`, a subclass with the rate-limit state of that response: `RetryAfter` (the wait the server asked for: `Retry-After`, else the reset time of the window), `RateLimit`, `PolicyQuantity` and `PolicyInterval` (the quota per window), `RemainingQuantity`, and `RemainingInterval` (seconds until the window resets). `context.RateLimit` holds the same state from the most recent response that carried the headers, or `null` before one did. A token request that the token endpoint answers with `invalid_grant` throws `FakturoidInvalidGrantException`, the other subclass; see When the token endpoint answers invalid_grant under Authentication. Fakturoid answers 503 during maintenance, and 402 when the account is blocked because of an overdue invoice from Fakturoid. A failure without a response throws `HttpRequestException` (or `IOException`) as it is, a timeout `TimeoutException` (see Cancellation and timeouts), and invalid arguments, such as an id parameter below 1, throw `ArgumentException` or its subclasses before any request. Every `UpdateAsync` checks the object it is given the same way: `null` throws `ArgumentNullException`, and an `Id` below 1 (also an object created without `Id`, which has 0) throws `ArgumentOutOfRangeException`.

```csharp
try {
	await context.Invoices.LockAsync(invoiceId);
} catch (FakturoidRateLimitException ex) {
	Console.WriteLine($"Rate limit reached, retry in {ex.RetryAfter}");
} catch (FakturoidException ex) {
	Console.WriteLine($"{ex.Message} ({ex.ErrorCode})");
	foreach (var error in ex.Errors) Console.WriteLine($"  {error.Key}: {error.Value}");
}
```

### Retries

The library sends a request again by itself, up to `MaxRetries` times (3 by default; 0 sends each request once):

| Outcome | GET, PUT, DELETE | POST, PATCH |
|---|---|---|
| 429 | retried | retried |
| 408, 500, 502, 503, 504, no response, `AttemptTimeout` | retried | retried only with `AllowWriteRetries` |
| 401 | resent once with a new access token, not counted as a retry | the same |
| anything else | thrown | thrown |

Before a retry it waits: what `Retry-After` says, on 429 without it until the rate-limit window resets (`X-RateLimit`), otherwise `RetryBaseDelay` (1 second) doubled with every retry, with random jitter, at most `MaxRetryDelay` (60 seconds). When the server asks for a longer wait than `MaxRetryDelay`, or than the rest of `OperationTimeout`, the call throws at once; for 429 `RetryAfter` then says how long to wait. A 429 or 401 means the server did not apply the request, which is why every method is retried after them. The token request follows the table of the call that needs it: for a GET, PUT or DELETE it is retried after a 5xx or a timeout, for a POST or PATCH only with `AllowWriteRetries`.

A retried write the server had already applied is applied twice, for example as a second invoice. `AllowWriteRetries` is off by default, and it is a setting of the options, copied when the context is created. Switch it on only for writes that are safe to repeat; a host that wants both uses two contexts, which share the transport and the access tokens:

```csharp
var credentials = new FakturoidContextOptions {
	AccountName = "your-account",
	ClientId = "your-client-id",
	ClientSecret = "your-client-secret",
	RefreshToken = "your-refresh-token",
	UserAgent = "YourAppName (admin@example.com)",
};
var context = new FakturoidContext(credentials);

var retryingContext = new FakturoidContext(new FakturoidContextOptions {
	AccountName = credentials.AccountName,
	ClientId = credentials.ClientId,
	ClientSecret = credentials.ClientSecret,
	RefreshToken = credentials.RefreshToken,
	UserAgent = credentials.UserAgent,
	AllowWriteRetries = true,
});
await retryingContext.Invoices.LockAsync(invoiceId); // safe to repeat
```

Keep one retry layer. With a resilience handler on your `HttpClient`, set `MaxRetries = 0` in the options of the contexts that use it, and keep the handler off POST and PATCH; two layers multiply the attempts. A resend by your handler carries the access token the library attached, which had at least five minutes left when it was attached; when the server refuses such a resend with 401, the library resends once more with a new token.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

services.AddHttpClient("fakturoid-resilient")
	.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { UseCookies = false, AllowAutoRedirect = false })
	.RedactLoggedHeaders(new[] { "Authorization" })
	.AddStandardResilienceHandler(o => o.Retry.DisableForUnsafeHttpMethods());
```

Do not retry a create blindly after a timeout or a 5xx: the record may exist already. Give records a `CustomId` and look them up before you create them again.

## Cancellation and timeouts

Every asynchronous method takes a `CancellationToken` as its last, optional parameter. Cancelling it ends the call at once, also during a token request, a wait before a retry or a download, with `OperationCanceledException` whose `CancellationToken` is yours; a token cancelled before the call sends nothing. The library passes a token of the call to `IFakturoidAccessTokenCache` too.

Two settings of the options bound a call:

* `AttemptTimeout` (30 seconds): one request, a token request or one attempt of an API call, with its body; for a download, the time to the response headers and the longest pause of the body. A timed-out attempt is retried like a failure without a response.
* `OperationTimeout` (100 seconds): the whole call, with its token request, retries and waits. A download is covered whole, including the copy into your stream; raise it (or set `Timeout.InfiniteTimeSpan`) for large files.

When one runs out the call throws `TimeoutException`, whose message names it. `Timeout.InfiniteTimeSpan` turns either off. An `HttpClient` you supply keeps its own `Timeout` (100 seconds unless you changed it), which the library never changes; the shortest deadline wins, and when the client's runs out first the `TimeoutException` says so.

```csharp
using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(10));
try {
	var subject = await context.Subjects.SelectSingleAsync(subjectId, cancellation.Token);
} catch (TimeoutException) {
	// Fakturoid did not answer in time, also after the retries.
} catch (OperationCanceledException) when (cancellation.IsCancellationRequested) {
	// Your own token: here, the ten seconds above ran out.
}
```

## Diagnostics

The library writes events to the `EventSource` named `Graspea-Fakturoid-Client`, which an `EventListener`, `dotnet-trace` or PerfView can read; there is no dependency on a logging package.

| Event | Level | Payload |
|---|---|---|
| `RequestStart`, `RequestStop` | Verbose | method, path template, attempt; status and elapsed milliseconds on stop |
| `RequestRetry` | Informational | method, path template, attempt, reason (status code or exception type), wait in milliseconds |
| `RequestFailed` | Warning | method, path template, attempts, reason; once per call that finally failed, never for a call you cancelled |
| `TokenAcquired`, `TokenRefused`, `TokenCacheFailed` | Informational | the flow and source of a token and its seconds to expiry; the path template of a refused one; the cache method and exception type |
| `ObserverFailed` | Informational | the hook and the exception type: an observer (`FakturoidContextOptions.Observer`) threw; the call went on unchanged |

The path is the operation template, such as `invoices/{id}.json` or `oauth/token`: it holds neither the account name nor a record ID, and never the query. No event carries a header, a body, a token, a secret or a cache key. Before 3.5 the event source wrote the concrete path.

```csharp
using System.Diagnostics.Tracing;

sealed class FakturoidEvents : EventListener {
	protected override void OnEventSourceCreated(EventSource source) {
		if (source.Name == "Graspea-Fakturoid-Client") EnableEvents(source, EventLevel.Informational);
	}

	protected override void OnEventWritten(EventWrittenEventArgs e) =>
		Console.WriteLine($"{e.Level} {e.EventName}: {(e.Payload == null ? "" : string.Join(", ", e.Payload))}");
}
```

Create one instance at startup and keep it, `var fakturoidEvents = new FakturoidEvents();`: a listener receives events until it is disposed.

## OpenTelemetry

Traces and metrics come in a second, optional package, `Graspea.Fakturoid.Client.OpenTelemetry`. The core library does not depend on it, and installing it adds no OpenTelemetry package: it speaks `System.Diagnostics` (`ActivitySource` and `Meter`), which the OpenTelemetry SDK and other collectors subscribe to. It is released together with the core and has the same version, and it depends on exactly that version of the core. Upgrade both packages together. If you upgrade only the core, NuGet restores it anyway and warns with NU1608; if you pin an older core than the add-on needs, the restore fails with NU1605.

```shell
dotnet add package Graspea.Fakturoid.Client.OpenTelemetry
```

Nothing is recorded unless you switch it on, in four steps:

| Layer | What it decides | How |
|---|---|---|
| Install | Whether `System.Diagnostics.DiagnosticSource` joins your dependencies at all | Add the package. Without it, the core's dependencies are unchanged. |
| Register | Whether the library calls the observer, and whether the source and the meter exist | `options.UseOpenTelemetry()`. It works per options object, so it applies to a context and to the static calls that take the options. Call it before the context is created, because the context copies the options. |
| Subscribe | Whether anything is recorded or exported | `AddSource` and `AddMeter` of the OpenTelemetry SDK, or your own `ActivityListener` or `MeterListener`. With no subscriber, nothing is recorded; the library still creates a few small objects per operation, about 400 bytes on .NET 10. |
| Data | Whether the account name goes on spans | `new FakturoidTelemetryOptions { RecordAccountName = true }`. Off by default. |

```csharp
var options = new FakturoidContextOptions {
	AccountName = "example-account",
	ClientId = "example-client-id",
	ClientSecretProvider = () => Environment.GetEnvironmentVariable("EXAMPLE_FAKTUROID_SECRET"),
	UserAgent = "ExampleApp (dev@example.com)",
}.UseOpenTelemetry();                                   // our spans and metrics carry no account name; the HttpClient spans added below do, in url.full

services.AddOpenTelemetry()
	.WithTracing(tracing => tracing.AddSource(FakturoidTelemetry.SourceName).AddSource("System.Net.Http"))
	.WithMetrics(metrics => metrics.AddMeter(FakturoidTelemetry.MeterName));
```

`AddOpenTelemetry()` comes from the package `OpenTelemetry.Extensions.Hosting`, which your application adds with its exporter. `FakturoidTelemetry.SourceName` and `MeterName` are both `Graspea.Fakturoid.Client`. The hooks the add-on uses are open to you as `FakturoidContextOptions.Observer`: an abstract `FakturoidObserver` with no-op virtual methods for operations, retries, token requests and token-cache failures. The string properties of the payloads carry templates and fixed values only, no secrets and no IDs (`AccountName` is the account slug), `FakturoidOperation.Error` is the caller's exception with the server's message, headers and body, so record `ErrorType` instead, and within 3.x they change only by additions.

### Spans

| Span | Name | Kind | Parent |
|---|---|---|---|
| Operation, one per operation: one API request with its token request, retries and waits (a listing without `page` makes one per page it requests, the final empty page included, as sibling spans under your activity), or one per `GetAccessToken` | The operation template, for example `GET invoices/{id}.json`, `POST invoices/{id}/fire.json`, `GET user.json`, `POST oauth/token` (the exchange of an authorization code) or `GetAccessToken` | INTERNAL | The caller's current activity, or none |
| Token request, one per request the operation sends for a new access token | `POST oauth/token` | INTERNAL | The operation that sent it. Callers that waited for another caller's token get no token span. |

The library creates no HTTP span. `HttpClient` creates its own CLIENT span for every attempt, below ours, so a retried call shows one operation span with one CLIENT span per attempt and the wait as a gap. A token span has `fakturoid.token.grant_type` and no `fakturoid.operation`, which tells it apart from the exchange operation of the same name.

| Attribute | On | Value |
|---|---|---|
| `fakturoid.operation` | operation | the span name |
| `http.request.method` | operation | `GET`, `POST`, `PUT`, `PATCH` or `DELETE`; not on `GetAccessToken` |
| `fakturoid.event` | operation, `fire.json` only | the action: `lock`, `unlock`, `cancel`, `undo_cancel`, `mark_as_sent`, `mark_as_uncollectible`, `undo_uncollectible`, otherwise `{value}` |
| `fakturoid.account` | operation, only with `RecordAccountName` | the account name; not on the static calls, which have none, and never on metrics |
| `http.response.status_code` | both | the status of the final response, when there was one |
| `fakturoid.retry_count` | operation | the number of retries, when above 0 |
| `fakturoid.token_refused` | operation | `true` when the API refused the token and the call was resent once with a new one |
| `error.type` | both, on failure | the status code as a string when it is 400 or above (`"404"`), `invalid_grant`, `unusable_token`, `refresh_token_handover` (see If Fakturoid returns a new refresh token), or the full name of the exception type |
| `fakturoid.failure.cause` | operation, on failure | `not_retryable`, `retries_exhausted`, `delay_too_long`, `no_time_left` or `operation_timeout` |
| `fakturoid.canceled` | operation | `true` when your cancellation token ended the call |
| `fakturoid.token.grant_type` | token | `client_credentials` or `refresh_token` |
| `fakturoid.token.abandoned` | token | `true` when the caller that led the request was cancelled or ran out of time |

The status of a span is Error only when the call finally failed, and it has no description. A call that succeeded after retries stays Unset, and so does a call you cancelled, which has `fakturoid.canceled`. Spans have no events and no links, and the library records no exception on them.

### Metrics

The meter is `Graspea.Fakturoid.Client`.

| Instrument | Type, unit | Tags |
|---|---|---|
| `fakturoid.client.operation.duration` | histogram, `s` | `fakturoid.operation`, `http.request.method`, `fakturoid.event`, `http.response.status_code`, and on failure `error.type` and `fakturoid.failure.cause` |
| `fakturoid.client.operation.retries` | counter, `{retry}` | `fakturoid.operation`, `http.request.method`, `fakturoid.event`, `error.type` of the failure that was retried, `fakturoid.retry.delay_source` (`retry_after`, `rate_limit_reset` or `back_off`) |
| `fakturoid.client.token.request.duration` | histogram, `s` | `fakturoid.token.grant_type`, `http.response.status_code`, `error.type` on failure |
| `fakturoid.client.token_cache.errors` | counter, `{error}` | `fakturoid.token_cache.operation` (`get`, `set` or `remove`), `error.type` |

The two histograms carry explicit bucket boundaries, which the OpenTelemetry SDK applies from version 1.10.0. A call you cancelled and a token request that was abandoned record no duration. The operation duration covers one operation (one page of a listing without `page`): waits before retries, the token request, a download's copy into your stream and the deserialization. It is not the sum of the attempts: `HttpClient` records those as `http.client.request.duration` (.NET 8 and later, or the HTTP instrumentation package), so do not add the two. The token cache may fail without failing the call, so `token_cache.errors` above 0 is, apart from the event source, the only sign of a broken cache. Useful alerts: operation duration with `error.type` set (final failures), `fakturoid.failure.cause = delay_too_long` (the server asks for waits the library will not honour), `operation.retries` with `error.type = 429` (throttling), and `error.type = invalid_grant` (the token endpoint refused the grant).

### What is never recorded

Only the span names, attributes and tags in the tables above exist. The add-on never records the concrete path, ids, the webhook UUID, query values (apart from the `event` action), the Client ID, the `User-Agent`, the base address, headers, bodies, tokens, the client secret, the authorization code, the cache key, exception messages or stack traces. The only identifying value with an option is the account name, and only on operation spans. The event source of the core library writes path templates, never the concrete path (see Diagnostics).

### What the add-on cannot control

`HttpClient`'s own span carries `url.full`. On .NET 9 and later the query string is replaced by `?*` (a .NET behaviour, switch `System.Net.Http.DisableUriRedaction`), but the path keeps the account name and the ids, for example `/api/v3/accounts/example-account/invoices/42.json`. If the account name must stay out of your traces, rewrite `url.full` in the enrich callback or a processor of your HTTP instrumentation. On .NET 8 the runtime creates the CLIENT span natively and without semantic-convention tags; the OpenTelemetry.Instrumentation.Http package adds them. On .NET Framework a CLIENT span exists only with that package, and whether it nests under the operation span there has not been verified.

Whenever `Activity.Current` is not null, the runtime may add trace-context headers to the request to the Fakturoid API. Once an operation span exists, `Activity.Current` is not null, so an app that never sent `traceparent` before, because nothing listened to `System.Net.Http` and no request activity was current, starts sending it. An app that already listens to `System.Net.Http` sends it today, and only the trace and parent ids change. The header goes out also when the sampler drops our span, with the sampled flag 0. What goes out depends on the runtime:

| Runtime | Headers | How to stop them |
|---|---|---|
| .NET 10 (both builds) | `traceparent` and `baggage`, when the handler chain has `HttpClient`'s diagnostics handler (`SocketsHttpHandler` or `HttpClientHandler`) and `System.Net.Http.EnableActivityPropagation` is not false | The process-wide or the per-handler opt-out below |
| .NET 8 and 9 | `traceparent`, and baggage as `Correlation-Context` with the default propagator, under the same two conditions | The same |
| .NET Framework | Nothing, unless something hooks `HttpWebRequest`: the `HttpHandlerDiagnosticListener` of System.Diagnostics.DiagnosticSource (DiagnosticListener `System.Net.Http.Desktop`, active once subscribed to) writes `traceparent`, `Request-Id` and `Correlation-Context` itself; OpenTelemetry.Instrumentation.Http writes what OpenTelemetry's propagator injects | OpenTelemetry's propagator (`Sdk.SetDefaultTextMapPropagator`). `DistributedContextPropagator.Current` does nothing here. |

The process-wide opt-out on .NET 8 and later is `DistributedContextPropagator.Current = DistributedContextPropagator.CreateNoOutputPropagator();`. `SocketsHttpHandler` copies it when the handler is created, so set it at startup, before the first call of the library and before any handler exists: the net10.0 build of the default transport builds its handler on first use and keeps it, so a later assignment never reaches it; the netstandard2.0 build (used on .NET 8, .NET 9 and .NET Framework) renews its handler every `ConnectionLifetime`, so a later assignment takes effect only after that. The per-handler opt-out is `SocketsHttpHandler.ActivityHeadersPropagator = null` on a transport you supply (an `HttpClient` over your own handler); the default transport cannot take it. A handler without a propagator also has no diagnostics handler in its chain, so it creates no `System.Net.Http` CLIENT span at all: you lose the spans below ours.

### Dependencies and binding redirects

The add-on depends on exactly the core of its own version, `[x.y.z]`, and, on .NET Standard 2.0, on `System.Diagnostics.DiagnosticSource` 9.0.4 (on .NET 10 it is part of the runtime and nothing is added). The packages that one needs are already part of System.Text.Json's, so no other package id appears. An app on OpenTelemetry.Api 1.14.0 or later already has a higher DiagnosticSource, and nothing changes for it. An app on OpenTelemetry.Api 1.10.0 to 1.13.1 resolves DiagnosticSource 9.0.0 to 9.0.3 and moves to 9.0.4; an app on 1.9.x, which resolves 8.0.0, takes a major step from 8 to 9. On .NET Framework the new assembly version needs a binding redirect: executables get it from the build, a web application takes it into `web.config` after the build warning, and a test project needs `AutoGenerateBindingRedirects`.

The event source of the Diagnostics section stays the zero-dependency log channel. It gained one event, `ObserverFailed`, written when an observer throws (the library catches the exception and goes on). Where `EventSourceSupport` is false (NativeAOT, and file-based apps by default) the event source is silent, and the observer still works.

## What is supported

Authentication: client credentials and the authorization code flow (chosen by the options or set with `OAuthFlow`), including refresh and revoke with or without a context (the static `RevokeRefreshTokenAsync`), a hand-over of a rotated refresh token (`OnRefreshTokenRotated`), the user and their accounts without an account name (`GetCurrentUserAsync`), the values Fakturoid's documentation shows for permissions and scopes, `FakturoidInvalidGrantException` when the token endpoint answers `invalid_grant`, and access tokens shared between contexts and processes (`IFakturoidAccessTokenCache`). Endpoints of Fakturoid API v3, by context member:

| Resource | Member of `FakturoidContext` | Operations |
| --- | --- | --- |
| Account | `GetAccountInfoAsync()` | read |
| Users | `Users` | `SelectAsync`, `SelectCurrentAsync` |
| Bank accounts | `BankAccounts` | `SelectAsync` |
| Number formats | `NumberFormats` | `SelectAsync` |
| Subjects | `Subjects` | `SelectAsync`, `SearchAsync`, `SelectSingleAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync` |
| Invoices (all document types) | `Invoices` | `SelectAsync`, `SearchAsync`, `SelectSingleAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `DownloadPdfAsync`, `DownloadAttachment`; actions `MarkAsSent`, `Cancel`, `UndoCancelAsync`, `LockAsync`, `UnlockAsync`, `MarkAsUncollectibleAsync`, `UndoUncollectibleAsync` |
| Invoice payments | `InvoicePayments` | `CreateAsync`, `DeleteAsync`, `CreateTaxDocumentAsync` |
| Invoice messages (e-mail) | `InvoiceMessage` | `SendAsync` |
| Expenses | `Expenses` | `SelectAsync`, `SearchAsync`, `SelectSingleAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `DownloadAttachmentAsync`, `LockAsync`, `UnlockAsync` |
| Expense payments | `ExpensePayments` | `CreateAsync`, `DeleteAsync` |
| Inbox files | `InboxFiles` | `SelectAsync`, `CreateAsync`, `SendToOcrAsync`, `DownloadAsync`, `DeleteAsync` |
| Inventory items | `InventoryItems` | `SelectAsync`, `SelectArchivedAsync`, `SelectLowQuantityAsync`, `SearchAsync`, `SelectSingleAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `ArchiveAsync`, `UnarchiveAsync` |
| Inventory moves | `InventoryMoves` | `SelectAsync`, `SelectSingleAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync` |
| Generators (templates) | `Generators` | `SelectAsync`, `SelectSingleAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync` |
| Recurring generators | `RecurringGenerators` | `SelectAsync`, `SelectSingleAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `PauseAsync`, `ActivateAsync` |
| Events | `Events` | `SelectAsync`, `SelectPaidAsync` (`events/paid`) |
| Todos | `Todos` | `SelectAsync`, `ToggleCompletion` |
| Webhooks | `Webhooks` | `SelectAsync`, `SelectSingleAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`, `SelectFailedDeliveriesAsync` |

Also: parsing of webhook deliveries (`FakturoidWebhookPayload`, event names in `FakturoidWebhookEvents`), the constant-time check of their Authorization header (`FakturoidWebhookPayload.VerifyAuthorizationHeader`) and the rate-limit state (`FakturoidContext.RateLimit`, `FakturoidRateLimitException`). The invoice model has the EET 2.0 fields (`Eet`, `EetStore`, `EetCashRegister`, read-only `EetRecords`); they carry the data the API returns, and the library implements no EET logic of its own.

## Migrating from 3.4

Version 3.5.0 adds API and changes two diagnostic outputs and one exception message. Nothing you call changes its signature, and the defaults of the options stay as they were (`OAuthFlow` is `Automatic`, `OnRefreshTokenRotated` is null).

* The event source writes the path template (`invoices/{id}.json`) in the `path` of its events instead of the concrete path, so the account name and the record IDs are no longer in it. Adjust filters that match a concrete path.
* The errors of the token, exchange and revoke calls carry no body and no `Errors`. `ErrorCode` is kept only when it is a plain code without a sent secret, otherwise it is null. `ErrorDescription` and the response headers have the sent secrets replaced by `***`.
* The `FormatException` that a create call throws after an answer without a usable id has a fixed message, with the original exception as its inner exception, instead of the text of the `Location` header. The inner exception can still hold the last segment of the `Location`, so log it with care.

## Migrating from 3.3

Version 3.4.0 renames the root namespace and the core assembly from `Altairis.Fakturoid.Client` to `Graspea.Fakturoid.Client`, so that the package id, the assembly and the namespace match. The package ids, the type and member names, the behaviour, the event source name and the names of the activity source, the meter and the telemetry attributes are the same. One value changes with the namespace: where the error type is the full name of an exception type, the `FakturoidException` of an answer below 400 (a redirect, which the library does not follow) is now `Graspea.Fakturoid.Client.FakturoidException`, both in the observer's `ErrorType` and in the add-on's `error.type`.

```diff
-using Altairis.Fakturoid.Client;
-using Altairis.Fakturoid.Client.Models;
-using Altairis.Fakturoid.Client.Proxies;
+using Graspea.Fakturoid.Client;
+using Graspea.Fakturoid.Client.Models;
+using Graspea.Fakturoid.Client.Proxies;
```

* Change the `using` directives and every fully qualified type name.
* Change strings that name the assembly or a type by namespace, such as binding redirects, `Type.GetType` names, serialized type names and reflection or DI configuration.
* Rebuild everything that references the library; the assembly name is part of every compiled reference. A library or package compiled against 3.3 or earlier fails at run time with `FileNotFoundException` for `Altairis.Fakturoid.Client` until it is rebuilt against 3.4.0.
* Upgrade `Graspea.Fakturoid.Client.OpenTelemetry` to 3.4.0 together with the core. NuGet accepts the 3.3.0 add-on next to core 3.4.0 without a warning, because the add-on depends on the core in its version or later, but the 3.3.0 add-on is compiled against the `Altairis.Fakturoid.Client` assembly and does not work with 3.4.0.
* Update queries and alerts that match the `error.type` (or observer `ErrorType`) value `Altairis.Fakturoid.Client.FakturoidException`.
* Users of 3.2.x follow the same steps, because 3.2.0 also used `Altairis.*` namespaces.
* The package can sit next to the original `Altairis.Fakturoid.Client` package, because neither the namespaces nor the assemblies clash.

## Migrating from Altairis.Fakturoid.Client 3.x

Compared with `Altairis.Fakturoid.Client` 3.1.0, the latest release of the original package:

* **Package.** Replace the package `Altairis.Fakturoid.Client` with `Graspea.Fakturoid.Client`. The namespaces and the assembly are named `Graspea.Fakturoid.Client` (`Altairis.*` in the original package), so change the `using` directives and fully qualified names, see Migrating from 3.3. The two packages can be referenced side by side.
* **Options.** A context is built from `FakturoidContextOptions` (account name, Client ID, Client Secret or `ClientSecretProvider`, refresh token, `UserAgent`, token cache, base address, timeouts, retries) and one of four constructors: options only, or with an `HttpClient`, an `HttpMessageHandler` or a `Func<HttpClient>`. The string constructor is gone, and so is the context's `ClientSecret` getter. `ExchangeAuthorizationCodeAsync` and `GetCurrentUserAsync` take the options too. The context implements `IDisposable`; only a context over a handler holds something to dispose.
* **Rebuild.** Every asynchronous method gained a last, optional `CancellationToken cancellationToken`, and `Invoices.SearchAsync` and `Events.SelectAsync(page, ...)` gained optional parameters. That is source compatible for callers but binary breaking, so rebuild everything that calls the library; a class that derives from a proxy, and a delegate bound to an old signature, need the new parameter.
* **Target frameworks.** .NET 10 and .NET Standard 2.0 (.NET Framework 4.6.2 and later, .NET 8 and 9).
* **Dependencies.** Newtonsoft.Json and Microsoft.AspNet.WebApi.Client are no longer used; System.Text.Json is the only dependency. The public `MimeTypes` class is gone.
* **Renamed and moved.** `RecurringGenerator` is now `FakturoidRecurringGenerator`. `Invoices.CreatePaymentAsync` and `Invoices.DeleteInvoicePaymentAsync` moved to `context.InvoicePayments` as `CreateAsync` and `DeleteAsync`.
* **Nullable members.** Value-type members of 13 models became nullable (`bool?`, `int?`, `decimal?`, `DateTime?`): the writable ones, which are now omitted from the request unless set, and read-only ones the API can return empty, such as invoice `PaidOn`, `SentAt` and `LockedAt`. Reading them needs `.Value`, `??` or a null check.
* **Defaults are no longer sent.** Members that 3.1.0 always sent with a default are now sent only when set: payment `Amount`, `MarkDocumentAsPaid`, `SendThankYouEmail` and `PaidOn` (3.1.0 filled in `DateTime.Today`); subject settings such as `HasDeliveryAddress`, `AresUpdate` and `SuggestionEnabled`; invoice `ClientHasDeliveryAddress`. So `new FakturoidInvoicePayment { PaidOn = d }` now sends only `paid_on`, and Fakturoid records the remaining amount and marks the document paid; 3.1.0 also sent `amount: 0` and `mark_document_as_paid: false`, a zero-amount payment that left the document unpaid. Set the members explicitly to keep the old behaviour (see Payments above). An update no longer resets what you did not set.
* **Create-only and read-only members.** Invoice `DocumentType`, `NumberFormatId` and `BankAccountId`, inventory item `Quantity` and inventory move `Direction` are not sent on update; read-only members are never sent.
* **Attachments.** Only the entries with `DataUrl` are sent; entries read from the API are never sent back, and a list without an entry with `DataUrl` is left out of the request. `DownloadAttachment` returns `null` when the server answers 204 instead of throwing, and `DownloadPdfAsync` no longer checks the content type of the response.
* **Search.** `Invoices.SearchAsync` takes `(string query = null, IEnumerable<string> tags = null)` and throws `ArgumentException` when neither is given. `Events.SelectAsync` takes an optional `subjectId`.
* **Errors.** `FakturoidException.Response` is gone; use `StatusCode`, `ResponseHeaders` and `ResponseBody`. The exception is no longer `[Serializable]`. HTTP 429 throws `FakturoidRateLimitException`, a subclass of `FakturoidException` with `RetryAfter`, and `FakturoidContext.RateLimit` exposes the last rate-limit headers. `FakturoidException.Errors` is filled for any error response with an `errors` object, `ErrorCode` and `ErrorDescription` are new, and `Message` appends the server's description. Failed OAuth token requests throw `FakturoidException` instead of `HttpRequestException`. `UpdateAsync` throws `ArgumentOutOfRangeException` when the `Id` of the object is below 1 instead of sending the request.
* **Serialization.** Requests and responses use System.Text.Json, and date-only attributes are sent as `yyyy-MM-dd`. If you relied on Newtonsoft behaviour, for example custom converters on the models, check it again.
* **Retries and timeouts.** The library now retries by itself (see Retries) and resends once after 401 with a new token; drop your own retry loop, or set `MaxRetries = 0`. A timeout throws `TimeoutException` instead of `TaskCanceledException`, and a cancelled call `OperationCanceledException` with your token.
* **User-Agent.** There is no default value; `UserAgent` is required, see the quick start.
* **HttpClient.** The library never changes an `HttpClient` you give it, and the `Authorization` header is set per request, never on the client's default headers. Without one, all contexts share one transport per process (see HttpClient and lifetime). Cookies are off and redirects are not followed.
* **Access tokens.** Contexts with the same credentials share their tokens within the process, one token request at a time. `IFakturoidAccessTokenCache.RemoveAsync` takes the refused access token, and `FakturoidCachedAccessToken.ExpiresAt` is the real expiry; with a cache, `GetAsync` runs before every attempt.

New in this package: expenses and expense payments, generators and recurring generators, inbox files, inventory items and moves, users, webhooks, invoice messages, `events/paid`, the authorization code flow and the current fields of the models. The [CHANGELOG](https://github.com/graspea/invoicing-fakturoid-api/blob/master/CHANGELOG.md) has the full list.

### From 2.x of the original library

Version 3 follows the new authentication and the changed logic of Fakturoid API v3. Beyond that, the interface is fully asynchronous (the synchronous methods are gone), the models are no longer called `JsonSomething` but `FakturoidSomething` (for example `FakturoidSubject`) and live in the `Graspea.Fakturoid.Client.Models` namespace, and their properties are in `PascalCase` instead of the API's `snake_case`.

## Versioning

The major version is the Fakturoid API version the library targets: 1.x for API v1, 2.x for v2, 3.x for v3. A change that breaks the library API can therefore arrive in a minor release; the [CHANGELOG](https://github.com/graspea/invoicing-fakturoid-api/blob/master/CHANGELOG.md) lists it under "Changed" or "Removed". The observer seam (`FakturoidContextOptions.Observer` with `FakturoidObserver` and its payload types) is the exception: within 3.x it changes only by additions. `Graspea.Fakturoid.Client.OpenTelemetry` is released together with the core, every tag with both packages at the same version. Releases are published to nuget.org only from a signed `v*` tag; [SECURITY.md](https://github.com/graspea/invoicing-fakturoid-api/blob/master/SECURITY.md) shows how to verify one.

## Documentation and contributing

* All public members have XML documentation, which shows up in IntelliSense. The [API reference](https://github.com/graspea/invoicing-fakturoid-api/blob/master/API-Reference.md) lists the public types and members, and the [API reference of the OpenTelemetry add-on](https://github.com/graspea/invoicing-fakturoid-api/blob/master/API-Reference-OpenTelemetry.md) those of the add-on.
* The [demo app](https://github.com/graspea/invoicing-fakturoid-api/tree/master/Graspea.Fakturoid.Client.DemoApp) is a runnable example. It works against the live API of the account you give it.
* Bugs and feature requests go to the [issues](https://github.com/graspea/invoicing-fakturoid-api/issues). [DEVELOPMENT.md](https://github.com/graspea/invoicing-fakturoid-api/blob/master/DEVELOPMENT.md) describes the build, the offline checks, the tests and the release; see also the [code of conduct](https://github.com/graspea/invoicing-fakturoid-api/blob/master/CODE_OF_CONDUCT.md).
* Report security problems privately as described in [SECURITY.md](https://github.com/graspea/invoicing-fakturoid-api/blob/master/SECURITY.md), not in public issues.

## License and credits

MIT, see [LICENSE](https://github.com/graspea/invoicing-fakturoid-api/blob/master/LICENSE). The library was originally developed by [Michal A. Valášek](https://github.com/ridercz) (Altairis) as [Fakturoid-API](https://github.com/ridercz/Fakturoid-API); this fork is maintained by GRASPEA s.r.o., and the license keeps the original copyright notice.
