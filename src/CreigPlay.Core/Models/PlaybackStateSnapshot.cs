namespace CreigPlay.Core.Models;

public sealed record PlaybackStateSnapshot(
    TrackMetadata? Track,
    PlaybackProgress Progress,
    string SourceName,
    PlaybackError? Error = null)
{
    public bool HasActiveTrack => Track is not null && Track.HasIdentity;
}
