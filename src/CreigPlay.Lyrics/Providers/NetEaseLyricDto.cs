using System.Text.Json.Serialization;

namespace CreigPlay.Lyrics.Providers;

public sealed record NetEaseLyricDto
{
    [JsonPropertyName("lrc")]
    public NetEaseLyricSectionDto? Original { get; init; }

    [JsonPropertyName("tlyric")]
    public NetEaseLyricSectionDto? Translation { get; init; }
}

public sealed record NetEaseLyricSectionDto
{
    [JsonPropertyName("lyric")]
    public string? Lyric { get; init; }
}
