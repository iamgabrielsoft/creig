namespace CreigPlay.Core.Models;

public sealed record PlaybackCapabilities(
    bool CanPlayPause,
    bool CanSkipNext,
    bool CanSkipPrevious,
    bool CanSeek,
    bool RequiresAuthorization);
