using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage.Core.Migrations;

public interface ISettingsMigration
{
    int FromVersion { get; }
    int ToVersion { get; }
    SettingsSnapshot Apply(SettingsSnapshot settings);
}
