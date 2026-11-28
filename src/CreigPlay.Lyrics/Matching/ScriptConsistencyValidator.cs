using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Matching;

public sealed class ScriptConsistencyValidator : ILyricMatcher
{
    public bool CandidateMatches(string requestedTitle, string? candidateTitle)
    {
        if (InstrumentalDetector.IsInstrumental(requestedTitle) != InstrumentalDetector.IsInstrumental(candidateTitle))
            return false;

        var expected = VersionTagExtractor.ExtractLanguageCode(requestedTitle);
        var candidate = VersionTagExtractor.ExtractLanguageCode(candidateTitle);
        return expected is null || candidate is null || expected == candidate;
    }

    public bool TextMatches(string requestedTitle, IReadOnlyList<LyricLine> lines)
    {
        var language = VersionTagExtractor.ExtractLanguageCode(requestedTitle);
        if (language is null)
            return true;

        var text = string.Concat(lines.Select(l => l.Text));
        var han = text.Count(c => c is >= '\u3400' and <= '\u9fff' or >= '\uf900' and <= '\ufaff');
        var kana = text.Count(c => c is >= '\u3040' and <= '\u30ff');
        var hangul = text.Count(c => c is >= '\uac00' and <= '\ud7af' or >= '\u1100' and <= '\u11ff');
        var latin = text.Count(c => c is >= 'A' and <= 'Z' or >= 'a' and <= 'z');

        return language switch
        {
            "zh" => han > 0 && han > kana + hangul,
            "ja" => kana > 0,
            "ko" => hangul > 0,
            "en" => latin > 0 && latin > han + kana + hangul,
            _ => true
        };
    }
}
