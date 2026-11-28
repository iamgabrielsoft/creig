namespace CreigPlay.Playback.Engine.Commands;

public sealed record PlaybackCommandRequest(string CommandName, double Value = 0.0);
