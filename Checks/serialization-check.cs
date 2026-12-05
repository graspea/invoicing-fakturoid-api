#:project ../Altairis.Fakturoid.Client/Altairis.Fakturoid.Client.csproj
#:property PublishAot=false
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Altairis.Fakturoid.Client;
using Altairis.Fakturoid.Client.Models;
using Altairis.Fakturoid.Client.Proxies;

// Offline self-check of request serialization, error parsing and webhook parsing. Never calls the API.
const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Static;
var jsonType = typeof(FakturoidContext).Assembly.GetType("Altairis.Fakturoid.Client.FakturoidJson", true)!;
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

// 6. Error parsing (422 field errors, {error, error_description}, 429 headers).
var createAsync = typeof(FakturoidException).GetMethod("CreateAsync", Hidden)!;
async Task<FakturoidException> Fail(HttpStatusCode code, string body, params (string Name, string Value)[] headers) {
    var r = new HttpResponseMessage(code) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    foreach (var h in headers) r.Headers.TryAddWithoutValidation(h.Name, h.Value);
    return await (Task<FakturoidException>)createAsync.Invoke(null, [r])!;
}
var e422 = await Fail((HttpStatusCode)422, "{\"errors\":{\"number\":[\"has already been taken\"]}}");
Check(e422.Errors.Single().Key == "number" && e422.Errors.Single().Value == "has already been taken", "422 errors");
var e403 = await Fail(HttpStatusCode.Forbidden, "{\"error\":\"document_locked\",\"error_description\":\"Document is locked\"}");
Check(e403.ErrorCode == "document_locked" && e403.Message.EndsWith(": Document is locked"), "403 " + e403.Message);
var e429 = await Fail((HttpStatusCode)429, "", ("X-RateLimit-Policy", "default;q=400;w=60"), ("X-RateLimit", "default;r=0;t=55"));
Check(e429 is FakturoidRateLimitException { PolicyQuantity: 400, PolicyInterval: 60, RemainingQuantity: 0, RemainingInterval: 55 }, "429 rate limit");

// 7. Webhook payload.
var payload = FakturoidWebhookPayload.Parse("{\"webhook_id\":5,\"event_name\":\"invoice_eet_status_changed\",\"created_at\":\"2027-01-07T22:01:02+01:00\",\"body\":{\"invoice\":{\"id\":9,\"eet\":true}}}");
Check(payload.EventName == FakturoidWebhookEvents.InvoiceEetStatusChanged && payload.GetBodyObject<FakturoidInvoice>("invoice").Id == 9
      && payload.GetBodyObject<FakturoidExpense>("expense") == null, "webhook payload");

Console.WriteLine(failures == 0 ? "serialization check OK" : $"{failures} check(s) failed");
return failures == 0 ? 0 : 1;
