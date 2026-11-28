using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Migrations;

public sealed class V4ToV5Migration : ISettingsMigration
{
    public int FromVersion => SettingsSchemaVersion.V4;
    public int ToVersion => SettingsSchemaVersion.V5;

    public SettingsSnapshot Apply(SettingsSnapshot settings) =>
        settings with { OverlayPlacement = string.IsNullOrWhiteSpace(settings.OverlayPlacement) ? "Custom" : settings.OverlayPlacement };
}
