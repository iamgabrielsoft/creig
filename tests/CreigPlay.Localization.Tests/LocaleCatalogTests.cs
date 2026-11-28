using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Localization.Tests;

public sealed class LocaleCatalogTests
{
    [Fact]
    public void Supported_ContainsAllEighteenLocales()
    {
        Assert.Equal(18, LocaleCatalog.Supported.Count);
        Assert.Equal("en-US", LocaleCatalog.DefaultLocaleCode);
    }

    [Fact]
    public void FindOrDefault_MatchesExactPrefixOrFallback()
    {
        Assert.Equal("fr-CA", LocaleCatalog.FindOrDefault("fr-CA").Code);
        Assert.Equal("es-ES", LocaleCatalog.FindOrDefault("es").Code);
        Assert.Equal("en-US", LocaleCatalog.FindOrDefault("unknown-locale").Code);
    }
}
