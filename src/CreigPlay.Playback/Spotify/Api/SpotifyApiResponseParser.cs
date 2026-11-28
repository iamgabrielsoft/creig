using System.Text.Json;
using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Spotify.Api;

public static class SpotifyApiResponseParser
{
    public static PlaybackStateSnapshot? ParseCurrentlyPlaying(string json, DateTimeOffset sampledAtUtc)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        var dto = JsonSerializer.Deserialize<SpotifyCurrentlyPlayingDto>(json);
        if (dto?.Item is null || string.IsNullOrWhiteSpace(dto.Item.Name))
            return null;

        var artists = dto.Item.Artists is null
            ? string.Empty
            : string.Join(", ", dto.Item.Artists.Select(a => a.Name).Where(n => !string.IsNullOrWhiteSpace(n)));

        var track = new TrackMetadata(
            new TrackId(dto.Item.Id ?? string.Empty),
            dto.Item.Name,
            artists,
            TimeSpan.FromMilliseconds(Math.Max(0, dto.Item.DurationMilliseconds)),
            dto.Item.Album?.Name);

        var progress = new PlaybackProgress(
            TimeSpan.FromMilliseconds(Math.Max(0, dto.ProgressMilliseconds ?? 0)),
            track.Duration,
            dto.IsPlaying,
            sampledAtUtc);

        return new PlaybackStateSnapshot(track, progress, "Spotify");
    }
}
