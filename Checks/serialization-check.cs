#:project ../Graspea.Fakturoid.Client/Graspea.Fakturoid.Client.csproj
#:property PublishAot=false
using System.Collections.Concurrent;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Graspea.Fakturoid.Client;
using Graspea.Fakturoid.Client.Models;
using Graspea.Fakturoid.Client.Proxies;

// Offline self-check of request serialization, error parsing, webhook parsing, the UpdateAsync argument checks and the OAuth handling
// (account discovery, rejected grants, the token store and the access-token cache, the 401 resend, webhook header verification) against a fake HTTP handler. Never calls the API.
const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Static;
var jsonType = typeof(FakturoidContext).Assembly.GetType("Graspea.Fakturoid.Client.FakturoidJson", true)!;
var create = (JsonSerializerOptions)jsonType.GetField("Options", Hidden)!.GetValue(null)!;
var update = (JsonSerializerOptions)jsonType.GetField("UpdateOptions", Hidden)!.GetValue(null)!;
var failures = 0;
void Check(bool ok, string what) { if (!ok) { failures++; Console.WriteLine("FAIL " + what); } }

// 1. A fresh request model sends nothing: no initialisers, no non-nullable writable value types, read-only members skipped.
Type[] requestModels = [typeof(FakturoidInvoice), typeof(FakturoidLine), typeof(FakturoidAttachment), typeof(FakturoidInvoicePayment),
    typeof(FakturoidInvoiceMessage), typeof(FakturoidSubject), typeof(FakturoidExpense), typeof(FakturoidExpensePayment), typeof(FakturoidInboxFile),
    typeof(FakturoidGenerator), typeof(FakturoidRecurringGenerator), typeof(FakturoidInventoryItem), typeof(FakturoidRetailPrice),
    typeof(FakturoidInventoryMove), typeof(FakturoidWebhook)];
foreach (var t in requestModels)
    foreach (var o in new[] { create, update }) {
        var s = JsonSerializer.Serialize(Activator.CreateInstance(t), t, o);
        Check(s == "{}", $"new {t.Name}() -> {s}");
    }

// 2. A payment created with only a date sends only that date, date-only.
var pay = JsonSerializer.Serialize(new FakturoidInvoicePayment { PaidOn = new DateTime(2026, 12, 5) }, create);
Check(pay == "{\"paid_on\":\"2026-12-05\"}", "payment body " + pay);

// 3. Round trip of a fetched invoice: read-only and create-only members never go back; nested ids do.
const string fetched = """
{"id":27,"number":"2023-0021","document_type":"invoice","number_format_id":3,"bank_account_id":11,"subject_id":16,"status":"open",
 "issued_on":"2023-11-30","due_on":"2023-12-14","due":14,"total":"12100.0","rounding_adjustment":"0.0","eet":true,"eet_store":null,
 "eet_records":[{"id":56,"total":"1200.0","status":"recorded","warnings":[{"code":6,"text":"x"}]}],
 "lines":[{"id":1,"name":"a","quantity":"5.0","unit_price":"2000.0","vat_rate":21,"unit_price_with_vat":"2420.0","inventory":null}],
 "payments":[{"id":2,"paid_on":"2023-12-08","amount":"1210.0","currency":"CZK"}],
 "attachments":[{"id":3,"filename":"a.pdf","content_type":"application/pdf","download_url":"https://example.org/a/download"}],
 "created_at":"2023-11-30T13:50:45.848+01:00","updated_at":"2023-11-30T13:50:45.848+01:00"}
""";
var inv = JsonSerializer.Deserialize<FakturoidInvoice>(fetched, create)!;
Check(inv.EetRecords[0].Total == 1200.0m && inv.EetRecords[0].Warnings[0].Code == 6, "EET record read");
Check(inv.Lines[0].Quantity == 5.0m && inv.Attachments[0].Id == 3, "string decimals and attachment id read");
using (var doc = JsonDocument.Parse(JsonSerializer.Serialize(inv, update))) {
    var root = doc.RootElement;
    foreach (var k in new[] { "id", "status", "due_on", "total", "rounding_adjustment", "eet_records", "payments", "attachments",
                              "created_at", "updated_at", "number_format_id", "bank_account_id", "document_type" })
        Check(!root.TryGetProperty(k, out _), "update sends " + k);
    foreach (var k in new[] { "number", "subject_id", "issued_on", "due", "eet", "lines" })
        Check(root.TryGetProperty(k, out _), "update omits " + k);
    Check(root.GetProperty("issued_on").GetString() == "2023-11-30", "issued_on format");
    var line = root.GetProperty("lines")[0];
    Check(line.TryGetProperty("id", out _) && !line.TryGetProperty("unit_price_with_vat", out _) && !line.TryGetProperty("inventory", out _), "line " + line.GetRawText());
}
using (var doc = JsonDocument.Parse(JsonSerializer.Serialize(inv, create)))
    Check(doc.RootElement.TryGetProperty("number_format_id", out _) && doc.RootElement.TryGetProperty("document_type", out _), "create keeps create-only members");

// 4. Uploads, line deletion, renamed JSON member.
var upload = JsonSerializer.Serialize(new FakturoidInvoice { Attachments = new List<FakturoidAttachment> { new() { Filename = "b.pdf", DataUrl = "data:x" } } }, create);
Check(upload == "{\"attachments\":[{\"filename\":\"b.pdf\",\"data_url\":\"data:x\"}]}", "upload " + upload);
var uploadNoName = JsonSerializer.Serialize(new FakturoidAttachment { DataUrl = "data:x" }, create);
Check(uploadNoName == "{\"data_url\":\"data:x\"}", "upload without filename " + uploadNoName);   // ShouldSerialize convention keeps WhenWritingNull
// Every model with an attachment list sends only the entries with DataUrl, and nothing when none has one; the caller's list is not changed.
var attachmentOwners = typeof(FakturoidContext).Assembly.GetTypes().Where(t => t.GetProperty("Attachments")?.PropertyType == typeof(List<FakturoidAttachment>)).ToArray();
Check(attachmentOwners.Contains(typeof(FakturoidInvoice)) && attachmentOwners.Contains(typeof(FakturoidExpense)), "attachment owners " + string.Join(", ", attachmentOwners.Select(t => t.Name)));
var stored = inv.Attachments[0];   // read from the API: id, filename, content_type, download_url, no DataUrl
var resent = new FakturoidAttachment { Id = 4, Filename = "d.pdf", ContentType = "application/pdf", DownloadUrl = "https://example.org/d/download", DataUrl = "data:z" };
(List<FakturoidAttachment> List, string Json)[] attachmentCases = [
    ([stored, new() { Filename = "c.pdf", DataUrl = "data:y" }], "{\"attachments\":[{\"filename\":\"c.pdf\",\"data_url\":\"data:y\"}]}"),
    ([new() { DataUrl = "data:y" }, stored], "{\"attachments\":[{\"data_url\":\"data:y\"}]}"),
    ([stored, resent], "{\"attachments\":[{\"filename\":\"d.pdf\",\"data_url\":\"data:z\"}]}"),   // read-only members never go out
    ([stored], "{}"),
    ([stored, new() { Filename = "e.pdf" }], "{}"),
    ([], "{}"),
];
foreach (var t in attachmentOwners)
    foreach (var o in new[] { create, update })
        foreach (var (list, expected) in attachmentCases) {
            var owner = Activator.CreateInstance(t)!;
            t.GetProperty("Attachments")!.SetValue(owner, list);
            var count = list.Count;
            var s = JsonSerializer.Serialize(owner, t, o);
            Check(s == expected && list.Count == count, $"{t.Name} attachments [{list.Count}] -> {s}");
        }
var destroy = JsonSerializer.Serialize(new FakturoidLine { Id = 9, Destroy = true }, update);
Check(destroy == "{\"id\":9,\"_destroy\":true}", "line delete " + destroy);
var move = JsonSerializer.Serialize(new FakturoidInventoryMove { Direction = "in", QuantityChange = 2m }, update);
Check(move == "{\"quantity_change\":2}", "move update " + move);   // Direction is create-only
Check(JsonSerializer.Deserialize<FakturoidAccount>("{\"digitoo_remaining_extractions\":5}", create)!.DigitooExtractionsRemaining == 5, "account digitoo");
Check(JsonSerializer.Deserialize<FakturoidGenerator>("{\"supply_code\":\"\"}", create)!.SupplyCode == null, "generator blank supply_code");
Check(JsonSerializer.Deserialize<FakturoidRecurringGenerator>("{\"supply_code\":\"\"}", create)!.SupplyCode == null, "recurring blank supply_code");
Check(JsonSerializer.Deserialize<FakturoidGenerator>("{\"supply_code\":\"4\"}", create)!.SupplyCode == 4, "generator string supply_code");

// 5. Array query parameters.
var qs = (string)typeof(FakturoidEntityProxy).GetMethod("GetQueryStringFromParams", Hidden)!.Invoke(null, [new { query = (string?)null, tags = new[] { "a b", "c" } }, "?"])!;
Check(qs == "?tags[]=a%20b&tags[]=c", "query " + qs);

// 6. Error parsing (422 field errors, {error, error_description}, 429 headers and the wait they ask for).
var createException = typeof(FakturoidException).GetMethod("Create", Hidden)!;
var errorTime = new DateTimeOffset(2027, 1, 7, 12, 0, 0, TimeSpan.Zero);
FakturoidException Fail(HttpStatusCode code, string body, params (string Name, string Value)[] headers) {
    var copy = headers.ToDictionary(h => h.Name, h => (IReadOnlyList<string>)[h.Value], StringComparer.OrdinalIgnoreCase);
    return (FakturoidException)createException.Invoke(null, [code, copy, body, false, errorTime, null])!;
}
var e422 = Fail((HttpStatusCode)422, "{\"errors\":{\"number\":[\"has already been taken\"]}}");
Check(e422.Errors.Single().Key == "number" && e422.Errors.Single().Value == "has already been taken", "422 errors");
var e403 = Fail(HttpStatusCode.Forbidden, "{\"error\":\"document_locked\",\"error_description\":\"Document is locked\"}");
Check(e403.ErrorCode == "document_locked" && e403.Message.EndsWith(": Document is locked"), "403 " + e403.Message);
var e429 = Fail((HttpStatusCode)429, "", ("X-RateLimit-Policy", "default;q=400;w=60"), ("X-RateLimit", "default;r=0;t=55"));
Check(e429 is FakturoidRateLimitException { PolicyQuantity: 400, PolicyInterval: 60, RemainingQuantity: 0, RemainingInterval: 55, StatusCode: (HttpStatusCode)429 } limit
      && limit.RetryAfter == TimeSpan.FromSeconds(55) && e429.ResponseHeaders["x-ratelimit"].Single() == "default;r=0;t=55", "429 rate limit");
// Retry-After wins over the rate-limit reset, as seconds or as an HTTP date; a date in the past is no wait.
(string RetryAfter, TimeSpan? Expected)[] retryAfterCases = [("2", TimeSpan.FromSeconds(2)), ("Thu, 07 Jan 2027 12:00:05 GMT", TimeSpan.FromSeconds(5)), ("Thu, 07 Jan 2027 11:59:00 GMT", TimeSpan.Zero), ("soon", TimeSpan.FromSeconds(55))];
foreach (var (retryAfter, expected) in retryAfterCases) {
    var limited = (FakturoidRateLimitException)Fail((HttpStatusCode)429, "", ("Retry-After", retryAfter), ("X-RateLimit", "default;r=0;t=55"));
    Check(limited.RetryAfter == expected, $"Retry-After '{retryAfter}' -> {limited.RetryAfter}");
}
Check(((FakturoidRateLimitException)Fail((HttpStatusCode)429, "")).RetryAfter == null, "429 without headers has no RetryAfter");

// 7. Webhook payload.
var payload = FakturoidWebhookPayload.Parse("{\"webhook_id\":5,\"event_name\":\"invoice_eet_status_changed\",\"created_at\":\"2027-01-07T22:01:02+01:00\",\"body\":{\"invoice\":{\"id\":9,\"eet\":true}}}");
Check(payload.EventName == FakturoidWebhookEvents.InvoiceEetStatusChanged && payload.GetBodyObject<FakturoidInvoice>("invoice").Id == 9
      && payload.GetBodyObject<FakturoidExpense>("expense") == null, "webhook payload");

// 8. Every UpdateAsync rejects a null entity and an Id below 1 before any request; the HTTP handler counts (and refuses) every request.
var noNetwork = new NoNetworkHandler();
const string Agent = "SerializationCheck (offline@example.com)";
const string Secret = "check-client-secret";
// No retries here: the failures below are meant to surface at once.
FakturoidContextOptions Options(string clientId = "check-client-id", string? refreshToken = null, IFakturoidAccessTokenCache? cache = null, string? account = "check-account") => new() {
    AccountName = account, ClientId = clientId, ClientSecret = Secret, UserAgent = Agent, RefreshToken = refreshToken, AccessTokenCache = cache, MaxRetries = 0,
};
var offline = new FakturoidContext(new HttpClient(noNetwork), Options());
async Task<Exception?> Outcome(MethodInfo method, object target, object?[] args) {
    try { await (Task)method.Invoke(target, args)!; return null; }
    catch (TargetInvocationException ex) { return ex.InnerException; }
    catch (Exception ex) { return ex; }
}
var updateMethods = typeof(FakturoidContext).GetProperties().Where(p => p.PropertyType.IsSubclassOf(typeof(FakturoidEntityProxy)))
    .SelectMany(p => p.PropertyType.GetMethods().Where(m => m.Name == "UpdateAsync").Select(m => (Proxy: p.GetValue(offline)!, Method: m))).ToArray();
Check(updateMethods.Length >= 8, $"found {updateMethods.Length} UpdateAsync methods");
foreach (var (proxy, method) in updateMethods) {
    var parameters = method.GetParameters();
    var entityParameter = parameters.Single(p => p.ParameterType.GetProperty("Id")?.PropertyType == typeof(int));
    var name = $"{proxy.GetType().Name}.UpdateAsync";
    foreach (int? id in new int?[] { null, 0, -1 }) {
        object? entity = null;
        if (id.HasValue) {
            entity = Activator.CreateInstance(entityParameter.ParameterType)!;
            entityParameter.ParameterType.GetProperty("Id")!.SetValue(entity, id.Value);
        }
        var callArgs = parameters.Select(p => p == entityParameter ? entity : p.ParameterType == typeof(CancellationToken) ? CancellationToken.None : (object)1).ToArray();
        var ex = await Outcome(method, proxy, callArgs);
        var ok = id.HasValue ? ex is ArgumentOutOfRangeException aoor && aoor.ParamName == entityParameter.Name : ex is ArgumentNullException ane && ane.ParamName == entityParameter.Name;
        Check(ok, $"{name}({(id.HasValue ? "Id = " + id : "null")}) -> {ex?.GetType().Name ?? "no exception"}");
    }
}
Check(noNetwork.Requests == 0, $"UpdateAsync sent {noNetwork.Requests} request(s)");

// 9. OAuth against a fake server that records every request: account discovery, rejected grants, the token store and the access-token cache.
// The library keeps tokens per credential for the whole process, so every case uses a client ID of its own.
const string RefreshToken = "check-refresh-token";
const string UserUrl = "https://app.fakturoid.cz/api/v3/user.json";
const string InvalidGrant = "{\"error\":\"invalid_grant\",\"error_description\":\"The provided authorization grant is invalid, expired or revoked.\"}";
var clientIds = 0;
string NewId() => "check-client-" + Interlocked.Increment(ref clientIds);
static string Basic(string clientId, string secret = Secret) => "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(clientId + ":" + secret));
var server = new FakeServer();
HttpClient NewClient() => new(server, disposeHandler: false);
FakturoidContext NewContext(string clientId, string? refreshToken, IFakturoidAccessTokenCache? cache = null, string account = "check-account") =>
    new(NewClient(), Options(clientId, refreshToken, cache, account));
FakturoidContextOptions Discovery(string clientId, string? refreshToken, IFakturoidAccessTokenCache? cache = null, string clientSecret = Secret) =>
    new() { ClientId = clientId, ClientSecret = clientSecret, RefreshToken = refreshToken, UserAgent = Agent, AccessTokenCache = cache, MaxRetries = 0 };
static int TokenRequests(Recorded[] requests) => requests.Count(r => r.Uri == FakturoidContext.ACCESS_TOKEN_URL);
static string Kinds(Recorded[] requests) => string.Join(" ", requests.Select(r => r.Uri == FakturoidContext.ACCESS_TOKEN_URL ? "token" : "api"));
static async Task<Exception?> Thrown(Func<Task> call) { try { await call(); return null; } catch (Exception ex) { return ex; } }
static HttpResponseMessage? Answer(Recorded r, string uriEnd, HttpStatusCode status, string body = "") => r.Uri.EndsWith(uriEnd, StringComparison.Ordinal) ? FakeServer.Json(status, body) : null;
// Answers the first matching request with the status, then lets the server answer.
static Func<Recorded, HttpResponseMessage?> Once(string uriEnd, HttpStatusCode status) { var used = 0; return r => r.Uri.EndsWith(uriEnd, StringComparison.Ordinal) && Interlocked.Exchange(ref used, 1) == 0 ? FakeServer.Json(status, "") : null; }
static string[] Calls(string key, params string[] calls) => calls.Select(c => c + " " + key).ToArray();
// The documented derivation: HMAC-SHA256 keyed by the client secret over flow, client ID (with its length) and refresh token.
static string ExpectedKey(string clientId, string clientSecret, string? refreshToken) {
    var flow = string.IsNullOrEmpty(refreshToken) ? "cc" : "rt";
    using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(clientSecret));
    return $"fakturoid:token:{flow}:" + Convert.ToHexStringLower(hmac.ComputeHash(Encoding.UTF8.GetBytes($"{flow}:{clientId.Length}:{clientId}:{refreshToken}")));
}

// 9a. Discovery: a token request and user.json, each with one User-Agent and no account slug; the caller's client is not changed.
foreach (var refresh in new[] { RefreshToken, null, "" }) {
    var flow = string.IsNullOrEmpty(refresh) ? $"client credentials, refresh token '{refresh}'" : "refresh token";
    var id = NewId();
    var discoveryClient = NewClient();
    var user = await FakturoidContext.GetCurrentUserAsync(Discovery(id, refresh), discoveryClient);
    var sent = server.Take();
    var grant = string.IsNullOrEmpty(refresh) ? "{\"grant_type\":\"client_credentials\"}" : "{\"grant_type\":\"refresh_token\",\"refresh_token\":\"check-refresh-token\"}";
    Check(sent.Length == 2 && sent[0] is { Method: "POST", Uri: FakturoidContext.ACCESS_TOKEN_URL } && sent[0].Authorization == Basic(id) && sent[0].Body == grant
          && sent[1] is { Method: "GET", Uri: UserUrl } && sent[1].Authorization == "Bearer " + server.LastToken,
          $"discovery ({flow}): " + string.Join(", ", sent.Select(r => $"{r.Method} {r.Uri} {r.Body}")));
    Check(sent.All(r => r.UserAgent == Agent && r.Accept == "application/json" && !r.Uri.Contains("/accounts/")), $"discovery ({flow}): headers or account slug");
    Check(user.DefaultAccount == "first-account" && user.Accounts.Select(a => a.Slug).SequenceEqual(["first-account", "second-account"]), $"discovery ({flow}): accounts");
    Check(discoveryClient.BaseAddress == null && !discoveryClient.DefaultRequestHeaders.Any(), $"discovery ({flow}) changed the client");
}

// The caller's client stays usable after discovery.
var reusedId = NewId();
var reusedClient = NewClient();
await FakturoidContext.GetCurrentUserAsync(Discovery(reusedId, RefreshToken), reusedClient);
var reusedAgain = await Thrown(() => FakturoidContext.GetCurrentUserAsync(Discovery(reusedId, RefreshToken), reusedClient));
Check(reusedAgain == null && TokenRequests(server.Take()) == 1, "discovery disposed the caller's client, or did not reuse its token: " + reusedAgain?.GetType().Name);

// A context reads the current user from user.json at the API root, not under its account.
using (var userContext = NewContext(NewId(), RefreshToken)) {
    var current = await userContext.Users.SelectCurrentAsync();
    var sentCurrent = server.Take();
    Check(sentCurrent.Length == 2 && sentCurrent[1] is { Method: "GET", Uri: UserUrl } && current.DefaultAccount == "first-account",
          "Users.SelectCurrentAsync: " + string.Join(", ", sentCurrent.Select(r => $"{r.Method} {r.Uri}")));
}

// 9b. invalid_grant from the token endpoint throws FakturoidInvalidGrantException; every other failure keeps its type.
server.Override = r => Answer(r, "/oauth/token", HttpStatusCode.BadRequest, InvalidGrant);
(string Name, Func<Task> Call)[] grantCases = [
    ("context call", () => NewContext(NewId(), RefreshToken).GetAccountInfoAsync()),
    ("GetAccessTokenAsync", async () => await NewContext(NewId(), RefreshToken).GetAccessTokenAsync()),
    ("GetCurrentUserAsync", () => FakturoidContext.GetCurrentUserAsync(Discovery(NewId(), RefreshToken), NewClient())),
    ("code exchange", () => FakturoidContext.ExchangeAuthorizationCodeAsync(Discovery(NewId(), null), "check-code", "https://example.com/callback", NewClient())),
];
foreach (var (name, call) in grantCases) {
    var ex = await Thrown(call);
    Check(ex is FakturoidInvalidGrantException { ErrorCode: "invalid_grant" } g && g.StatusCode == HttpStatusCode.BadRequest && g.Message.EndsWith("revoked."),
          $"invalid_grant ({name}) -> {ex?.GetType().Name}");
}
(string Name, Func<Recorded, HttpResponseMessage?> Respond, Func<Task> Call, Type Expected, string? Code)[] otherErrors = [
    ("invalid_client", r => Answer(r, "/oauth/token", HttpStatusCode.Unauthorized, "{\"error\":\"invalid_client\"}"), () => NewContext(NewId(), RefreshToken).GetAccountInfoAsync(), typeof(FakturoidException), "invalid_client"),
    ("invalid_client, client credentials", r => Answer(r, "/oauth/token", HttpStatusCode.Unauthorized, "{\"error\":\"invalid_client\"}"), () => NewContext(NewId(), null).GetAccountInfoAsync(), typeof(FakturoidException), "invalid_client"),
    ("invalid_client on exchange", r => Answer(r, "/oauth/token", HttpStatusCode.Unauthorized, "{\"error\":\"invalid_client\"}"),
        () => FakturoidContext.ExchangeAuthorizationCodeAsync(Discovery(NewId(), null), "check-code", "https://example.com/callback", NewClient()), typeof(FakturoidException), "invalid_client"),
    ("429 on token", r => Answer(r, "/oauth/token", (HttpStatusCode)429, InvalidGrant), () => NewContext(NewId(), RefreshToken).GetAccountInfoAsync(), typeof(FakturoidRateLimitException), "invalid_grant"),
    ("500 on token", r => Answer(r, "/oauth/token", HttpStatusCode.InternalServerError, "<html>"), () => NewContext(NewId(), RefreshToken).GetAccountInfoAsync(), typeof(FakturoidException), null),
    ("invalid_grant from revoke", r => Answer(r, "/oauth/revoke", HttpStatusCode.BadRequest, InvalidGrant), () => NewContext(NewId(), RefreshToken).RevokeRefreshTokenAsync(), typeof(FakturoidException), "invalid_grant"),
    ("invalid_grant from the API", r => Answer(r, "/account.json", HttpStatusCode.BadRequest, InvalidGrant), () => NewContext(NewId(), RefreshToken).GetAccountInfoAsync(), typeof(FakturoidException), "invalid_grant"),
];
foreach (var (name, respond, call, expected, code) in otherErrors) {
    server.Override = respond;
    var ex = await Thrown(call);
    Check(ex?.GetType() == expected && ((FakturoidException)ex).ErrorCode == code, $"{name} -> {ex?.GetType().Name} {(ex as FakturoidException)?.ErrorCode}");
}
server.Override = null;
server.Take();

// 9c. With a cache, every attempt reads it and the library keeps no copy of its own: the entry is used as it is when the request is made.
var hitId = NewId();
var keyHit = ExpectedKey(hitId, Secret, RefreshToken);
var hitCache = new RecordingCache();
var seeded = new FakturoidCachedAccessToken { AccessToken = "cached-token", TokenType = "Bearer", ExpiresAt = DateTimeOffset.UtcNow.AddHours(1) };
hitCache.Entries[keyHit] = seeded;
var hitContext = NewContext(hitId, RefreshToken, hitCache);
await hitContext.GetAccountInfoAsync();
seeded.AccessToken = "changed-in-the-cache";
await hitContext.GetAccountInfoAsync();
var (hitToken, hitValidity, hitType) = await hitContext.GetAccessTokenAsync();
var sentHit = server.Take();
Check(sentHit.Length == 2 && TokenRequests(sentHit) == 0 && sentHit[0].Authorization == "Bearer cached-token" && sentHit[1].Authorization == "Bearer changed-in-the-cache",
      "cached token: " + string.Join(", ", sentHit.Select(r => $"{r.Uri} {r.Authorization}")));
Check(hitCache.TakeLog().SequenceEqual(Calls(keyHit, "get", "get", "get")), "cached token: the cache is read before every attempt");
Check(hitToken == "changed-in-the-cache" && hitType == "Bearer" && hitValidity.Kind == DateTimeKind.Local && hitValidity.ToUniversalTime() == seeded.ExpiresAt.UtcDateTime, "GetAccessTokenAsync from the cache");

// A missing, expired, soon expiring (within five minutes) or malformed entry is a miss: the call and its token request read the cache, and the new token is stored
// under the same key with the expiry the server reported.
FakturoidCachedAccessToken?[] misses = [
    null,
    new() { AccessToken = "expired", TokenType = "Bearer", ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(-1) },
    new() { AccessToken = "expiring-soon", TokenType = "Bearer", ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(4) },
    new() { AccessToken = null, TokenType = "Bearer", ExpiresAt = DateTimeOffset.UtcNow.AddHours(1) },
    new() { AccessToken = "no-type", TokenType = "", ExpiresAt = DateTimeOffset.UtcNow.AddHours(1) },
    new() { AccessToken = "no-time", TokenType = "Bearer" },
];
foreach (var miss in misses) {
    var what = miss == null ? "no entry" : $"entry '{miss.AccessToken}'";
    var missId = NewId();
    var keyMiss = ExpectedKey(missId, Secret, null);
    var missCache = new RecordingCache();
    if (miss != null) missCache.Entries[keyMiss] = miss;
    var before = DateTimeOffset.UtcNow;
    await NewContext(missId, null, missCache).GetAccountInfoAsync();
    var after = DateTimeOffset.UtcNow;
    var sentMiss = server.Take();
    var storedToken = missCache.Entries.GetValueOrDefault(keyMiss);
    Check(sentMiss.Length == 2 && TokenRequests(sentMiss) == 1 && sentMiss[1].Authorization == "Bearer " + server.LastToken
          && sentMiss.All(r => r.UserAgent == Agent && r.Accept == "application/json"), $"cache miss ({what}): requests");
    Check(missCache.TakeLog().SequenceEqual(Calls(keyMiss, "get", "get", "set")), $"cache miss ({what}): calls");
    Check(storedToken is { TokenType: "Bearer" } && storedToken.AccessToken == server.LastToken && storedToken.ExpiresAt.Offset == TimeSpan.Zero
          && storedToken.ExpiresAt >= before.AddSeconds(7199) && storedToken.ExpiresAt <= after.AddSeconds(7201), $"cache miss ({what}): stored {storedToken?.AccessToken} until {storedToken?.ExpiresAt:O}");
}

// Contexts of two accounts and the discovery share one token request, with a cache and without one; discovery first works the same way.
foreach (var withCache in new[] { true, false }) {
    var sharedId = NewId();
    var sharedCache = withCache ? new RecordingCache() : null;
    await NewContext(sharedId, RefreshToken, sharedCache, "first-account").GetAccountInfoAsync();
    await NewContext(sharedId, RefreshToken, sharedCache, "second-account").GetAccountInfoAsync();
    await FakturoidContext.GetCurrentUserAsync(Discovery(sharedId, RefreshToken, sharedCache), NewClient());
    var sentShared = server.Take();
    Check(TokenRequests(sentShared) == 1 && sentShared.Skip(1).All(r => r.Authorization == "Bearer " + server.LastToken)
          && (sharedCache == null || sharedCache.Entries.Keys.SequenceEqual([ExpectedKey(sharedId, Secret, RefreshToken)])), $"two contexts and discovery share one token (cache: {withCache})");
    var firstId = NewId();
    var firstCache = withCache ? new RecordingCache() : null;
    await FakturoidContext.GetCurrentUserAsync(Discovery(firstId, null, firstCache), NewClient());
    await NewContext(firstId, null, firstCache).GetAccountInfoAsync();
    var sentFirst = server.Take();
    Check(TokenRequests(sentFirst) == 1 && sentFirst[^1].Authorization == "Bearer " + server.LastToken, $"a context reuses the token of the discovery (cache: {withCache})");
}
// An empty refresh token is client credentials for the cache key too.
var emptyId = NewId();
var emptyCache = new RecordingCache();
await FakturoidContext.GetCurrentUserAsync(Discovery(emptyId, "", emptyCache), NewClient());
await NewContext(emptyId, "", emptyCache).GetAccountInfoAsync();
Check(TokenRequests(server.Take()) == 1 && emptyCache.Entries.Keys.SequenceEqual([ExpectedKey(emptyId, Secret, null)]), "empty refresh token uses the client credentials key: " + string.Join(", ", emptyCache.Entries.Keys));

// A key per flow, client ID, client secret and refresh token, in the documented form, without any of them in clear.
var (keyIdA, keyIdB) = (NewId(), NewId());
(string Id, string Secret, string? Refresh)[] keyCases = [
    (keyIdA, Secret, null), (keyIdA, Secret, RefreshToken), (keyIdA, "other-client-secret", null),
    (keyIdA, "other-client-secret", RefreshToken), (keyIdA, Secret, "other-refresh-token"), (keyIdB, Secret, null),
];
var keyCache = new RecordingCache();
foreach (var (id, secret, refresh) in keyCases) await FakturoidContext.GetCurrentUserAsync(Discovery(id, refresh, keyCache, secret), NewClient());
var keys = keyCache.Entries.Keys.ToArray();
string[] clearTexts = [keyIdA, keyIdB, Secret, "other-client-secret", RefreshToken, "other-refresh-token"];
Check(keys.Length == keyCases.Length && keyCases.All(c => keys.Contains(ExpectedKey(c.Id, c.Secret, c.Refresh))) && TokenRequests(server.Take()) == keyCases.Length, "cache keys: " + string.Join(", ", keys));
Check(keys.All(k => Regex.IsMatch(k, "^fakturoid:token:(cc|rt):[0-9a-f]{64}$") && !clearTexts.Any(t => k.Contains(t, StringComparison.Ordinal))), "cache keys hold a secret in clear");

// A token that expires within five minutes serves its own call and is renewed for the next one.
server.ExpiresIn = 300;
var shortContext = NewContext(NewId(), RefreshToken);
await shortContext.GetAccountInfoAsync();
await shortContext.GetAccountInfoAsync();
server.ExpiresIn = 7200;
Check(TokenRequests(server.Take()) == 2, "a token about to expire is renewed");

// A successful token response without a usable token throws with a fixed message and nothing of the response, for the store and for the code exchange.
foreach (var (name, body) in new[] { ("no lifetime", "{\"access_token\":\"leaked-token\",\"token_type\":\"Bearer\"}"), ("cut off", "{\"access_token\":\"leaked-token\",\"token_ty") }) {
    server.Override = r => Answer(r, "/oauth/token", HttpStatusCode.OK, body);
    var unusable = await Thrown(() => NewContext(NewId(), RefreshToken).GetAccountInfoAsync());
    var exchanged = await Thrown(() => FakturoidContext.ExchangeAuthorizationCodeAsync(Discovery(NewId(), null), "check-code", "https://example.com/callback", NewClient()));
    server.Override = null;
    foreach (var ex in new[] { unusable, exchanged })
        Check(ex is FakturoidException { StatusCode: HttpStatusCode.OK, ResponseBody: null, InnerException: null } u && u.Message == "The token endpoint returned a response without a usable access token."
              && !u.ToString().Contains("leaked-token"), $"unusable token response ({name}) -> {ex?.GetType().Name}: {ex?.Message}");
    Check(Kinds(server.Take()) == "token token", $"unusable token response ({name}): requests");
}

// 9e. HTTP 401: the token is dropped and the request sent once more with a new one; a second 401 throws. With a cache, only the refused token is removed.
foreach (var withCache in new[] { true, false }) {
    var dropId = NewId();
    var keyDrop = ExpectedKey(dropId, Secret, RefreshToken);
    var dropCache = withCache ? new RecordingCache() : null;
    var dropContext = NewContext(dropId, RefreshToken, dropCache);
    await dropContext.GetAccountInfoAsync();
    var refusedToken = server.LastToken;
    server.Override = Once("/account.json", HttpStatusCode.Unauthorized);
    var dropped = await Thrown(() => dropContext.GetAccountInfoAsync());
    server.Override = null;
    var sentDrop = server.Take();
    Check(dropped == null && Kinds(sentDrop) == "token api api token api" && sentDrop[2].Authorization == "Bearer " + refusedToken && sentDrop[4].Authorization == "Bearer " + server.LastToken,
          $"401 (cache: {withCache}): {dropped?.GetType().Name} {Kinds(sentDrop)}");
    if (dropCache != null)
        Check(dropCache.TakeLog().SequenceEqual(Calls(keyDrop, "get", "get", "set", "get", "remove", "get", "get", "set")) && dropCache.Entries[keyDrop].AccessToken == server.LastToken, "401: cache calls");
}
var twiceContext = NewContext(NewId(), RefreshToken);
server.Override = r => Answer(r, "/account.json", HttpStatusCode.Unauthorized);
var twice = await Thrown(() => twiceContext.GetAccountInfoAsync());
server.Override = null;
var sentTwice = server.Take();
Check(twice?.GetType() == typeof(FakturoidException) && ((FakturoidException)twice).StatusCode == HttpStatusCode.Unauthorized && Kinds(sentTwice) == "token api token api", "401 twice -> " + twice?.GetType().Name + " " + Kinds(sentTwice));
var discoveryId = NewId();
await FakturoidContext.GetCurrentUserAsync(Discovery(discoveryId, RefreshToken), NewClient());
server.Override = Once("/user.json", HttpStatusCode.Unauthorized);
var discovery401 = await Thrown(() => FakturoidContext.GetCurrentUserAsync(Discovery(discoveryId, RefreshToken), NewClient()));
server.Override = null;
Check(discovery401 == null && Kinds(server.Take()) == "token api api token api", "401 on discovery: resent with a new token");

// A revoke removes the access token too: the next call requests one.
foreach (var withCache in new[] { true, false }) {
    var revokeId = NewId();
    var keyRevoke = ExpectedKey(revokeId, Secret, RefreshToken);
    var revokeCache = withCache ? new RecordingCache() : null;
    var revokeContext = NewContext(revokeId, RefreshToken, revokeCache);
    await revokeContext.GetAccountInfoAsync();
    await revokeContext.RevokeRefreshTokenAsync();
    var sentRevoke = server.Take();
    Check(sentRevoke.Length == 3 && sentRevoke[2] is { Uri: FakturoidContext.REVOKE_TOKEN_URL, Body: "{\"token\":\"check-refresh-token\"}" } && sentRevoke[2].Authorization == Basic(revokeId), "revoke request");
    if (revokeCache != null) Check(revokeCache.TakeLog().SequenceEqual(Calls(keyRevoke, "get", "get", "set", "get", "remove")) && revokeCache.Entries.IsEmpty, "revoke: cache calls");
    await revokeContext.GetAccessTokenAsync();
    Check(TokenRequests(server.Take()) == 1, $"revoke (cache: {withCache}): the next call requests a token");
}

// Only HTTP 401 drops the token; any other failure keeps it in the store and in the cache.
var keepId = NewId();
var keepCache = new RecordingCache();
var keepContext = NewContext(keepId, RefreshToken, keepCache);
await keepContext.GetAccountInfoAsync();
foreach (var status in new[] { HttpStatusCode.Forbidden, HttpStatusCode.NotFound, (HttpStatusCode)422, (HttpStatusCode)429, HttpStatusCode.InternalServerError }) {
    server.Override = r => Answer(r, "/account.json", status) ?? Answer(r, "/user.json", status);
    await Thrown(() => keepContext.GetAccountInfoAsync());
    await Thrown(() => FakturoidContext.GetCurrentUserAsync(Discovery(keepId, RefreshToken, keepCache), NewClient()));
}
server.Override = null;
await keepContext.GetAccountInfoAsync();
Check(TokenRequests(server.Take()) == 1 && keepCache.Entries.ContainsKey(ExpectedKey(keepId, Secret, RefreshToken)) && !keepCache.TakeLog().Any(c => c.StartsWith("remove")), "a failure other than 401 keeps the token");

// A cache that throws from every method (synchronously, a faulted task, a cancellation of its own) costs one token request:
// the library keeps the token it obtained in memory while the cache fails.
var throwingId = NewId();
var throwingCache = new ThrowingCache();
var throwingContext = NewContext(throwingId, RefreshToken, throwingCache);
await throwingContext.GetAccountInfoAsync();
await throwingContext.GetAccountInfoAsync();
var throwingUser = await FakturoidContext.GetCurrentUserAsync(Discovery(throwingId, RefreshToken, throwingCache), NewClient());
Check(throwingUser.Accounts.Count == 2 && TokenRequests(server.Take()) == 1 && throwingCache.Calls == "get get set get get", $"throwing cache: calls {throwingCache.Calls}");
server.Override = Once("/account.json", HttpStatusCode.Unauthorized);
var throwing401 = await Thrown(() => throwingContext.GetAccountInfoAsync());
server.Override = null;
var sentThrowing = server.Take();
Check(throwing401 == null && Kinds(sentThrowing) == "api token api" && sentThrowing[^1].Authorization == "Bearer " + server.LastToken && throwingCache.Calls.Contains("remove"), "throwing cache: 401 -> " + throwing401?.GetType().Name);

// A cache whose RemoveAsync fails keeps a refused token, but no caller of the process takes it again: the resend requests a token,
// which replaces the entry, and a revoked grant throws FakturoidInvalidGrantException.
var stuckId = NewId();
var keyStuck = ExpectedKey(stuckId, Secret, RefreshToken);
var stuckCache = new RecordingCache { FailRemove = true };
var stuckContext = NewContext(stuckId, RefreshToken, stuckCache);
await stuckContext.GetAccountInfoAsync();
server.Override = Once("/account.json", HttpStatusCode.Unauthorized);
var stuckResent = await Thrown(() => stuckContext.GetAccountInfoAsync());
server.Override = null;
var sentStuck = server.Take();
Check(stuckResent == null && TokenRequests(sentStuck) == 2 && sentStuck[^1].Authorization == "Bearer " + server.LastToken && stuckCache.Entries.GetValueOrDefault(keyStuck)?.AccessToken == server.LastToken
      && stuckCache.TakeLog().SequenceEqual(Calls(keyStuck, "get", "get", "set", "get", "remove", "get", "get", "set")), "failing remove: the refused token is not taken back from the cache");
server.Override = r => Answer(r, "/account.json", HttpStatusCode.Unauthorized) ?? Answer(r, "/oauth/token", HttpStatusCode.BadRequest, InvalidGrant);
var stuckGrant = await Thrown(() => stuckContext.GetAccountInfoAsync());
server.Override = null;
Check(stuckGrant is FakturoidInvalidGrantException && Kinds(server.Take()) == "api token", "failing remove: a revoked grant -> " + stuckGrant?.GetType().Name);

// A 401 for a token another process has already replaced in the cache removes nothing: the resend uses the newer token, without a token request.
var lateId = NewId();
var keyLate = ExpectedKey(lateId, Secret, RefreshToken);
var lateCache = new RecordingCache();
var lateContext = NewContext(lateId, RefreshToken, lateCache);
await lateContext.GetAccountInfoAsync();
server.Take();
lateCache.TakeLog();
var replaced = 0;
server.Override = r => {
    if (!r.Uri.EndsWith("/account.json", StringComparison.Ordinal) || Interlocked.Exchange(ref replaced, 1) != 0) return null;
    lateCache.Entries[keyLate] = new() { AccessToken = "newer-token", TokenType = "Bearer", ExpiresAt = DateTimeOffset.UtcNow.AddHours(1) };
    return FakeServer.Json(HttpStatusCode.Unauthorized, "");
};
var late401 = await Thrown(() => lateContext.GetAccountInfoAsync());
server.Override = null;
var sentLate = server.Take();
Check(late401 == null && Kinds(sentLate) == "api api" && sentLate[1].Authorization == "Bearer newer-token" && lateCache.Entries[keyLate].AccessToken == "newer-token"
      && lateCache.TakeLog().SequenceEqual(Calls(keyLate, "get", "remove", "get")), $"a late 401 removed the newer token: {Kinds(sentLate)}");

// A rotated client secret from ClientSecretProvider is used by the next call: a new key, a token request with the new credentials.
var rotatingId = NewId();
var rotatingSecret = "first-secret";
var rotating = new FakturoidContext(NewClient(), new FakturoidContextOptions {
    AccountName = "check-account", ClientId = rotatingId, ClientSecretProvider = () => rotatingSecret, UserAgent = Agent, MaxRetries = 0,
});
await rotating.GetAccountInfoAsync();
rotatingSecret = "second-secret";
await rotating.GetAccountInfoAsync();
rotatingSecret = "";
var noSecret = await Thrown(() => rotating.GetAccountInfoAsync());
var sentRotating = server.Take();
Check(Kinds(sentRotating) == "token api token api" && sentRotating[0].Authorization == Basic(rotatingId, "first-secret") && sentRotating[2].Authorization == Basic(rotatingId, "second-secret")
      && sentRotating[3].Authorization == "Bearer " + server.LastToken && noSecret is InvalidOperationException, $"rotated secret: {Kinds(sentRotating)} {noSecret?.GetType().Name}");

// 9d. Discovery validates its settings before any request.
foreach (var (id, secret, agent) in new (string?, string?, string?)[] { (null, "s", Agent), ("", "s", Agent), ("i", null, Agent), ("i", " ", Agent), ("i", "s", null), ("i", "s", ""), ("i", "s", "SerializationCheck") }) {
    var ex = await Thrown(() => FakturoidContext.GetCurrentUserAsync(new FakturoidContextOptions { ClientId = id, ClientSecret = secret, UserAgent = agent }, NewClient()));
    var sentInvalid = server.Take();
    Check(ex is ArgumentException && sentInvalid.Length == 0, $"discovery arguments ({id}, {secret}, {agent}) -> {ex?.GetType().Name ?? "no exception"}");
}
var bothSecrets = await Thrown(() => FakturoidContext.GetCurrentUserAsync(new FakturoidContextOptions { ClientId = "i", ClientSecret = "s", ClientSecretProvider = () => "s", UserAgent = Agent }, NewClient()));
Check(bothSecrets is ArgumentException { ParamName: "ClientSecretProvider" } && server.Take().Length == 0, "ClientSecret and ClientSecretProvider together -> " + bothSecrets?.GetType().Name);

// 10. Webhook Authorization header: the whole value, case-sensitive, in constant time; an empty expected value is refused.
const string ExpectedHeader = "Bearer webhook-secret";
(string? Received, bool Result)[] headerCases = [
    ("Bearer webhook-secret", true), ("Bearer webhook-secreT", false), ("bearer webhook-secret", false), ("Bearer webhook-secret ", false), (" Bearer webhook-secret", false),
    ("Bearer webhook-secre", false), ("Bearer webhook-secret-and-more", false), ("webhook-secret", false), (null, false), ("", false),
];
foreach (var (received, result) in headerCases)
    Check(FakturoidWebhookPayload.VerifyAuthorizationHeader(received, ExpectedHeader) == result, $"webhook header '{received}' -> {!result}");
(string? Received, string? Expected, Type Thrown)[] badExpected = [("x", null, typeof(ArgumentNullException)), ("x", "", typeof(ArgumentException)), ("", "", typeof(ArgumentException)), (null, " ", typeof(ArgumentException))];
foreach (var (received, expected, thrown) in badExpected) {
    Exception? ex = null;
    try { FakturoidWebhookPayload.VerifyAuthorizationHeader(received, expected!); } catch (Exception e) { ex = e; }
    Check(ex?.GetType() == thrown && ((ArgumentException)ex).ParamName == "expectedAuthHeader", $"webhook expected '{expected}' -> {ex?.GetType().Name ?? "no exception"}");
}

// 11. The four constructor forms; constructing sends nothing.
_ = new FakturoidContext(Options());
_ = new FakturoidContext(NewClient(), Options(refreshToken: RefreshToken));
using (new FakturoidContext(server, Options(refreshToken: RefreshToken, cache: new RecordingCache()))) { }
_ = new FakturoidContext(() => NewClient(), Options());
Check(server.Take().Length == 0, "a constructor sent a request");

// 12. The documented permission and scope values are constants, and the properties keep every other value as it came.
Check(FakturoidUserPermissions.Owner == "owner" && FakturoidUserPermissions.Read == "read", "permission constants");
Check(FakturoidAllowedScopes.Invoices == "invoices" && FakturoidAllowedScopes.Expenses == "expenses" && FakturoidAllowedScopes.Reports == "reports", "scope constants");
const string userJson = """
{"id":7,"full_name":"Example User","permission":"owner","allowed_scope":["invoices","reports"],"default_account":"example-account",
 "accounts":[{"slug":"example-account","name":"Example","permission":"read","allowed_scope":["expenses"]},
             {"slug":"other-account","name":"Other","permission":"future_value","allowed_scope":["future_scope","invoices"]}]}
""";
var parsedUser = JsonSerializer.Deserialize<FakturoidUser>(userJson, create)!;
Check(parsedUser.Permission == FakturoidUserPermissions.Owner && parsedUser.AllowedScope.SequenceEqual([FakturoidAllowedScopes.Invoices, FakturoidAllowedScopes.Reports]), "user permission and scopes");
Check(parsedUser.Accounts[0].Permission == FakturoidUserPermissions.Read && parsedUser.Accounts[0].AllowedScope.SequenceEqual([FakturoidAllowedScopes.Expenses]), "account permission and scopes");
Check(parsedUser.Accounts[1].Permission == "future_value" && parsedUser.Accounts[1].AllowedScope.SequenceEqual(["future_scope", "invoices"]), "an unknown value is kept verbatim");

Console.WriteLine(failures == 0 ? "serialization check OK" : $"{failures} check(s) failed");
return failures == 0 ? 0 : 1;

/// <summary>Counts and refuses every request, so the check never reaches the network.</summary>
sealed class NoNetworkHandler : HttpMessageHandler {
    public int Requests;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        Interlocked.Increment(ref this.Requests);
        throw new InvalidOperationException("The check sent a request to " + request.RequestUri);
    }
}

/// <summary>A request as the fake server received it, copied before the library disposes it.</summary>
record Recorded(string Method, string Uri, string? Authorization, string? UserAgent, string Accept, string Body);

/// <summary>Answers the token, revoke, user.json and account.json endpoints like Fakturoid and records every request; <see cref="Override"/> answers first when it returns a response.</summary>
sealed class FakeServer : HttpMessageHandler {
    private readonly List<Recorded> requests = [];
    private int tokens;
    public Func<Recorded, HttpResponseMessage?>? Override;

    /// <summary>The lifetime in seconds of the access tokens it issues.</summary>
    public int ExpiresIn = 7200;

    /// <summary>The access token issued last.</summary>
    public string LastToken => "token-" + Volatile.Read(ref this.tokens);

    /// <summary>Returns the requests received since the last call and forgets them.</summary>
    public Recorded[] Take() { lock (this.requests) { var taken = this.requests.ToArray(); this.requests.Clear(); return taken; } }

    public static HttpResponseMessage Json(HttpStatusCode status, string body) => new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
        var recorded = new Recorded(request.Method.Method, request.RequestUri!.AbsoluteUri, request.Headers.Authorization?.ToString(),
            request.Headers.TryGetValues("User-Agent", out var agents) ? string.Join(" ", agents) : null, request.Headers.Accept.ToString(),
            request.Content == null ? "" : await request.Content.ReadAsStringAsync(cancellationToken));
        lock (this.requests) this.requests.Add(recorded);
        var response = this.Override?.Invoke(recorded) ?? recorded.Uri switch {
            FakturoidContext.ACCESS_TOKEN_URL => Json(HttpStatusCode.OK, $"{{\"access_token\":\"token-{Interlocked.Increment(ref this.tokens)}\",\"token_type\":\"Bearer\",\"expires_in\":{this.ExpiresIn}}}"),
            FakturoidContext.REVOKE_TOKEN_URL => new HttpResponseMessage(HttpStatusCode.OK),
            "https://app.fakturoid.cz/api/v3/user.json" => Json(HttpStatusCode.OK,
                "{\"id\":7,\"full_name\":\"Check User\",\"default_account\":\"first-account\",\"accounts\":[{\"slug\":\"first-account\",\"name\":\"First\"},{\"slug\":\"second-account\",\"name\":\"Second\"}]}"),
            var uri when uri.EndsWith("/account.json", StringComparison.Ordinal) => Json(HttpStatusCode.OK, "{\"name\":\"Check Account\"}"),
            _ => new HttpResponseMessage(HttpStatusCode.NotFound),
        };
        response.RequestMessage = request;
        return response;
    }
}

/// <summary>An in-memory access-token cache that logs every call and removes an entry only while it holds the given token; with <see cref="FailRemove"/> its remove logs the call and throws.</summary>
sealed class RecordingCache : IFakturoidAccessTokenCache {
    private readonly List<string> log = [];
    public readonly ConcurrentDictionary<string, FakturoidCachedAccessToken> Entries = new();
    public bool FailRemove;

    /// <summary>Returns the calls since the last call ("get key", "set key", "remove key") and forgets them.</summary>
    public string[] TakeLog() { lock (this.log) { var taken = this.log.ToArray(); this.log.Clear(); return taken; } }

    public Task<FakturoidCachedAccessToken?> GetAsync(string key, CancellationToken cancellationToken) {
        this.Log("get " + key);
        return Task.FromResult(this.Entries.TryGetValue(key, out var token) ? token : null);
    }

    public Task SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken) {
        this.Log("set " + key);
        this.Entries[key] = token;
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, string accessToken, CancellationToken cancellationToken) {
        this.Log("remove " + key);
        if (this.FailRemove) throw new TimeoutException("The cache timed out.");
        if (this.Entries.TryGetValue(key, out var token) && token.AccessToken == accessToken) this.Entries.TryRemove(KeyValuePair.Create(key, token));
        return Task.CompletedTask;
    }

    private void Log(string call) { lock (this.log) this.log.Add(call); }
}

/// <summary>A cache that is down: get throws, set returns a faulted task, remove is cancelled by itself.</summary>
sealed class ThrowingCache : IFakturoidAccessTokenCache {
    public string Calls = "";

    public Task<FakturoidCachedAccessToken?> GetAsync(string key, CancellationToken cancellationToken) {
        this.Calls = (this.Calls + " get").Trim();
        throw new InvalidOperationException("The cache is down.");
    }

    public Task SetAsync(string key, FakturoidCachedAccessToken token, CancellationToken cancellationToken) {
        this.Calls = (this.Calls + " set").Trim();
        return Task.FromException(new TimeoutException("The cache timed out."));
    }

    public Task RemoveAsync(string key, string accessToken, CancellationToken cancellationToken) {
        this.Calls = (this.Calls + " remove").Trim();
        throw new OperationCanceledException("The cache cancelled the call.");
    }
}
