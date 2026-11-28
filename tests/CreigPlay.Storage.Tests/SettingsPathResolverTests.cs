using CreigPlay.Storage.Core.Paths;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class SettingsPathResolverTests
{
    [Fact]
    public void Resolve_UsesOverrideWhenProvided()
    {
        var resolver = new SettingsPathResolver(new AppDataPaths("/data/app"));
        Assert.Equal("/override/settings.json", resolver.Resolve("/override/settings.json"));
        Assert.Contains("/data/app", resolver.Resolve(null), StringComparison.Ordinal);
    }
}
