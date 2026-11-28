using System.Text.Json.Serialization;

namespace CreigPlay.Playback.Engine.Spotify.Api;

public sealed record SpotifyCurrentlyPlayingDto
{
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }

    [JsonPropertyName("progress_ms")]
    public long? ProgressMilliseconds { get; init; }

    [JsonPropertyName("is_playing")]
    public bool IsPlaying { get; init; }

    [JsonPropertyName("currently_playing_type")]
    public string? CurrentlyPlayingType { get; init; }

    [JsonPropertyName("item")]
    public SpotifyTrackDto? Item { get; init; }

    [JsonPropertyName("device")]
    public SpotifyDeviceDto? Device { get; init; }
}
