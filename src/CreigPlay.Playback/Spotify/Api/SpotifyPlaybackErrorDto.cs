using System.Text.Json.Serialization;

namespace CreigPlay.Playback.Engine.Spotify.Api;

public sealed record SpotifyPlaybackErrorDto
{
    [JsonPropertyName("status")]
    public int Status { get; init; }

    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonPropertyName("reason")]
    public string? Reason { get; init; }
}
