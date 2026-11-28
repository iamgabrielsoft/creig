using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Integration.Tests;

public sealed class LocalizationBundleIntegrationTests
{
    [Fact]
    public void AllEighteenSupportedLocales_PassCompletenessValidationFromDisk()
    {
        var repoRoot = FindRepoRoot();
        var resourcesDir = Path.Combine(repoRoot, "src", "CreigPlay.Localization", "Resources");
        var loader = new LocaleResourceLoader();

        foreach (var locale in LocaleCatalog.Supported)
        {
            var file = Path.Combine(resourcesDir, $"{locale.Code}.json");
            Assert.True(File.Exists(file));

            var entries = loader.LoadFromFile(file);
            var report = LocalizationCompletenessValidator.Validate(locale.Code, entries);
            Assert.True(report.IsValid);
        }
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "CreigPlay.sln")))
                return dir.FullName;
            dir = dir.Parent;
        }

        return Directory.GetCurrentDirectory();
    }
}
