using System.Text.Json;
using CreigPlay.Storage.Core.Serialization;
using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Presets;

public static class SettingsExporter
{
    public static string ExportJson(SettingsSnapshot settings) =>
        JsonSerializer.Serialize(SettingsClamper.Clamp(settings), StorageJsonOptions.Default);
}
