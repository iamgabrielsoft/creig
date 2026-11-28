using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Commands;

public static class CommandDispatchPolicy
{
    public static bool CanDispatch(string commandName, PlaybackCapabilities capabilities) => commandName switch
    {
        "TogglePlayback" => capabilities.CanPlayPause,
        "NextTrack" => capabilities.CanSkipNext,
        "PreviousTrack" => capabilities.CanSkipPrevious,
        "Seek" => capabilities.CanSeek,
        _ => true
    };
}
