using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Localization.Tests;

public sealed class LocalizationCompletenessValidatorTests
{
    [Fact]
    public void Validate_DetectsMissingEmptyAndExtraKeys()
    {
        var candidate = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [LocalizationKeyCatalog.AppTitle] = "CreigPlay",
            [LocalizationKeyCatalog.TrayExit] = "   ",
            ["Unexpected_Key"] = "value"
        };

        var report = LocalizationCompletenessValidator.Validate(
            "en-US",
            candidate,
            [LocalizationKeyCatalog.AppTitle, LocalizationKeyCatalog.TrayExit, LocalizationKeyCatalog.ThemeLabel]);

        Assert.False(report.IsValid);
        Assert.Contains(LocalizationKeyCatalog.ThemeLabel, report.MissingKeys);
        Assert.Contains(LocalizationKeyCatalog.TrayExit, report.EmptyKeys);
        Assert.Contains("Unexpected_Key", report.ExtraKeys);
    }
}
