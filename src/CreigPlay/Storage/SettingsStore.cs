using System.IO;
using System.Text.Json;
using CreigPlay.Core.Models;
using CreigPlay.Playback;
using CreigPlay.Storage.Core.Paths;
using CreigPlay.Storage.Core.Serialization;
using CreigPlay.Storage.Core.Settings;

namespace CreigPlay.Storage;

public sealed class SettingsStore
{
    public const string SpotifyClientIdEnvironmentVariable =
        "CREIGPLAY_SPOTIFY_CLIENT_ID";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _settingsPath;
    private readonly AtomicFileWriter _writer = new(PhysicalFileSystem.Instance);

    internal SettingsStore(string settingsPath) => _settingsPath = settingsPath;

    public SettingsStore()
    {
        _settingsPath = new AppDataPaths().SettingsFile;
    }

    public AppSettings Load()
    {
        var settings = new AppSettings();
        string? legacyClientId = null;

        try
        {
            if (PhysicalFileSystem.Instance.FileExists(_settingsPath))
            {
                var json = PhysicalFileSystem.Instance.ReadAllText(_settingsPath);
                settings = JsonSerializer.Deserialize<AppSettings>(json) ?? settings;
                using var document = JsonDocument.Parse(json);
                if (document.RootElement.TryGetProperty("SpotifyClientId", out var clientIdElement) &&
                    clientIdElement.ValueKind == JsonValueKind.String)
                {
                    legacyClientId = clientIdElement.GetString();
                }
            }
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
        }

        var environmentClientId = ReadSpotifyClientIdEnvironmentVariable();
        if (!string.IsNullOrWhiteSpace(environmentClientId))
        {
            settings.SpotifyClientId = environmentClientId.Trim();
        }
        else if (!string.IsNullOrWhiteSpace(legacyClientId))
        {
            settings.SpotifyClientId = legacyClientId.Trim();
            TrySaveSpotifyClientIdEnvironmentVariable(settings.SpotifyClientId);
        }

        if (legacyClientId is not null)
        {
            try
            {
                Save(settings);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }

        settings.TrackLyricOffsets ??= new Dictionary<string, double>();
        settings.LyricsSources = NormalizeLyricsSources(settings.LyricsSources);
        return settings;
    }

    internal static List<LyricsSourceOption> NormalizeLyricsSources(
        List<LyricsSourceOption>? configured)
    {
        var entries = configured?
            .Where(option => Enum.IsDefined(option.Source))
            .Select((option, index) => new SourcePriorityEntry(option.Source.ToString(), option.Enabled, index))
            .ToList();

        var normalized = LyricsSourceNormalizer.Normalize(entries);
        var result = new List<LyricsSourceOption>(normalized.Count);
        foreach (var entry in normalized)
        {
            if (Enum.TryParse<LyricsSource>(entry.SourceId, ignoreCase: true, out var source))
            {
                result.Add(new LyricsSourceOption
                {
                    Source = source,
                    Enabled = entry.Enabled
                });
            }
        }

        return result;
    }

    public void Save(AppSettings settings)
    {
        _writer.WriteAllText(_settingsPath, JsonSerializer.Serialize(settings, JsonOptions));
    }

    public void SaveSpotifyClientIdEnvironmentVariable(string clientId)
    {
        var value = string.IsNullOrWhiteSpace(clientId) ? null : clientId.Trim();
        Environment.SetEnvironmentVariable(
            SpotifyClientIdEnvironmentVariable,
            value,
            EnvironmentVariableTarget.Process);
        Environment.SetEnvironmentVariable(
            SpotifyClientIdEnvironmentVariable,
            value,
            EnvironmentVariableTarget.User);
    }

    private static string? ReadSpotifyClientIdEnvironmentVariable()
    {
        return Environment.GetEnvironmentVariable(
                   SpotifyClientIdEnvironmentVariable,
                   EnvironmentVariableTarget.User)
               ?? Environment.GetEnvironmentVariable(SpotifyClientIdEnvironmentVariable);
    }

    private void TrySaveSpotifyClientIdEnvironmentVariable(string clientId)
    {
        try
        {
            SaveSpotifyClientIdEnvironmentVariable(clientId);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException)
        {
        }
    }
}
