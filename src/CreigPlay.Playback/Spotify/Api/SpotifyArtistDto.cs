using System.Text.Json.Serialization;

namespace CreigPlay.Playback.Engine.Spotify.Api;

public sealed record SpotifyArtistDto
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
