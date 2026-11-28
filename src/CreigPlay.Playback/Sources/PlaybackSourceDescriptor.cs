using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Sources;

public sealed record PlaybackSourceDescriptor(
    string Id,
    string DisplayName,
    PlaybackCapabilities Capabilities);
