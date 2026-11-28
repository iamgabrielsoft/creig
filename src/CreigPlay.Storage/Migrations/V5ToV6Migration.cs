using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Migrations;

public sealed class V5ToV6Migration : ISettingsMigration
{
    public int FromVersion => SettingsSchemaVersion.V5;
    public int ToVersion => SettingsSchemaVersion.V6;

    public SettingsSnapshot Apply(SettingsSnapshot settings) =>
        settings with { Language = string.IsNullOrWhiteSpace(settings.Language) ? null : settings.Language };
}
