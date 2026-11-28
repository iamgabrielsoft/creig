using System.Text.Json.Serialization;

namespace CreigPlay.Lyrics.Providers;

public sealed record NetEaseSearchDto
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("duration")]
    public long DurationMilliseconds { get; init; }
}
