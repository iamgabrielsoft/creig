using CreigPlay.Storage.Core.Migrations;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class V2ToV3MigrationTests
{
    [Fact]
    public void Apply_UpgradesV2SettingsToV3()
    {
        var migration = new V2ToV3Migration();
        Assert.Equal(2, migration.FromVersion);
        Assert.Equal(3, migration.ToVersion);

        var result = migration.Apply(SettingsDefaults.Create());
        Assert.NotNull(result);
    }
}
