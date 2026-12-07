# Changelog

All notable changes to this project are documented in this file. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). The major version is the Fakturoid API version the library targets (3.x = API v3), so a release that breaks the library API can be a minor one; such changes are listed under Changed and Removed.

## [3.5.0] - 2026-12-07

Both packages carry this version.

### Added

- `Graspea.Fakturoid.Client`:
  - `FakturoidContextOptions.OAuthFlow` and the enum `FakturoidOAuthFlow` (`Automatic`, `ClientCredentials`, `AuthorizationCode`): with an explicit flow, a missing or an unexpected refresh token throws `ArgumentException` before any request. The default, `Automatic`, keeps the earlier behaviour: a refresh token selects the authorization code flow, none the client credentials flow.
  - Static `FakturoidContext.RevokeRefreshTokenAsync(FakturoidContextOptions, HttpClient, CancellationToken)`: revokes a refresh token without a context and without an account name, and forgets the access token of these credentials as the instance method does.
  - `FakturoidContextOptions.OnRefreshTokenRotated`, `FakturoidRefreshTokenRotation` and `FakturoidRefreshTokenHandoverException`: hand a refresh token that the answer to a refresh carries, when it is not blank and differs from the one sent, to the application. Fakturoid's documented refresh response contains no refresh token; this is a safeguard. The call that led the token request awaits the function after the access token is stored, so the other calls never wait for it; when it throws, that call throws `FakturoidRefreshTokenHandoverException`. Without the function the behaviour is unchanged.
  - `FakturoidTokenRequest.RefreshTokenRotated` for observers, and the `ErrorType` value `refresh_token_handover`.
  - `Models.FakturoidUserPermissions` (`owner`, `read`) and `Models.FakturoidAllowedScopes` (`invoices`, `expenses`, `reports`): the values Fakturoid's documentation shows, not exhaustive. The properties stay strings.

### Changed

- The `path` of the event source events is the operation template, such as `invoices/{id}.json` or `oauth/token`, instead of the concrete path. The account name and the record IDs are no longer written; the query never was.
- For an error answer of the token request, the authorization-code exchange and the revoke call (static and instance), `ResponseBody` is null and `Errors` is empty, because the raw answer can repeat what was sent. `ErrorCode` is kept only when it is 1 to 64 letters, digits, underscores, dots or hyphens and holds no sent secret. `ErrorDescription` has the client secret, the refresh token, the authorization code and the Basic header value replaced with `***`, and is `***` whole if one is still found after percent-decoding. A response header value that holds one is replaced whole, and a header whose name holds one is left out. `Message` is the status followed by the masked `ErrorDescription`. Other endpoints are unchanged.
- `Graspea.Fakturoid.Client.OpenTelemetry` now depends on exactly the same version of `Graspea.Fakturoid.Client`, `[x.y.z]`, instead of that version or later. The two packages are always released together with one version. Upgrade both together: with only the core upgraded, NuGet warns with NU1608, and with an older core it fails with NU1605. CI and the release fail when the versions or the exact dependency differ.

### Fixed

- `FakturoidException.Errors` is never null, as documented, also for an exception made with a constructor that takes a message.
- The `FormatException` after a create answer without a usable id: its message no longer holds the `Location` of the answer (the account name and an ID). The message is fixed and the original exception is its inner exception.
- Documentation: statements about Fakturoid that its documentation does not make (rotation of refresh tokens, the causes of `invalid_grant` and `invalid_client`, the user returned for client credentials, the accounts a token serves) are replaced by documented facts or by the behaviour of the library, with links to Fakturoid's documentation. The telemetry pages now say exactly what the event source and the `HttpClient` spans record, and the add-on README says that `url.full` holds the account name and the record IDs. The Errors section says that the exception text is the server's.

## [3.4.0] - 2026-12-06

Both packages carry this version.

### Changed

- Breaking: the root namespace and the core assembly are now `Graspea.Fakturoid.Client`, matching the package id, instead of `Altairis.Fakturoid.Client`. The namespaces `.Models` and `.Proxies` are renamed the same way, and so are the projects, the solution and the test, demo and purge projects of the repository. Package ids, type and member names, behaviour, the event source name, the activity source and meter names and the telemetry names are unchanged; the only value that changes is the exception type name in `ErrorType` and `error.type` for an answer below 400, now `Graspea.Fakturoid.Client.FakturoidException`. Package validation no longer compares with a baseline in this release; 3.4.0 becomes the baseline of the next one.

### Migration

- Replace `using Altairis.Fakturoid.Client;` with `using Graspea.Fakturoid.Client;`, and the same for `.Models` and `.Proxies`; change fully qualified type names, and strings that name the assembly, such as binding redirects or `Type.GetType` names. Rebuild what references the library. Upgrade `Graspea.Fakturoid.Client.OpenTelemetry` to 3.4.0 together with the core; the 3.3.0 add-on restores against core 3.4.0 without a warning but does not work with it, and a package built against 3.3 or earlier must be rebuilt against 3.4.0. Update queries and alerts that match the `error.type` value `Altairis.Fakturoid.Client.FakturoidException`. The package can sit next to the original `Altairis.Fakturoid.Client` package. See the README.

## [3.3.0] - 2026-12-06

Both packages carry this version.

### Added

- `Graspea.Fakturoid.Client`:
  - `FakturoidContextOptions.Observer` and the abstract `FakturoidObserver`, with the payload types `FakturoidOperation`, `FakturoidRetry`, `FakturoidTokenRequest` and `FakturoidTokenCacheFailure`: callbacks for operations, retries, token requests and failures of the token cache. The string properties of the payloads carry operation templates and fixed values, no secrets and no IDs (`AccountName` is the account slug); `Error` is the caller's exception. Within 3.x they change only by additions. Without an observer, behaviour is unchanged and the dependencies are unchanged.
  - The event `ObserverFailed` of the event source, written when an observer throws; the library catches the exception and goes on.
- `Graspea.Fakturoid.Client.OpenTelemetry` (new package, same version as the core):
  - `UseOpenTelemetry()` for `FakturoidContextOptions`, `FakturoidTelemetryOptions` (`RecordAccountName`, off by default, operation spans only) and the constants `FakturoidTelemetry.SourceName` and `MeterName`.
  - One span per operation and per token request an operation leads, and the instruments `fakturoid.client.operation.duration`, `fakturoid.client.operation.retries`, `fakturoid.client.token.request.duration` and `fakturoid.client.token_cache.errors`. Opt-in, with no dependency on an OpenTelemetry package.
  - `System.Diagnostics.DiagnosticSource` 9.0.4 as a dependency on .NET Standard 2.0; on .NET 10 it is part of the runtime. The dependencies of the core are unchanged. See the OpenTelemetry section of the README for what is recorded and what is not, and for the trace-context headers `HttpClient` sends while a span is current.

## [3.2.0] - 2026-12-06

First release of the package under the id `Graspea.Fakturoid.Client`. It is a fork of `Altairis.Fakturoid.Client`, maintained by GRASPEA s.r.o., and is compared here with that package's latest release, 3.1.0. The assembly name and the namespaces are unchanged; remove the old package when you switch, because both define the same types. See the migration section of the README.

### Added

- Resources: expenses and expense payments, generators and recurring generators (including pause and activate), inbox files, inventory items and inventory moves, users, webhooks (including failed deliveries), invoice messages and invoice payments as `context.InvoiceMessage` and `context.InvoicePayments`, and `events/paid`.
- `FakturoidContextOptions`, the settings of a connection: account name, Client ID, Client Secret or `ClientSecretProvider` (called before every attempt, so a rotated secret needs no new context), refresh token, `UserAgent`, token cache, base address, timeouts, retries and the connection settings of the default transport. A context copies them when it is created.
- Four constructors of `FakturoidContext`: options only (the default transport), or with an `HttpClient`, an `HttpMessageHandler`, or a `Func<HttpClient>` that is called once per operation, for `IHttpClientFactory`. The Authorization header, the User-Agent and the account are set on each request, never on the client, so a supplied `HttpClient` is never changed and can serve all tenants at once.
- OAuth 2 Authorization Code Flow: `GetAuthorizationUrl`, `ExchangeAuthorizationCodeAsync` and `RevokeRefreshTokenAsync`, with the refresh token in the options. `GetAccessTokenAsync` returns the current access token, its expiry and its type.
- Account discovery: `FakturoidContext.GetCurrentUserAsync(options, ...)` returns the user and the accounts they can access without an account name, right after the code exchange, or for the API user of the client credentials when the options have no refresh token.
- `FakturoidInvalidGrantException`, a subclass of `FakturoidException`, thrown when the token endpoint rejects the grant (`invalid_grant`: a revoked refresh token, an expired or used authorization code), so that an application can mark the connection as disconnected.
- Access tokens are shared by all contexts of the process per set of credentials, with one token request at a time, and renewed five minutes before they expire. After an HTTP 401 from the API the context drops the token and resends the request once with a new one, also when the 401 answers a resend by a retry layer of the host that carried the token the library attached (which had at least five minutes left).
- `IFakturoidAccessTokenCache` and the option `AccessTokenCache`: contexts and processes share access tokens through a cache the application implements, for example over a database table. The keys hold no secret in clear; for a base address other than the production one it is part of the key. `GetAsync` runs before every attempt, `SetAsync` stores each new token, and `RemoveAsync(key, accessToken, ...)` gets the refused token, so that an implementation can keep a newer one; a database does it in one conditional `DELETE`. `FakturoidCachedAccessToken.ExpiresAt` is the expiry the server reported. Every method gets a token of the call, and a cancellation of the call is not swallowed. A method that throws otherwise does not fail the call: the library keeps the token it has just obtained in memory while the cache returns none, and reports the failure on its event source.
- `FakturoidWebhookPayload.VerifyAuthorizationHeader` checks the Authorization header of a webhook delivery against the webhook's `AuthHeader` in constant time.
- Rate limiting: `FakturoidContext.RateLimit` holds the state from the most recent response with rate-limit headers; an HTTP 429 response that is not retried throws `FakturoidRateLimitException`, whose `RetryAfter` is the wait the server asked for.
- Retries: up to `MaxRetries` (3) resends after 429 for every method, and after 408, 500, 502, 503, 504, a failure without a response or an attempt timeout for GET, PUT and DELETE; for POST and PATCH only with the option `FakturoidContextOptions.AllowWriteRetries` (off by default, copied when the context is created; a host that wants both uses a second context, which shares the transport and the tokens). The token request follows the retry table of the call that needs it. The wait is `Retry-After`, the reset of the rate-limit window on 429, or an exponential back-off from `RetryBaseDelay` (1 s) with jitter, at most `MaxRetryDelay` (60 s); a longer wait the server asks for throws at once. `MaxRetries = 0` sends each request once, for applications with a retry handler of their own.
- Timeouts: `AttemptTimeout` (30 s) bounds one request and `OperationTimeout` (100 s) the whole call with its retries; a download is covered whole by `OperationTimeout`, including the copy into the caller's stream, and a single stalled read is still bounded by `AttemptTimeout`. Either throws `TimeoutException`, which names it.
- Cancellation: every asynchronous method takes an optional `CancellationToken` as its last parameter, which also ends a token request, a wait before a retry and a download.
- The default transport: one per process, created on first use. It opens new connections after `ConnectionLifetime` (5 minutes), so a changed DNS record is followed, allows `MaxConnectionsPerServer` connections to the API host (20 on current .NET), sends no cookies and follows no redirects.
- Downloads into a `Stream`: `Invoices.DownloadPdfAsync`, `Invoices.DownloadAttachment`, `Expenses.DownloadAttachmentAsync` and `InboxFiles.DownloadAsync` have overloads that write the content into a stream of the caller and return `false` for 204.
- Diagnostics: the event source `Graspea-Fakturoid-Client` reports requests, retries, failed calls and token events, without headers, bodies, tokens or secrets.
- `FakturoidException.StatusCode` and `ResponseHeaders`, which keep the status and the headers of the response after it is disposed.
- A build for .NET 10 next to the one for .NET Standard 2.0.
- Webhook payload parsing (`FakturoidWebhookPayload`, `FakturoidWebhookEvents`).
- Invoice fields of the current API, including EET 2.0 data (`Eet`, `EetStore`, `EetCashRegister`, read-only `EetRecords`), `QrPayment`, `RoundingAdjustment` and `Theme`; subject, account, generator and expense fields; retail prices of inventory items.
- `Invoices.SearchAsync` accepts tags; `Events.SelectAsync` accepts a subject id.
- `FakturoidException.ErrorCode` and `ErrorDescription`, from error bodies such as `{ "error": ..., "error_description": ... }`.
- An offline self-check of request serialization (`Checks/serialization-check.cs`) and acceptance tests of the transport, authentication, retries, timeouts, cancellation and logging against local servers (`Altairis.Fakturoid.Client.Tests`), run by CI on Linux and, for .NET Framework 4.6.2 and 4.8, on Windows.

### Changed

- `FakturoidContext` is built from `FakturoidContextOptions` with one of the constructors above; the constructor with strings is gone. `ExchangeAuthorizationCodeAsync` and `GetCurrentUserAsync` take the options too and ignore their account name. The context implements `IDisposable`.
- Every asynchronous method has a last parameter `CancellationToken cancellationToken = default`. Callers only need to rebuild; a class that overrides such a method and a delegate bound to an old signature need the new parameter.
- The library retries by default (see Retries under Added): up to 3 resends, POST and PATCH after a failure only with `AllowWriteRetries` in the options, and one resend with a new access token after an HTTP 401; set `MaxRetries = 0` to keep a retry layer of your own. It times out by itself: a timeout throws `TimeoutException` instead of `TaskCanceledException`, and a call the caller cancelled throws `OperationCanceledException` with the caller's token.
- Contexts no longer hold access tokens of their own: without a cache they are shared in the process per set of credentials, with one token request at a time.
- Without a transport of their own, all contexts and static calls share the default transport. `ConnectionLifetime` and `MaxConnectionsPerServer` are therefore process-wide: the first use sets them, and a later context or call with other values throws `ArgumentException`. On .NET Framework a `MaxConnectionsPerServer` that is set applies to all code of the process that calls the API host (in an app that targets 4.6.1 to 4.7.1, until another `HttpClientHandler` calls that host).
- No cookies are kept, and a redirect is not followed: a 3xx answer throws `FakturoidException`. The protected helpers of `FakturoidEntityProxy` throw `ArgumentException` for an absolute URI outside the configured base address.
- The package id is `Graspea.Fakturoid.Client`; authors GRASPEA. The repository and project URLs point to `graspea/invoicing-fakturoid-api`, and the original copyright notice is kept.
- JSON is handled by System.Text.Json; Newtonsoft.Json and Microsoft.AspNet.WebApi.Client are no longer dependencies. Date-only attributes are sent as `yyyy-MM-dd`.
- Value-type members of the models are nullable: the writable ones, which are omitted from the request unless set, so the server defaults apply, and read-only ones the API can return empty (for example invoice `PaidOn`, `SentAt` and `LockedAt`); reading them needs `.Value`, `??` or a null check. Members that 3.1.0 always sent with a default (payment `Amount`, `MarkDocumentAsPaid`, `SendThankYouEmail`, `PaidOn`; subject settings such as `HasDeliveryAddress`, `AresUpdate` and `SuggestionEnabled`; invoice `ClientHasDeliveryAddress`) are now sent only when set.
- Create-only members are not sent on update, read-only members are never sent, and of the attachments only the entries with `DataUrl` are sent (`filename` and `data_url`); entries read from the API are never sent, and without an entry with `DataUrl` the `attachments` member is left out.
- `Invoices.CreatePaymentAsync` and `Invoices.DeleteInvoicePaymentAsync` moved to `context.InvoicePayments` as `CreateAsync` and `DeleteAsync`.
- `RecurringGenerator` was renamed to `FakturoidRecurringGenerator`.
- `Invoices.SearchAsync` takes `(string query = null, IEnumerable<string> tags = null)` and throws `ArgumentException` when neither is given.
- Errors: HTTP 429 throws `FakturoidRateLimitException` (a subclass of `FakturoidException`); `Message` appends the server's error description; failed OAuth token requests throw `FakturoidException` instead of `HttpRequestException`, and a rejected grant throws `FakturoidInvalidGrantException`; a failure without a response throws `HttpRequestException` or `IOException` unwrapped.
- `UpdateAsync` throws `ArgumentOutOfRangeException` before any request when the `Id` of the object is below 1 (for inventory moves, the move's `Id`); 3.1.0 sent the update of a subject or an invoice without `Id` to `.../0.json`.
- `DownloadPdfAsync` no longer checks the content type.
- `UserAgent` is required: printable ASCII of the form `name (contact e-mail)`, because Fakturoid requires the caller's application name and technical contact (`YourAppName (admin@contact.com)`). There is no default value, and the constructor throws `ArgumentException` without it.
- The EET fields are data only: the library returns what the API sends and implements no EET logic.

### Removed

- The public `MimeTypes` class.
- `FakturoidContext.ClientSecret`.
- `FakturoidException.Response`, the constructor that takes an `HttpResponseMessage`, the serialization constructor, `GetObjectData` and `[Serializable]`; use `StatusCode`, `ResponseHeaders` and `ResponseBody`.

### Fixed

- An update no longer resets members you did not set: 3.1.0 sent defaults for them (for example a subject update reset the delivery-address, ARES and suggestion settings).
- Downloading an attachment no longer throws when the server answers 204; it returns `null`.
- `FakturoidException.Errors` is filled for any error response that has an `errors` object, not only for validation errors.
