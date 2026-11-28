using System.Text.Json.Serialization;

namespace CreigPlay.Playback;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LyricsSource
{
    Lrclib,

    NetEase,

    Kugou,
    Karalyr,
    BetterLyrics
}
