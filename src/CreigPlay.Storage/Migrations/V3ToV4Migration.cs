using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Migrations;

public sealed class V3ToV4Migration : ISettingsMigration
{
    public int FromVersion => SettingsSchemaVersion.V3;
    public int ToVersion => SettingsSchemaVersion.V4;

    public SettingsSnapshot Apply(SettingsSnapshot settings) =>
        settings with { TrackLyricOffsets = settings.TrackLyricOffsets ?? new Dictionary<string, double>() };
}
