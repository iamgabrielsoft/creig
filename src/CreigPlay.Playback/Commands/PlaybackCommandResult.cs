namespace CreigPlay.Playback.Engine.Commands;

public sealed record PlaybackCommandResult(bool Accepted, string? ErrorMessage = null);
