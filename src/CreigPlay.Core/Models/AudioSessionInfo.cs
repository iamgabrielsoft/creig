namespace CreigPlay.Core.Models;

public sealed record AudioSessionInfo(
    string AppUserModelId,
    string DisplayName,
    bool IsPlaying,
    DateTimeOffset LastUpdatedUtc);
