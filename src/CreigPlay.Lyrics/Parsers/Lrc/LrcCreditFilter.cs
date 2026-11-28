using System.Text.RegularExpressions;

namespace CreigPlay.Lyrics.Parsers.Lrc;

public static class LrcCreditFilter
{
    private static readonly Regex CreditPattern = new(
        @"^\s*(Lyrics|Lyricist|Composed|Composer|Arranged|Arranger|Producer|Executive Producer|Director|Music Copyist|" +
        @"Recording|Recording Studio|Recording Engineer|Mixing|Mixing Engineer|Mastering|Mastering Engineer|" +
        @"Electric Guitar|Electric Bass|Guitar|Bass|Drums|Keyboard|Strings|Backing Vocals|Vocals|Art|Design|" +
        @"OP|SP)(?:\s+[A-Za-z][A-Za-z ]{0,40})?\s*:",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public static bool IsCreditLine(string? text) =>
        !string.IsNullOrWhiteSpace(text) && CreditPattern.IsMatch(text);
}
