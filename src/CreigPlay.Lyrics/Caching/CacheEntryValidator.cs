using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;
using CreigPlay.Lyrics.Matching;

namespace CreigPlay.Lyrics.Caching;

public sealed class CacheEntryValidator
{
    private readonly ILyricMatcher _matcher;

    public CacheEntryValidator(ILyricMatcher? matcher = null)
    {
        _matcher = matcher ?? new ScriptConsistencyValidator();
    }

    public bool IsValid(TrackMetadata track, LyricDocument? document)
    {
        if (document is null || document.Lines is null || document.Lines.Count == 0)
            return false;

        foreach (var line in document.Lines)
        {
            if (line is null || line.Text is null || line.Words is null)
                return false;
            if (line.Words.Any(w => w is null || w.Text is null || w.End < w.Start))
                return false;
        }

        return _matcher.TextMatches(track.Title, document.Lines);
    }
}
