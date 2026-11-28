using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Localization.Tests;

public sealed class JsonLocalizationProviderTests
{
    [Fact]
    public void SetLocale_RaisesLocaleChangedAndReturnsKeyOnMissingResource()
    {
        var provider = new JsonLocalizationProvider();
        LocaleDescriptor? changedTo = null;
        provider.LocaleChanged += locale => changedTo = locale;

        provider.SetLocale("de-DE");
        Assert.Equal("de-DE", changedTo?.Code);
        Assert.Equal("NonExistent_Key", provider.GetString("NonExistent_Key"));
    }
}
