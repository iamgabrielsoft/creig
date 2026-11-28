using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Migrations;

public sealed class SettingsMigrationPipeline
{
    private readonly IReadOnlyList<ISettingsMigration> _migrations;

    public SettingsMigrationPipeline(IEnumerable<ISettingsMigration> migrations)
    {
        _migrations = migrations.OrderBy(m => m.FromVersion).ToArray();
    }

    public static SettingsMigrationPipeline CreateDefault() => new(
    [
        new V1ToV2Migration(),
        new V2ToV3Migration(),
        new V3ToV4Migration(),
        new V4ToV5Migration(),
        new V5ToV6Migration(),
        new V6ToV7Migration()
    ]);

    public SettingsSnapshot Migrate(int fromVersion, SettingsSnapshot settings)
    {
        var currentVersion = Math.Max(SettingsSchemaVersion.V1, fromVersion);
        var current = settings;

        foreach (var migration in _migrations)
        {
            if (migration.FromVersion == currentVersion)
            {
                current = migration.Apply(current);
                currentVersion = migration.ToVersion;
            }
        }

        return current;
    }
}
