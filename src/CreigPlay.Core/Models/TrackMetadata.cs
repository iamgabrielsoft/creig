namespace CreigPlay.Core.Models;

public sealed record TrackMetadata(
    TrackId Id,
    string Title,
    string Artist,
    TimeSpan Duration,
    string? Album = null)
{
    public bool HasIdentity => !string.IsNullOrWhiteSpace(Title);

    public string CacheKeyText => $"{Artist.Trim().ToUpperInvariant()}\n{Title.Trim().ToUpperInvariant()}\n{Math.Round(Duration.TotalSeconds)}";
}
