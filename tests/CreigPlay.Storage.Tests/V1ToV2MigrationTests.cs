using CreigPlay.Storage.Core.Migrations;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class V1ToV2MigrationTests
{
    [Fact]
    public void Apply_UpgradesV1SettingsToV2()
    {
        var migration = new V1ToV2Migration();
        Assert.Equal(1, migration.FromVersion);
        Assert.Equal(2, migration.ToVersion);

        var result = migration.Apply(SettingsDefaults.Create());
        Assert.NotNull(result);
    }
}
