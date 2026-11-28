using System.Text.Json.Serialization;

namespace CreigPlay.Playback.Engine.Spotify.Api;

public sealed record SpotifyAlbumDto
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
