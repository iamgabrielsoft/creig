using System.Text.Json;
using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Time;
using CreigPlay.Storage.Core.Migrations;
using CreigPlay.Storage.Core.Serialization;

namespace CreigPlay.Storage.Core.Settings;

public sealed class JsonSettingsRepository : ISettingsRepository<SettingsSnapshot>
{
    private readonly string _path;
    private readonly AtomicFileWriter _writer;
    private readonly SafeFileReader _reader;
    private readonly SettingsMigrationPipeline _migrations;
    private readonly IClock _clock;

    public JsonSettingsRepository(
        string path,
        IFileSystem? fileSystem = null,
        SettingsMigrationPipeline? migrations = null,
        IClock? clock = null)
    {
        var fs = fileSystem ?? PhysicalFileSystem.Instance;
        _path = path;
        _writer = new AtomicFileWriter(fs);
        _reader = new SafeFileReader(fs);
        _migrations = migrations ?? SettingsMigrationPipeline.CreateDefault();
        _clock = clock ?? SystemClock.Instance;
    }

    public SettingsSnapshot Load()
    {
        var envelope = _reader.ReadJson<SettingsEnvelope>(_path);
        if (envelope?.Settings is not null)
            return SettingsClamper.Clamp(_migrations.Migrate(envelope.SchemaVersion, envelope.Settings));

        var raw = _reader.ReadJson<SettingsSnapshot>(_path);
        return raw is null ? SettingsDefaults.Create() : SettingsClamper.Clamp(raw);
    }

    public void Save(SettingsSnapshot settings)
    {
        var clamped = SettingsClamper.Clamp(settings);
        var envelope = new SettingsEnvelope(SettingsSchemaVersion.Current, clamped, _clock.UtcNow);
        _writer.WriteAllText(_path, JsonSerializer.Serialize(envelope, StorageJsonOptions.Default));
    }
}
