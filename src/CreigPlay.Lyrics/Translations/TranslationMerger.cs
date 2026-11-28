using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Translations;

public sealed class TranslationMerger
{
    private readonly ITranslationAligner _aligner;

    public TranslationMerger(ITranslationAligner? aligner = null)
    {
        _aligner = aligner ?? new TimestampTranslationAligner();
    }

    public LyricDocument Merge(LyricDocument primary, LyricDocument donor)
    {
        if (primary.IsEmpty || donor.IsEmpty || primary.HasTranslations || !donor.HasTranslations)
            return primary;

        var merged = _aligner.Align(primary.Lines, donor.Lines, l => l.Translation);
        return merged is null ? primary : primary with { Lines = merged };
    }
}
