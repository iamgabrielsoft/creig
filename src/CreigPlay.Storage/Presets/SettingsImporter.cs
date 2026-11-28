using System.Text.Json;
using CreigPlay.Storage.Core.Serialization;
using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Presets;

public static class SettingsImporter
{
    public static SettingsSnapshot? ImportJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            var snapshot = JsonSerializer.Deserialize<SettingsSnapshot>(json, StorageJsonOptions.Default);
            return snapshot is null ? null : SettingsClamper.Clamp(snapshot);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
