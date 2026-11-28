using CreigPlay.Storage.Core.Migrations;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class V3ToV4MigrationTests
{
    [Fact]
    public void Apply_UpgradesV3SettingsToV4()
    {
        var migration = new V3ToV4Migration();
        Assert.Equal(3, migration.FromVersion);
        Assert.Equal(4, migration.ToVersion);

        var result = migration.Apply(SettingsDefaults.Create());
        Assert.NotNull(result);
    }
}
