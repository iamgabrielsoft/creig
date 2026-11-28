using CreigPlay.Core.Models;

namespace CreigPlay.Storage.Core.Offsets;

public sealed class TrackOffsetStore
{
    private readonly Dictionary<string, double> _offsets;

    public TrackOffsetStore(IDictionary<string, double>? initial = null)
    {
        _offsets = initial is null
            ? new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, double>(initial, StringComparer.OrdinalIgnoreCase);
    }

    public double Get(string artist, string title) =>
        _offsets.TryGetValue(TrackOffsetKey.Build(artist, title), out var offset) ? offset : 0.0;

    public void Set(string artist, string title, double offsetSeconds)
    {
        var key = TrackOffsetKey.Build(artist, title);
        var clamped = Math.Clamp(offsetSeconds, LyricOffsetEntry.MinOffsetSeconds, LyricOffsetEntry.MaxOffsetSeconds);
        if (Math.Abs(clamped) < 0.001)
            _offsets.Remove(key);
        else
            _offsets[key] = Math.Round(clamped, 2);
    }

    public Dictionary<string, double> ToDictionary() => new(_offsets, StringComparer.OrdinalIgnoreCase);
}
