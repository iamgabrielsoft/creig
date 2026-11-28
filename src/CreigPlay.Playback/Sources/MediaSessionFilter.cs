using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Sources;

public sealed class MediaSessionFilter
{
    public AudioSessionInfo? SelectBestYouTubeMusicSession(IEnumerable<AudioSessionInfo> sessions)
    {
        return sessions
            .Where(s => BrowserAppIdCatalog.IsSupportedBrowser(s.AppUserModelId))
            .OrderByDescending(s => s.IsPlaying)
            .ThenByDescending(s => s.LastUpdatedUtc)
            .FirstOrDefault();
    }
}
