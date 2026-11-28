using CreigPlay.Core.Models;

namespace CreigPlay.Core.Abstractions;

public interface ITranslationAligner
{
    IReadOnlyList<LyricLine>? Align(
        IReadOnlyList<LyricLine> target,
        IReadOnlyList<LyricLine> donor,
        Func<LyricLine, string?> translationSelector);
}
