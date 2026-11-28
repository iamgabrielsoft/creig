namespace CreigPlay.Localization;

internal static class Strings
{
    internal static readonly Dictionary<string, string> Table =
        new(StringComparer.Ordinal)
        {
            ["App_Title"] = "CreigPlay",
            ["App_AlreadyRunning_Message"] =
                "CreigPlay is already running. Use its tray icon to bring the lyrics back.",

            ["Tray_ShowLyrics"] = "Show lyrics",
            ["Tray_OpenSettings"] = "Settings",
            ["Tray_UnlockLyrics"] = "Unlock lyrics",
            ["Tray_RefreshLyrics"] = "Refresh lyrics",
            ["Tray_ReauthorizeSpotify"] = "Re-authorize Spotify",
            ["Tray_Exit"] = "Exit",

            ["Language_Label"] = "Language",
            ["Language_System"] = "System default",
            ["Language_ChineseSimplified"] = "English",
            ["Language_English"] = "English",

            ["Controls_Title"] = "CreigPlay Controls",
            ["Controls_Previous"] = "Previous track",
            ["Controls_PlayPause"] = "Play or pause",
            ["Controls_Next"] = "Next track",
            ["Controls_RefreshLyrics"] = "Refresh current lyrics",
            ["Controls_Settings"] = "Settings",
            ["Controls_LockToggle"] = "Lock or unlock the lyrics",
            ["Controls_Hide"] = "Hide the lyrics",
            ["Controls_PlaybackSource"] = "Playback source",
            ["Controls_ClientId"] = "Client ID",
            ["Controls_ClientId_Tooltip"] =
                "Saved to the user environment variable CREIGPLAY_SPOTIFY_CLIENT_ID",
            ["Controls_ClientId_Help"] = "How to get a Spotify Client ID",
            ["Controls_FontSize"] = "Font size",
            ["Controls_LyricWidth"] = "Lyric width",
            ["Controls_ScreenPosition"] = "Screen position",
            ["Controls_Font"] = "Font",
            ["Controls_Opacity"] = "Opacity",
            ["Controls_TextColor"] = "Text color",
            ["Controls_LyricOffset"] = "Lyric offset",
            ["Controls_LyricOffset_Reset"] = "Reset the lyric offset for the current track",
            ["Controls_LyricSources"] = "Lyric sources",
            ["Controls_LyricSources_MoveUp"] = "Raise priority",
            ["Controls_LyricSources_MoveDown"] = "Lower priority",
            ["Controls_LyricSources_Hint"] =
                "List order is priority. Every enabled source is queried at the same time and the first " +
                "usable result wins; once word-level lyrics arrive the rest are dropped. With all sources " +
                "off, no lyrics are fetched.",
            ["Controls_ShowNextLine"] = "Next line",
            ["Controls_ShowTranslation"] = "Bilingual lyrics",
            ["Controls_ShowTranslation_Tooltip"] =
                "Show a translation beneath each line. Translations come from sources such as NetEase " +
                "and Kugou, which must be enabled above; they are aligned onto word-level lyrics from " +
                "other sources automatically.",
            ["Controls_Glow"] = "Outline shadow",
            ["Controls_AlwaysOnTop"] = "Always on top",
            ["Controls_Authorize"] = "Authorize Spotify with this Client ID",
            ["Controls_Authorize_Tooltip"] =
                "Sign in to Spotify in your browser using the Client ID above",

            ["Placement_Custom"] = "Free drag",
            ["Placement_Top"] = "Top center",
            ["Placement_Center"] = "Center",
            ["Placement_Bottom"] = "Bottom center",
            ["Placement_TopLeft"] = "Top left",
            ["Placement_TopRight"] = "Top right",
            ["Placement_BottomLeft"] = "Bottom left",
            ["Placement_BottomRight"] = "Bottom right",

            ["Font_SegoeUi"] = "Segoe UI Variable",
            ["Font_MicrosoftYaHei"] = "Microsoft YaHei",
            ["Font_YuGothic"] = "Yu Gothic",
            ["Font_MalgunGothic"] = "Malgun Gothic",
            ["Font_Cascadia"] = "Cascadia Mono",

            ["Color_White"] = "White",
            ["Color_SpotifyGreen"] = "Spotify green",
            ["Color_Cyan"] = "Cyan",
            ["Color_Gold"] = "Gold",
            ["Color_Rose"] = "Rose",

            ["LyricsSource_Lrclib_Name"] = "LRCLIB",
            ["LyricsSource_Karalyr_Name"] = "Karalyr · word-level",
            ["LyricsSource_BetterLyrics_Name"] = "Better Lyrics · word-level",
            ["LyricsSource_NetEase_Name"] = "NetEase Cloud Music",
            ["LyricsSource_Kugou_Name"] = "Kugou Music · word-level",
            ["LyricsSource_Official"] = "Public API",
            ["LyricsSource_Unofficial"] = "Unofficial API",
            ["LyricsSource_Lrclib_Description"] =
                "lrclib.net. A free community lyric library with no authentication and good Western coverage.",
            ["LyricsSource_Karalyr_Description"] =
                "Public word-level Enhanced LRC source; falls back automatically on a miss, timeout or rate limit.",
            ["LyricsSource_BetterLyrics_Description"] =
                "Word/syllable-level TTML source; only the anonymous cache is used, and it falls back " +
                "when a key is required or confidence is low.",
            ["LyricsSource_NetEase_Description"] =
                "Broader international catalogue coverage. It uses an unofficial API that may " +
                "break at any time, so enable it at your own discretion.",
            ["LyricsSource_Kugou_Description"] =
                "Broad catalogue coverage and returns word-level KRC lyrics. It uses an " +
                "unofficial API that may break at any time, so enable it at your own discretion.",

            ["Overlay_Connecting"] = "Connecting to playback…",
            ["Overlay_NoLyrics_Hint"] = "No lyrics yet · click to open the controls",
            ["Overlay_PlainText_Tooltip"] =
                "Unsynced lyrics: scroll to read the full text, with no automatic highlighting",
            ["Overlay_UnsyncedScroll"] = "Unsynced lyrics · scroll to read",

            ["Lyrics_Matching"] = "Matching synced lyrics…",
            ["Lyrics_NotFound_Retrying"] = "No lyrics found yet, retrying automatically",
            ["Lyrics_Refreshing"] = "Refreshing lyrics…",

            ["Spotify_NeedsAuth"] = "Authorization required",
            ["Spotify_ReauthorizeHint"] = "Click the lyrics, open settings, then re-authorize",
            ["Spotify_Connecting"] = "Connecting",
            ["Spotify_ConnectingDetail"] = "Connecting to Spotify…",
            ["Spotify_FirstRunHint"] = "The first run asks for authorization in your browser",
            ["Spotify_Idle"] = "Not playing",
            ["Spotify_IdleDetail"] = "Spotify is not playing anything",
            ["Spotify_IdleHint"] = "Start playback on any device",
            ["Spotify_Status_TokenExpired"] = "Spotify authorization expired, refreshing…",
            ["Spotify_Status_PremiumRequired"] =
                "Playback control requires Spotify Premium and re-authorization permission",
            ["Spotify_Status_ControlFailed"] = "Spotify control failed ({0})",
            ["Spotify_Status_StateFailed"] = "Reading the Spotify state failed ({0})",
            ["Spotify_Status_Offline"] = "Can't reach Spotify; it will retry automatically",
            ["Spotify_Status_NetworkRetry"] = "Spotify network is temporarily unavailable, retrying",
            ["Spotify_Status_UnknownState"] = "Spotify returned an unrecognized playback state",
            ["Spotify_Auth_NetworkError"] =
                "Can't reach the Spotify authorization service. Check your network and authorize again.",
            ["Spotify_Auth_ReauthorizeFailed"] =
                "Re-authorization failed; the existing Spotify session still works",
            ["Spotify_Retry_DateFormat"] = "MMM d HH:mm",
            ["Spotify_Retry_Hours"] = "Spotify will retry at {0} (in about {1} h)",
            ["Spotify_Retry_HoursMinutes"] = "Spotify will retry at {0} (in about {1} h {2} min)",
            ["Spotify_Retry_Minutes"] = "Spotify will retry at {0} (in about {1} min)",
            ["Spotify_Retry_Seconds"] = "Spotify will retry at {0} (in {1} s)",

            ["SpotifyAuth_PortInUse"] =
                "Authorization port 8888 is already in use. Quit the older CreigPlay first, then pick " +
                "\"Re-authorize Spotify\" from the tray icon.",
            ["SpotifyAuth_Browser_StateMismatch"] = "Authorization check failed. You can close this page.",
            ["SpotifyAuth_StateMismatch"] = "The Spotify authorization check failed. Please authorize again.",
            ["SpotifyAuth_Browser_Cancelled"] =
                "Spotify authorization did not complete. You can close this page.",
            ["SpotifyAuth_Cancelled"] = "Spotify authorization was cancelled.",
            ["SpotifyAuth_Browser_Success"] =
                "Spotify authorization succeeded. You can close this page.",
            ["SpotifyAuth_Expired"] =
                "The Spotify authorization has expired and must be renewed.",
            ["SpotifyAuth_NoAccessToken"] = "Spotify did not return a usable access token.",
            ["SpotifyAuth_MissingClientId"] =
                "Open settings first and enter your own 32-character Spotify Client ID.",

            ["Ytm_SessionUnavailable"] = "Media session unavailable",
            ["Ytm_SessionUnavailableHint"] = "Requires Windows 10 1809 or later",
            ["Ytm_Connecting"] = "Connecting",
            ["Ytm_ConnectingDetail"] = "Connecting to the Windows media session…",
            ["Ytm_Idle"] = "Not playing",
            ["Ytm_IdleDetail"] = "YouTube Music is not playing anything",
            ["Ytm_IdleHint"] = "Start playback in the browser or the PWA",
            ["Ytm_ManagerError"] = "Can't read the Windows media session",
            ["Ytm_Status_NoSession"] = "No YouTube Music media session found",
            ["Ytm_Status_CommandRejected"] = "The browser did not accept the playback command",
            ["Ytm_Status_SessionExpired"] =
                "The YouTube Music media session expired, reconnecting",
            ["Ytm_Status_Unavailable"] = "YouTube Music media state is temporarily unavailable",

            ["Setup_Title"] = "Set up your Spotify Client ID",
            ["Setup_Step1"] =
                "1. Open the Spotify Developer Dashboard, sign in and create an app. If it asks which API " +
                "you need, choose Web API.",
            ["Setup_Step2"] =
                "2. Open the app settings, add the address below to Redirect URIs and save.",
            ["Setup_Step3"] =
                "3. Go back to the app page and copy the Client ID. Do not copy the Client Secret.",
            ["Setup_Step4"] =
                "4. Paste the 32-character Client ID into the CreigPlay settings and click the " +
                "authorize button.",
            ["Setup_CopyCallback"] = "Copy callback URL",
            ["Setup_Copied"] = "Copied",
            ["Setup_ClipboardError"] =
                "Can't access the clipboard. Please copy the callback URL manually.",
            ["Setup_SaveNote"] =
                "The Client ID is stored in an environment variable for the current Windows user; updating " +
                "the app will not delete your existing Spotify session.",
            ["Setup_OpenDashboard"] = "Open the Spotify Dashboard",
            ["Setup_Close"] = "Close",
            ["Setup_BrowserError_Title"] = "Can't open the browser"
        };

    internal static string? Lookup(string key, AppLanguage _) =>
        Table.TryGetValue(key, out var entry) ? entry : null;
}
