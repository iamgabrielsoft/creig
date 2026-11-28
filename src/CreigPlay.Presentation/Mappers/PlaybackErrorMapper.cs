using CreigPlay.Core.Models;

namespace CreigPlay.Presentation.Mappers;

public static class PlaybackErrorMapper
{
    public static string ToLocalizationKey(PlaybackErrorKind kind) => kind switch
    {
        PlaybackErrorKind.AuthorizationRequired => "Spotify_NeedsAuth",
        PlaybackErrorKind.AuthorizationExpired => "Spotify_Status_TokenExpired",
        PlaybackErrorKind.PremiumRequired => "Spotify_Status_PremiumRequired",
        PlaybackErrorKind.NetworkOffline => "Spotify_Status_Offline",
        PlaybackErrorKind.SessionUnavailable => "Ytm_SessionUnavailable",
        PlaybackErrorKind.CommandRejected => "Ytm_Status_CommandRejected",
        PlaybackErrorKind.InvalidPayload => "Spotify_Status_UnknownState",
        _ => "Overlay_Connecting"
    };
}
