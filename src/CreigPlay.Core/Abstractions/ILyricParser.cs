using CreigPlay.Core.Models;

namespace CreigPlay.Core.Abstractions;

public interface ILyricParser
{
    LyricFormat Format { get; }
    bool CanParse(string content);
    LyricDocument Parse(string content, bool stripCredits = false, TimeSpan? duration = null);
}
