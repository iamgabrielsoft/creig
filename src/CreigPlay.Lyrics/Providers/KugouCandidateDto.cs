using System.Text.Json.Serialization;

namespace CreigPlay.Lyrics.Providers;

public sealed record KugouCandidateDto
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("accesskey")]
    public string? AccessKey { get; init; }

    [JsonPropertyName("song")]
    public string? Song { get; init; }

    [JsonPropertyName("singer")]
    public string? Singer { get; init; }

    [JsonPropertyName("duration")]
    public long DurationMilliseconds { get; init; }
}
