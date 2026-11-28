using System.IO;
using System.Text.Json;
using CreigPlay.Core.Time;
using CreigPlay.Storage.Core.Paths;
using CreigPlay.Storage.Core.Serialization;

namespace CreigPlay.Playback;

internal sealed record SpotifyRateLimitState(
    string ClientId,
    DateTimeOffset RetryAt);

internal sealed class SpotifyRateLimitStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly string _statePath;
    private readonly AtomicFileWriter _writer = new(PhysicalFileSystem.Instance);

    public SpotifyRateLimitStore(string? statePath = null)
    {
        _statePath = string.IsNullOrWhiteSpace(statePath)
            ? new AppDataPaths().SpotifyRateLimitFile
            : statePath;
    }

    public DateTimeOffset Load(string? clientId)
    {
        if (string.IsNullOrWhiteSpace(clientId))
            return DateTimeOffset.MinValue;

        try
        {
            if (!PhysicalFileSystem.Instance.FileExists(_statePath))
                return DateTimeOffset.MinValue;

            var state = JsonSerializer.Deserialize<SpotifyRateLimitState>(
                PhysicalFileSystem.Instance.ReadAllText(_statePath),
                JsonOptions);
            if (state is null ||
                !string.Equals(state.ClientId, clientId, StringComparison.Ordinal) ||
                state.RetryAt <= SystemClock.Instance.UtcNow)
            {
                return DateTimeOffset.MinValue;
            }

            return state.RetryAt;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return DateTimeOffset.MinValue;
        }
    }

    public void Save(string? clientId, DateTimeOffset retryAt)
    {
        if (string.IsNullOrWhiteSpace(clientId))
            return;

        try
        {
            var state = new SpotifyRateLimitState(clientId, retryAt);
            _writer.WriteAllText(_statePath, JsonSerializer.Serialize(state, JsonOptions));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
