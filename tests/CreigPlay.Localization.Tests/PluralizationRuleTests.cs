using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Localization.Tests;

public sealed class PluralizationRuleTests
{
    [Fact]
    public void Resolve_HandlesZeroOneFewManyAndOtherCategories()
    {
        Assert.Equal(PluralCategory.Zero, PluralizationRule.Resolve("en-US", 0));
        Assert.Equal(PluralCategory.One, PluralizationRule.Resolve("en-US", 1));
        Assert.Equal(PluralCategory.Other, PluralizationRule.Resolve("en-US", 5));
        Assert.Equal(PluralCategory.Few, PluralizationRule.Resolve("pl-PL", 3));
        Assert.Equal(PluralCategory.Many, PluralizationRule.Resolve("pl-PL", 12));
        Assert.Equal(PluralCategory.Few, PluralizationRule.Resolve("cs-CZ", 2));
    }
}
