namespace CreigPlay.Storage.Core.Offsets;

public static class TrackOffsetKey
{
    public static string Build(string artist, string title) =>
        $"{artist.Trim().ToLowerInvariant()}::{title.Trim().ToLowerInvariant()}";
}
