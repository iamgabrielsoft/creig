using System.Text.Json.Serialization;

namespace CreigPlay.Lyrics.Providers;

public sealed record KugouDownloadDto
{
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    [JsonPropertyName("fmt")]
    public string? Format { get; init; }
}
