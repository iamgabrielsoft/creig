using System.Text.Json.Serialization;

namespace CreigPlay.Lyrics.Providers;

public sealed record LrclibResponseDto
{
    [JsonPropertyName("trackName")]
    public string? TrackName { get; init; }

    [JsonPropertyName("artistName")]
    public string? ArtistName { get; init; }

    [JsonPropertyName("duration")]
    public double? Duration { get; init; }

    [JsonPropertyName("syncedLyrics")]
    public string? SyncedLyrics { get; init; }

    [JsonPropertyName("plainLyrics")]
    public string? PlainLyrics { get; init; }
}
