using System.Text.Json.Serialization;

namespace CreigPlay.Lyrics.Providers;

public sealed record BetterLyricsResponseDto
{
    [JsonPropertyName("score")]
    public double? Score { get; init; }

    [JsonPropertyName("ttml")]
    public string? Ttml { get; init; }
}
