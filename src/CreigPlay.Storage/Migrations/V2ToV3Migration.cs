using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Migrations;

public sealed class V2ToV3Migration : ISettingsMigration
{
    public int FromVersion => SettingsSchemaVersion.V2;
    public int ToVersion => SettingsSchemaVersion.V3;

    public SettingsSnapshot Apply(SettingsSnapshot settings) =>
        settings with { LyricsSources = LyricsSourceNormalizer.Normalize(settings.LyricsSources) };
}
