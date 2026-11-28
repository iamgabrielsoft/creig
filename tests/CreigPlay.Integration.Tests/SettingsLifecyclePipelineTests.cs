using CreigPlay.Storage.Core.Migrations;
using CreigPlay.Storage.Core.Presets;
using CreigPlay.Storage.Core.Serialization;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Integration.Tests;

public sealed class SettingsLifecyclePipelineTests
{
    [Fact]
    public void MigrateSaveExportImport_PreservesValidSettings()
    {
        var fs = new InMemoryFileSystem();
        var repo = new JsonSettingsRepository("/app/settings.json", fs);
        var pipeline = SettingsMigrationPipeline.CreateDefault();

        var legacy = SettingsDefaults.Create() with { FontSize = 36, OverlayWidth = 880, TextColor = "#FF38BDF8" };
        var upgraded = pipeline.Migrate(SettingsSchemaVersion.V1, legacy);

        repo.Save(upgraded);
        var reloaded = repo.Load();

        var exported = SettingsExporter.ExportJson(reloaded);
        var imported = SettingsImporter.ImportJson(exported);

        Assert.NotNull(imported);
        Assert.Equal(36, imported!.FontSize);
        Assert.Equal(880, imported.OverlayWidth);
        Assert.Equal("#FF38BDF8", imported.TextColor);
    }
}
