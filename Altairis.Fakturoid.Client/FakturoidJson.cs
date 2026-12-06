using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Altairis.Fakturoid.Client;

/// <summary>Marks a member the API returns but never accepts; it is read, never written.</summary>
[AttributeUsage(AttributeTargets.Property)]
internal sealed class FakturoidReadOnlyAttribute : Attribute { }

/// <summary>Marks a member sent on create only; update (PATCH) bodies skip it.</summary>
[AttributeUsage(AttributeTargets.Property)]
internal sealed class FakturoidCreateOnlyAttribute : Attribute { }

/// <summary>Writes a date-only API attribute as yyyy-MM-dd; reads any ISO 8601 date or date-time.</summary>
internal sealed class FakturoidDateConverter : JsonConverter<DateTime> {
    /// <summary>Reads an ISO 8601 date or date-time.</summary>
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.GetDateTime();

    /// <summary>Writes the date part as yyyy-MM-dd.</summary>
    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) => writer.WriteStringValue(value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
}

/// <summary>Reads an integer the API may return as a number, a numeric string, null or an empty string (empty = null).</summary>
internal sealed class FakturoidBlankAsNullInt32Converter : JsonConverter<int?> {
    /// <summary>Reads a number, a numeric string, null or an empty string.</summary>
    public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
        if (reader.TokenType == JsonTokenType.Null) return null;
        if (reader.TokenType == JsonTokenType.Number) return reader.GetInt32();
        var text = reader.GetString();
        return string.IsNullOrWhiteSpace(text) ? null : int.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
    }

    /// <summary>Writes a number, or null.</summary>
    public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options) {
        if (value.HasValue) writer.WriteNumberValue(value.Value); else writer.WriteNullValue();
    }
}

/// <summary>Serializer options shared by the whole library.</summary>
internal static class FakturoidJson {
    /// <summary>Reading responses and create (POST) bodies.</summary>
    internal static readonly JsonSerializerOptions Options = Create(forUpdate: false);

    /// <summary>Update (PATCH) bodies: as <see cref="Options"/>, minus create-only members.</summary>
    internal static readonly JsonSerializerOptions UpdateOptions = Create(forUpdate: true);

    /// <summary>Deserializes a response body with <see cref="Options"/>.</summary>
    internal static T Deserialize<T>(string json) => JsonSerializer.Deserialize<T>(json, Options);

    private static JsonSerializerOptions Create(bool forUpdate) => new() {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { Modifier(forUpdate) } },
    };

    private static Action<JsonTypeInfo> Modifier(bool forUpdate) => typeInfo => {
        if (typeInfo.Kind != JsonTypeInfoKind.Object) return;
        foreach (var property in typeInfo.Properties) {
            // Attachments: only entries with DataUrl (uploads) are written; entries read from the API never are, and without uploads the member is null, so omitted.
            if (property.PropertyType == typeof(List<FakturoidAttachment>) && property.Get is { } getAttachments) {
                property.Get = obj => getAttachments(obj) is List<FakturoidAttachment> list && list.Any(a => a.DataUrl != null) ? list.Where(a => a.DataUrl != null).ToList() : null;
            }
            var provider = property.AttributeProvider;
            if (provider == null) continue;
            if (provider.IsDefined(typeof(FakturoidReadOnlyAttribute), true) || (forUpdate && provider.IsDefined(typeof(FakturoidCreateOnlyAttribute), true))) {
                property.ShouldSerialize = static (_, _) => false;
                continue;
            }
            // Convention: an instance method bool ShouldSerialize<Member>() gates the member.
            // A custom ShouldSerialize replaces the WhenWritingNull default, so "value != null" restores it (covered by Checks/serialization-check.cs).
            if (provider is PropertyInfo pi) {
                var method = pi.DeclaringType.GetMethod("ShouldSerialize" + pi.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
                if (method != null && method.ReturnType == typeof(bool)) {
                    var previous = property.ShouldSerialize;
                    property.ShouldSerialize = (obj, value) => value != null && (bool)method.Invoke(obj, null) && (previous == null || previous(obj, value));
                }
            }
        }
    };
}
