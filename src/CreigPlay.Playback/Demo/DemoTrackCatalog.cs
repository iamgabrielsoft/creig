namespace CreigPlay.Playback.Engine.Demo;

public static class DemoTrackCatalog
{
    public static IReadOnlyList<DemoTrackDefinition> DefaultTracks { get; } =
    [
        new(
            "Rewrite Preview",
            "CreigPlay",
            TimeSpan.FromSeconds(32),
            [
                new(0, "Click the lyric to open controls"),
                new(4, "Drag anywhere on the lyric to move it"),
                new(8, "Tune the type, glow and opacity in place"),
                new(12, "Lock the lyric when the position feels right"),
                new(16, "Locked lyrics let every click pass through"),
                new(20, "Use the tray icon whenever you need it back"),
                new(24, "Spotify plugs into this same playback seam"),
                new(28, "Native desktop lyrics with zero background server")
            ]),
        new(
            "Desktop Lyrics",
            "CreigPlay",
            TimeSpan.FromSeconds(28),
            [
                new(0, "The lyrics themselves are the main interface"),
                new(4, "Click the lyrics to reveal controls in place"),
                new(8, "Move, resize and recolor without leaving the screen"),
                new(12, "Once locked, clicks pass straight through the overlay"),
                new(16, "Playback and error states stay clearly separated"),
                new(20, "When the network recovers, lyrics resume automatically"),
                new(24, "Interactive preview of the native desktop overlay")
            ])
    ];
}
