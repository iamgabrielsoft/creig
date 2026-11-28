using CreigPlay.Storage.Core.Migrations;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class V6ToV7MigrationTests
{
    [Fact]
    public void Apply_UpgradesV6SettingsToV7()
    {
        var migration = new V6ToV7Migration();
        Assert.Equal(6, migration.FromVersion);
        Assert.Equal(7, migration.ToVersion);

        var result = migration.Apply(SettingsDefaults.Create());
        Assert.NotNull(result);
    }
}
