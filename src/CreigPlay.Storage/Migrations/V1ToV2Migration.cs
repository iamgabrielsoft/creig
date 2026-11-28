using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Migrations;

public sealed class V1ToV2Migration : ISettingsMigration
{
    public int FromVersion => SettingsSchemaVersion.V1;
    public int ToVersion => SettingsSchemaVersion.V2;

    public SettingsSnapshot Apply(SettingsSnapshot settings) =>
        settings with { OverlayWidth = Math.Clamp(settings.OverlayWidth <= 0 ? 800 : settings.OverlayWidth, 160, 1600) };
}
