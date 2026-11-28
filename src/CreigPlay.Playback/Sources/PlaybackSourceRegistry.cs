using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Sources;

public sealed class PlaybackSourceRegistry
{
    private readonly Dictionary<string, PlaybackSourceDescriptor> _descriptors = new(StringComparer.OrdinalIgnoreCase);

    public PlaybackSourceRegistry()
    {
        Register(new PlaybackSourceDescriptor(
            "Spotify",
            "Spotify",
            new PlaybackCapabilities(true, true, true, false, true)));

        Register(new PlaybackSourceDescriptor(
            "YouTubeMusic",
            "YouTube Music",
            new PlaybackCapabilities(true, true, true, false, false)));

        Register(new PlaybackSourceDescriptor(
            "Demo",
            "Demo",
            new PlaybackCapabilities(true, true, true, true, false)));
    }

    public void Register(PlaybackSourceDescriptor descriptor) => _descriptors[descriptor.Id] = descriptor;

    public PlaybackSourceDescriptor? Find(string id) =>
        _descriptors.TryGetValue(id, out var descriptor) ? descriptor : null;

    public IReadOnlyCollection<PlaybackSourceDescriptor> All => _descriptors.Values;
}
