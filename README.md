# Graspea.Fakturoid.Client

[![NuGet](https://img.shields.io/nuget/v/Graspea.Fakturoid.Client?label=nuget)](https://www.nuget.org/packages/Graspea.Fakturoid.Client)
[![CI](https://img.shields.io/github/actions/workflow/status/graspea/invoicing-fakturoid-api/ci.yml?branch=master&label=ci)](https://github.com/graspea/invoicing-fakturoid-api/actions/workflows/ci.yml)

Unofficial .NET client for the API v3 of [Fakturoid](https://www.fakturoid.cz), the Czech online invoicing and accounting service. It targets .NET Standard 2.0, so it runs on current .NET and on .NET Framework, its only dependency is System.Text.Json, and every call is asynchronous. This project has no official relation to Fakturoid or its owner, and the original author of the library is not involved in this fork.

It is a fork of [Fakturoid-API](https://github.com/ridercz/Fakturoid-API) (the `Altairis.Fakturoid.Client` package) by [Michal A. Valášek](https://github.com/ridercz) of Altairis, maintained by GRASPEA s.r.o. under a new package id. The namespaces and the assembly name are unchanged; see the migration section below.

## Install

```shell
dotnet add package Graspea.Fakturoid.Client
```

The types live in `Altairis.Fakturoid.Client` (the context and the exceptions), `Altairis.Fakturoid.Client.Models` (the models) and `Altairis.Fakturoid.Client.Proxies` (the resource proxies and the filter enums). If your project references the package `Altairis.Fakturoid.Client`, remove it: both packages define the same types.

## Quick start

You need the account name (the slug in `https://app.fakturoid.cz/<slug>/...`) and the Client ID and Client Secret from Settings → User account in Fakturoid. Fakturoid also requires every request to carry a `User-Agent` with your application name and a technical contact, `YourAppName (admin@example.com)`, and rejects requests without it. The library's default carries no contact, so always pass your own.

```csharp
using Altairis.Fakturoid.Client;
using Altairis.Fakturoid.Client.Models;

var context = new FakturoidContext(
	accountName: "your-account",
	clientId: "your-client-id",
	clientSecret: "your-client-secret",
	userAgent: "YourAppName (admin@example.com)");

var account = await context.GetAccountInfoAsync();
Console.WriteLine($"Connected to {account.Name}");

foreach (FakturoidSubject subject in await context.Subjects.SelectAsync(page: 1)) {
	Console.WriteLine($"{subject.Id}: {subject.Name}");
}
```

The context gets an OAuth access token on the first call and renews it after two thirds of its lifetime. Each resource has a proxy on the context (`context.Subjects`, `context.Invoices`, ...); see the list of supported endpoints below. The other examples in this README assume the two `using` directives and the `context` of this one, in a current .NET project (implicit usings, top-level `await`).

## Authentication

### Client credentials

Use it for your own account: scripts and your own services. Pass the Client ID and Client Secret from Settings → User account to the constructor, as in the quick start. Fakturoid does not recommend this flow for apps that work with other people's accounts and may revoke access of such an integration.

### Authorization code flow

Use it when users connect their own Fakturoid accounts to your app. Create the integration in Fakturoid under Settings → Connect other apps → OAuth 2 for app developers; it gives you a Client ID and a Client Secret, and you register your redirect URI there.

```csharp
const string clientId = "your-client-id";
const string clientSecret = "your-client-secret";
const string userAgent = "YourAppName (admin@example.com)";
const string redirectUri = "https://example.com/fakturoid/callback";

// 1. Send the user to this URL. Keep `state` (for example in the session) to compare it on the callback.
string GetLoginUrl(string state) => FakturoidContext.GetAuthorizationUrl(clientId, redirectUri, state);

// 2. On the redirect URI, after checking `state`, exchange the code within 5 minutes.
async Task<string> ExchangeCodeAsync(string code) {
	FakturoidAccessToken token = await FakturoidContext.ExchangeAuthorizationCodeAsync(clientId, clientSecret, code, redirectUri, userAgent);
	return token.RefreshToken; // store it securely; it is valid until revoked
}

// 3. Work with the account: the context gets access tokens from the refresh token.
FakturoidContext Connect(string accountName, string refreshToken) =>
	new FakturoidContext(accountName, clientId, clientSecret, userAgent, refreshToken: refreshToken);
```

`GetAuthorizationUrl` builds the address from `FakturoidContext.AUTHORIZATION_URL`; the token and revoke endpoints are `FakturoidContext.ACCESS_TOKEN_URL` and `FakturoidContext.REVOKE_TOKEN_URL`. `ExchangeAuthorizationCodeAsync` is static, so it takes the `userAgent` (and optionally an `httpClient`) itself. A context created with `refreshToken` uses the authorization code flow; without it, client credentials.

After the code exchange the account slug is not known yet. Read it from `Users.SelectCurrentAsync()`, which does not depend on the account name of the context, so any non-empty placeholder works there. `Connect` is the function above and `refreshToken` the value that `ExchangeCodeAsync` returned.

```csharp
// The accounts the user can access. Any non-empty account name works for the user endpoint.
var lookup = Connect("placeholder", refreshToken);
var user = await lookup.Users.SelectCurrentAsync();
foreach (var userAccount in user.Accounts) {
	Console.WriteLine($"{userAccount.Slug}: {userAccount.Name}");
}

// Work with the chosen account.
var userContext = Connect(user.Accounts[0].Slug, refreshToken);

// Disconnect: Fakturoid deletes the refresh token and its access tokens.
await userContext.RevokeRefreshTokenAsync();
```

`RevokeRefreshTokenAsync` throws `InvalidOperationException` on a context without a refresh token. If you need to call an endpoint yourself, `GetAccessTokenAsync()` returns the current access token and its type, renewing it first when needed.

## HttpClient and lifetime

Keep a context for as long as you work with the account: it holds the access token, and every new context requests a new one on its first call. Without the `httpClient` argument the context creates one `HttpClient` and uses it for its whole lifetime.

If you pass `httpClient`, give every context its own instance that has not sent a request yet. The constructor sets the client's `BaseAddress` to the account's API URL and adds `User-Agent` and `Accept: application/json` to its `DefaultRequestHeaders`, so do not set these yourself or share the instance with another context. Per request the library sets only the `Authorization` header, on the request message and never on the client, plus the JSON content type of request bodies. Token requests go through the same client with their own Basic authorization.

`IHttpClientFactory.CreateClient` returns a new `HttpClient` on every call while the factory pools the handlers behind them, so it fits, for example with one context per connected account. A client kept by a long-lived context keeps its handler too, so the factory's handler rotation does not apply to it. Outside ASP.NET Core, `AddHttpClient` comes from the `Microsoft.Extensions.Http` package (`services` is your `IServiceCollection`):

```csharp
using Microsoft.Extensions.DependencyInjection;

// Configure the handler, timeout or logging here, but not BaseAddress or default headers.
services.AddHttpClient("fakturoid", client => client.Timeout = TimeSpan.FromSeconds(30));

// Later, one context per account:
FakturoidContext CreateContext(IHttpClientFactory factory, string accountName, string refreshToken) =>
	new FakturoidContext(accountName, "your-client-id", "your-client-secret",
		userAgent: "YourAppName (admin@example.com)",
		httpClient: factory.CreateClient("fakturoid"),
		refreshToken: refreshToken);
```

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

### Listing, paging and search

Every listing of a paged endpoint has two overloads. Without `page` it requests page after page (40 records each) until an empty one and returns them all; with `page` (1-based) it returns one page. Each page is one request and counts towards the rate limit, and a record changed while the pages are read can appear twice.

```csharp
using Altairis.Fakturoid.Client.Proxies; // InvoiceStatusCondition, InvoiceTypeCondition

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
	if (authorizationHeader != "Bearer your-random-secret") throw new UnauthorizedAccessException();

	var payload = FakturoidWebhookPayload.Parse(requestBody);
	if (payload.EventName == FakturoidWebhookEvents.InvoicePaid) {
		var paidInvoice = payload.GetBodyObject<FakturoidInvoice>("invoice");
		var payment = payload.GetBodyObject<FakturoidInvoicePayment>("payment");
		Console.WriteLine($"{paidInvoice.Number} paid: {payment?.Amount} {paidInvoice.Currency}");
	}
}
```

Failed deliveries are retried, so deduplicate by the `Idempotency-Key` header of the request. Deliveries that failed every retry are listed by `context.Webhooks.SelectFailedDeliveriesAsync(uuid)`, where `uuid` is the webhook's `FailedDeliveriesUuid`.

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

* `null` means "not sent". The writable value-type members are nullable (`bool?`, `int?`, `decimal?`, `DateTime?`), so an unset member takes the server default on create and keeps the stored value on update. A member cannot be set to JSON `null` through the models; an empty list is sent as `[]` (except `Attachments`, which is not sent when empty).
* Read-only members (`Id`, `CreatedAt`, `UpdatedAt`, totals, `Status`, URLs, ...) are never sent. Create-only members are sent by `CreateAsync` only: invoice `DocumentType`, `NumberFormatId` and `BankAccountId`, inventory item `Quantity`, inventory move `Direction`.
* `UpdateAsync` sends a PATCH with every non-null writable member; nothing tracks which members you changed. `Id` only selects the record. To change one attribute, send a new object with `Id` and that attribute; an object read from the API sends all its writable values back.
* Lines: a line without `Id` is added, a line with `Id` is changed, and a line with `Id` and `Destroy = true` is removed. Send the `Id` of an existing line, or Fakturoid adds the line again.
* Attachments: the list is sent only when at least one entry carries `DataUrl`, and then the whole list goes out; entries read from the API are sent as empty objects. To add a file to an existing invoice or expense, send a new list with only the new attachment; do not append to the list of a fetched object.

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

Every unsuccessful response throws `FakturoidException`, also when a token request fails (for example a wrong client secret or a revoked refresh token). It carries:

* `Response`, the `HttpResponseMessage`, with the status code in `Response.StatusCode`, and `ResponseBody`, the raw body;
* `Errors`, the validation errors as attribute and message pairs (`KeyValuePair<string, string>`), filled whenever the body has an `errors` object (typically with 422) and never null;
* `ErrorCode` and `ErrorDescription`, from bodies such as `{ "error": "forbidden", "error_description": "..." }` (for example 403 for a locked document or an invoice that is already paid);
* `Message`, the status code followed by the server's description when there is one.

HTTP 429 throws `FakturoidRateLimitException`, a subclass with the rate-limit state of that response: `RateLimit`, `PolicyQuantity` and `PolicyInterval` (the quota per window), `RemainingQuantity`, and `RemainingInterval` (seconds until the window resets). `context.RateLimit` holds the same state from the most recent response that carried the headers, or `null` before one did. Fakturoid answers 503 during maintenance (and some search endpoints when they are busy), and 402 when the account is blocked because of an overdue invoice from Fakturoid. Network failures and timeouts are not wrapped (`HttpRequestException`, `TaskCanceledException`), and invalid arguments, such as an id parameter below 1, throw `ArgumentException` or its subclasses before any request. `UpdateAsync` does not check the `Id` of the object you pass (webhooks excepted), so an object without `Id` is sent to `.../0.json`.

```csharp
try {
	await context.Invoices.LockAsync(invoiceId);
} catch (FakturoidRateLimitException ex) {
	Console.WriteLine($"Rate limit reached, retry in {ex.RemainingInterval} s");
} catch (FakturoidException ex) {
	Console.WriteLine($"{ex.Message} ({ex.ErrorCode})");
	foreach (var error in ex.Errors) Console.WriteLine($"  {error.Key}: {error.Value}");
}
```

The library never retries or waits by itself. Retry 429 after `RemainingInterval` and 503 with a growing delay, for example:

```csharp
static async Task<T> WithRetryAsync<T>(Func<Task<T>> call, int maxAttempts = 5) {
	for (var attempt = 1; ; attempt++) {
		try {
			return await call();
		} catch (FakturoidRateLimitException ex) when (attempt < maxAttempts) {
			await Task.Delay(TimeSpan.FromSeconds(ex.RemainingInterval ?? 60));
		} catch (FakturoidException ex) when (attempt < maxAttempts && (int?)ex.Response?.StatusCode == 503) {
			await Task.Delay(TimeSpan.FromSeconds(10 * attempt));
		}
	}
}

var page = await WithRetryAsync(() => context.Invoices.SelectAsync(page: 1));
```

Do not retry a create blindly after a timeout or a 5xx other than 503: the record may exist already. Give records a `CustomId` and look them up before you create them again.

## What is supported

Authentication: client credentials and the authorization code flow, including refresh and revoke. Endpoints of Fakturoid API v3, by context member:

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

Also: parsing of webhook deliveries (`FakturoidWebhookPayload`, event names in `FakturoidWebhookEvents`) and the rate-limit state (`FakturoidContext.RateLimit`, `FakturoidRateLimitException`). The invoice model has the EET 2.0 fields (`Eet`, `EetStore`, `EetCashRegister`, read-only `EetRecords`); they carry the data the API returns, and the library implements no EET logic of its own.

## Migrating from Altairis.Fakturoid.Client 3.x

Compared with `Altairis.Fakturoid.Client` 3.1.0, the latest release of the original package:

* **Package.** Replace the package `Altairis.Fakturoid.Client` with `Graspea.Fakturoid.Client` and do not reference both. The namespaces and the assembly name are unchanged, so `using` directives need no edit.
* **Rebuild.** The constructor of `FakturoidContext`, `Invoices.SearchAsync` and `Events.SelectAsync(page, ...)` gained optional parameters. That is source compatible but binary breaking, so rebuild everything that calls the library.
* **Dependencies.** Newtonsoft.Json and Microsoft.AspNet.WebApi.Client are no longer used; System.Text.Json is the only dependency. The public `MimeTypes` class is gone.
* **Renamed and moved.** `RecurringGenerator` is now `FakturoidRecurringGenerator`. `Invoices.CreatePaymentAsync` and `Invoices.DeleteInvoicePaymentAsync` moved to `context.InvoicePayments` as `CreateAsync` and `DeleteAsync`.
* **Nullable members.** Value-type members of 13 models became nullable (`bool?`, `int?`, `decimal?`, `DateTime?`): the writable ones, which are now omitted from the request unless set, and read-only ones the API can return empty, such as invoice `PaidOn`, `SentAt` and `LockedAt`. Reading them needs `.Value`, `??` or a null check.
* **Defaults are no longer sent.** Members that 3.1.0 always sent with a default are now sent only when set: payment `Amount`, `MarkDocumentAsPaid`, `SendThankYouEmail` and `PaidOn` (3.1.0 filled in `DateTime.Today`); subject settings such as `HasDeliveryAddress`, `AresUpdate` and `SuggestionEnabled`; invoice `ClientHasDeliveryAddress`. So `new FakturoidInvoicePayment { PaidOn = d }` now sends only `paid_on`, and Fakturoid records the remaining amount and marks the document paid; 3.1.0 also sent `amount: 0` and `mark_document_as_paid: false`, a zero-amount payment that left the document unpaid. Set the members explicitly to keep the old behaviour (see Payments above). An update no longer resets what you did not set.
* **Create-only and read-only members.** Invoice `DocumentType`, `NumberFormatId` and `BankAccountId`, inventory item `Quantity` and inventory move `Direction` are not sent on update; read-only members are never sent.
* **Attachments** are sent only when at least one carries `DataUrl`; a list read from the API and left unchanged is not sent back. `DownloadAttachment` returns `null` when the server answers 204 instead of throwing, and `DownloadPdfAsync` no longer checks the content type of the response.
* **Search.** `Invoices.SearchAsync` takes `(string query = null, IEnumerable<string> tags = null)` and throws `ArgumentException` when neither is given. `Events.SelectAsync` takes an optional `subjectId`.
* **Errors.** HTTP 429 throws `FakturoidRateLimitException`, a subclass of `FakturoidException`, and `FakturoidContext.RateLimit` exposes the last rate-limit headers. `FakturoidException.Errors` is filled for any error response with an `errors` object, `ErrorCode` and `ErrorDescription` are new, and `Message` appends the server's description. Failed OAuth token requests throw `FakturoidException` instead of `HttpRequestException`.
* **Serialization.** Requests and responses use System.Text.Json, and date-only attributes are sent as `yyyy-MM-dd`. If you relied on Newtonsoft behaviour, for example custom converters on the models, check it again.
* **User-Agent.** The default value no longer contains a contact e-mail; pass your own, see the quick start.
* **HttpClient.** The constructor takes an optional `HttpClient`, and the `Authorization` header is set per request, never on the client's default headers.

New in this package: expenses and expense payments, generators and recurring generators, inbox files, inventory items and moves, users, webhooks, invoice messages, `events/paid`, the authorization code flow and the current fields of the models. The [CHANGELOG](https://github.com/graspea/invoicing-fakturoid-api/blob/master/CHANGELOG.md) has the full list.

### From 2.x of the original library

Version 3 follows the new authentication and the changed logic of Fakturoid API v3. Beyond that, the interface is fully asynchronous (the synchronous methods are gone), the models are no longer called `JsonSomething` but `FakturoidSomething` (for example `FakturoidSubject`) and live in the `Altairis.Fakturoid.Client.Models` namespace, and their properties are in `PascalCase` instead of the API's `snake_case`.

## Versioning

The major version is the Fakturoid API version the library targets: 1.x for API v1, 2.x for v2, 3.x for v3. A change that breaks the library API can therefore arrive in a minor release; the [CHANGELOG](https://github.com/graspea/invoicing-fakturoid-api/blob/master/CHANGELOG.md) lists it under "Changed" or "Removed". Releases are published to nuget.org only from a signed `v*` tag; [SECURITY.md](https://github.com/graspea/invoicing-fakturoid-api/blob/master/SECURITY.md) shows how to verify one.

## Documentation and contributing

* All public members have XML documentation, which shows up in IntelliSense. The [API reference](https://github.com/graspea/invoicing-fakturoid-api/blob/master/API-Reference.md) lists the public types and members.
* The [demo app](https://github.com/graspea/invoicing-fakturoid-api/tree/master/Altairis.Fakturoid.Client.DemoApp) is a runnable example. It works against the live API of the account you give it.
* Bugs and feature requests go to the [issues](https://github.com/graspea/invoicing-fakturoid-api/issues). [DEVELOPMENT.md](https://github.com/graspea/invoicing-fakturoid-api/blob/master/DEVELOPMENT.md) describes the build, the offline checks and the release; see also the [code of conduct](https://github.com/graspea/invoicing-fakturoid-api/blob/master/CODE_OF_CONDUCT.md).
* Report security problems privately as described in [SECURITY.md](https://github.com/graspea/invoicing-fakturoid-api/blob/master/SECURITY.md), not in public issues.

## License and credits

MIT, see [LICENSE](https://github.com/graspea/invoicing-fakturoid-api/blob/master/LICENSE). The library was originally developed by [Michal A. Valášek](https://github.com/ridercz) (Altairis) as [Fakturoid-API](https://github.com/ridercz/Fakturoid-API); this fork is maintained by GRASPEA s.r.o., and the license keeps the original copyright notice.
