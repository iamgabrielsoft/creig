using System.Text.Json.Serialization;

namespace CreigPlay.Playback;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PlaybackSource
{
    Spotify,
    YouTubeMusic
}
