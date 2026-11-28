using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Migrations;

public sealed class V6ToV7Migration : ISettingsMigration
{
    public int FromVersion => SettingsSchemaVersion.V6;
    public int ToVersion => SettingsSchemaVersion.V7;

    public SettingsSnapshot Apply(SettingsSnapshot settings) =>
        settings with { ShowTranslation = true };
}
