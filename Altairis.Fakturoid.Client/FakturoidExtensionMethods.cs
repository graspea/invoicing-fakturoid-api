using System.Text.Json;

namespace Altairis.Fakturoid.Client;

internal static class FakturoidExtensionMethods {

    /// <summary>
    /// Serializes a request body to JSON. A null value gives an empty string, which is sent as empty content.
    /// </summary>
    public static string FakturoidJsonContent(object value, JsonSerializerOptions options) => value == null ? string.Empty : JsonSerializer.Serialize(value, value.GetType(), options);

}
