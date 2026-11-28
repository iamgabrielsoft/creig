using System.Text.Json.Serialization;

namespace CreigPlay.Lyrics.Providers;

public sealed record KaralyrResponseDto
{
    [JsonPropertyName("syncedLyrics")]
    public string? SyncedLyrics { get; init; }

    [JsonPropertyName("plainLyrics")]
    public string? PlainLyrics { get; init; }
}
