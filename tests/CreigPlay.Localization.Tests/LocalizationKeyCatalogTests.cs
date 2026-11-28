using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Localization.Tests;

public sealed class LocalizationKeyCatalogTests
{
    [Fact]
    public void RequiredKeys_AreUniqueAndNonEmpty()
    {
        var keys = LocalizationKeyCatalog.RequiredKeys;
        Assert.Equal(52, keys.Count);
        Assert.Equal(keys.Count, keys.Distinct(StringComparer.Ordinal).Count());
        Assert.All(keys, key => Assert.False(string.IsNullOrWhiteSpace(key)));
    }
}
