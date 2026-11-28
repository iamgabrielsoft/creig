using CreigPlay.Core.Models;

namespace CreigPlay.Presentation.Mappers;

public static class PlaybackHeaderFormatter
{
    public static string Format(TrackMetadata? track)
    {
        if (track is null || string.IsNullOrWhiteSpace(track.Title))
            return string.Empty;

        return string.IsNullOrWhiteSpace(track.Artist)
            ? track.Title
            : $"{track.Artist} · {track.Title}";
    }
}
