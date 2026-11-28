using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Localization.Tests;

public sealed class LocaleFallbackChainTests
{
    [Fact]
    public void RegionalLocales_PointToParentFallbackLocale()
    {
        var frCa = LocaleCatalog.FindOrDefault("fr-CA");
        var esMx = LocaleCatalog.FindOrDefault("es-MX");
        var ptPt = LocaleCatalog.FindOrDefault("pt-PT");

        Assert.Equal("fr-FR", frCa.FallbackCode);
        Assert.Equal("es-ES", esMx.FallbackCode);
        Assert.Equal("pt-BR", ptPt.FallbackCode);
    }
}
