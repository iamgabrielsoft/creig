using CreigPlay.Core.Models;

namespace CreigPlay.Core.Abstractions;

public interface ILyricMatcher
{
    bool CandidateMatches(string requestedTitle, string? candidateTitle);
    bool TextMatches(string requestedTitle, IReadOnlyList<LyricLine> lines);
}
