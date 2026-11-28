using CreigPlay.Storage.Core.Migrations;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class V4ToV5MigrationTests
{
    [Fact]
    public void Apply_UpgradesV4SettingsToV5()
    {
        var migration = new V4ToV5Migration();
        Assert.Equal(4, migration.FromVersion);
        Assert.Equal(5, migration.ToVersion);

        var result = migration.Apply(SettingsDefaults.Create());
        Assert.NotNull(result);
    }
}
