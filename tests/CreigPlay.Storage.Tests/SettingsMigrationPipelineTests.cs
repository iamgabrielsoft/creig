using CreigPlay.Storage.Core.Migrations;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class SettingsMigrationPipelineTests
{
    [Fact]
    public void Migrate_AppliesAllStepsFromV1ToCurrentAndClampsValidly()
    {
        var pipeline = SettingsMigrationPipeline.CreateDefault();
        var initial = SettingsDefaults.Create() with { FontSize = 200, Opacity = 2.0 };

        var migrated = SettingsClamper.Clamp(pipeline.Migrate(SettingsSchemaVersion.V1, initial));
        var validation = SettingsValidator.Validate(migrated);

        Assert.True(validation.IsValid);
    }
}
