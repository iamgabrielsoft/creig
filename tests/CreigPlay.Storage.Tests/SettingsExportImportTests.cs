using CreigPlay.Storage.Core.Presets;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class SettingsExportImportTests
{
    [Fact]
    public void ExportAndImport_RoundTripsSnapshotJson()
    {
        var original = SettingsDefaults.Create() with { FontSize = 38, Opacity = 0.85 };
        var json = SettingsExporter.ExportJson(original);
        var imported = SettingsImporter.ImportJson(json);

        Assert.NotNull(imported);
        Assert.Equal(38, imported!.FontSize);
        Assert.Equal(0.85, imported.Opacity, 4);
    }
}
