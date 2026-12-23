using System.Text.Json;
using System.Text.Json.Serialization;

namespace KingDeeApi.Http;

internal static class KingDeeJson
{
    public static JsonSerializerOptions SerializerOptions { get; } = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}
