# Changelog

All notable changes to this project are documented in this file. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). The major version is the Fakturoid API version the library targets (3.x = API v3), so a release that breaks the library API can be a minor one; such changes are listed under Changed and Removed.

## [Unreleased]

## [3.2.0] - 2026-12-05

First release of the package under the id `Graspea.Fakturoid.Client`. It is a fork of `Altairis.Fakturoid.Client`, maintained by GRASPEA s.r.o., and is compared here with that package's latest release, 3.1.0. The assembly name and the namespaces are unchanged; remove the old package when you switch, because both define the same types. See the migration section of the README.

### Added

- Resources: expenses and expense payments, generators and recurring generators (including pause and activate), inbox files, inventory items and inventory moves, users, webhooks (including failed deliveries), invoice messages and invoice payments as `context.InvoiceMessage` and `context.InvoicePayments`, and `events/paid`.
- OAuth 2 Authorization Code Flow: `GetAuthorizationUrl`, `ExchangeAuthorizationCodeAsync` and `RevokeRefreshTokenAsync`; the constructor takes an optional refresh token and an optional `HttpClient`; the Authorization header is set per request, never on the client's `DefaultRequestHeaders`.
- Rate limiting: `FakturoidContext.RateLimit` holds the state from the most recent response with rate-limit headers; an HTTP 429 response throws `FakturoidRateLimitException`. The library does not retry or wait.
- Webhook payload parsing (`FakturoidWebhookPayload`, `FakturoidWebhookEvents`).
- Invoice fields of the current API, including EET 2.0 data (`Eet`, `EetStore`, `EetCashRegister`, read-only `EetRecords`), `QrPayment`, `RoundingAdjustment` and `Theme`; subject, account, generator and expense fields; retail prices of inventory items.
- `Invoices.SearchAsync` accepts tags; `Events.SelectAsync` accepts a subject id.
- `FakturoidException.ErrorCode` and `ErrorDescription`, from error bodies such as `{ "error": ..., "error_description": ... }`.
- An offline self-check of request serialization (`Checks/serialization-check.cs`).

### Changed

- The package id is `Graspea.Fakturoid.Client`; authors GRASPEA. The repository and project URLs point to `graspea/invoicing-fakturoid-api`, and the original copyright notice is kept.
- JSON is handled by System.Text.Json; Newtonsoft.Json and Microsoft.AspNet.WebApi.Client are no longer dependencies. Date-only attributes are sent as `yyyy-MM-dd`.
- Value-type members of the models are nullable: the writable ones, which are omitted from the request unless set, so the server defaults apply, and read-only ones the API can return empty (for example invoice `PaidOn`, `SentAt` and `LockedAt`); reading them needs `.Value`, `??` or a null check. Members that 3.1.0 always sent with a default (payment `Amount`, `MarkDocumentAsPaid`, `SendThankYouEmail`, `PaidOn`; subject settings such as `HasDeliveryAddress`, `AresUpdate` and `SuggestionEnabled`; invoice `ClientHasDeliveryAddress`) are now sent only when set.
- Create-only members are not sent on update, read-only members are never sent, and the attachment list is sent only when at least one entry carries `DataUrl` (entries read from the API then go out as empty objects).
- `Invoices.CreatePaymentAsync` and `Invoices.DeleteInvoicePaymentAsync` moved to `context.InvoicePayments` as `CreateAsync` and `DeleteAsync`.
- `RecurringGenerator` was renamed to `FakturoidRecurringGenerator`.
- `Invoices.SearchAsync` takes `(string query = null, IEnumerable<string> tags = null)` and throws `ArgumentException` when neither is given.
- Errors: HTTP 429 throws `FakturoidRateLimitException` (a subclass of `FakturoidException`); `Message` appends the server's error description; failed OAuth token requests throw `FakturoidException` instead of `HttpRequestException`.
- `DownloadPdfAsync` no longer checks the content type.
- The default `User-Agent` is the neutral `Graspea.Fakturoid.Client (+https://github.com/graspea/invoicing-fakturoid-api)` and carries no contact e-mail. Fakturoid requires the caller's application name and technical contact (`YourAppName (admin@contact.com)`), so pass your own as `userAgent`.
- The EET fields are data only: the library returns what the API sends and implements no EET logic.

### Removed

- The public `MimeTypes` class.

### Fixed

- An update no longer resets members you did not set: 3.1.0 sent defaults for them (for example a subject update reset the delivery-address, ARES and suggestion settings).
- Downloading an attachment no longer throws when the server answers 204; it returns `null`.
- `FakturoidException.Errors` is filled for any error response that has an `errors` object, not only for validation errors.
