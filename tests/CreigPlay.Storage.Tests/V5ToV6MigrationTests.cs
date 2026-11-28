using CreigPlay.Storage.Core.Migrations;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class V5ToV6MigrationTests
{
    [Fact]
    public void Apply_UpgradesV5SettingsToV6()
    {
        var migration = new V5ToV6Migration();
        Assert.Equal(5, migration.FromVersion);
        Assert.Equal(6, migration.ToVersion);

        var result = migration.Apply(SettingsDefaults.Create());
        Assert.NotNull(result);
    }
}
