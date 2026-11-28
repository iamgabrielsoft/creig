using System.Text.Json.Serialization;

namespace CreigPlay.Lyrics.Providers;

public sealed record KugouSearchDto
{
    [JsonPropertyName("filename")]
    public string? Filename { get; init; }

    [JsonPropertyName("duration")]
    public double DurationSeconds { get; init; }

    [JsonPropertyName("hash")]
    public string? Hash { get; init; }
}
