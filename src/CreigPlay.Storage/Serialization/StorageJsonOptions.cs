using System.Text.Json;
using System.Text.Json.Serialization;

namespace CreigPlay.Storage.Core.Serialization;

public static class StorageJsonOptions
{
    public static JsonSerializerOptions Default { get; } = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}
