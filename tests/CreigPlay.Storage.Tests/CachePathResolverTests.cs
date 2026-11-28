using CreigPlay.Storage.Core.Paths;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class CachePathResolverTests
{
    [Fact]
    public void ResolveEntryFile_BuildsJsonFileUnderCacheDirectory()
    {
        var resolver = new CachePathResolver(new AppDataPaths("/data/app"));
        var file = resolver.ResolveEntryFile("abc123");

        Assert.EndsWith("abc123.json", file, StringComparison.Ordinal);
    }
}
