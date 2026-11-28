using System.Text.Json.Serialization;

namespace CreigPlay.Playback.Engine.Spotify.Api;

public sealed record SpotifyTrackDto
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("duration_ms")]
    public long DurationMilliseconds { get; init; }

    [JsonPropertyName("album")]
    public SpotifyAlbumDto? Album { get; init; }

    [JsonPropertyName("artists")]
    public IReadOnlyList<SpotifyArtistDto>? Artists { get; init; }
}
