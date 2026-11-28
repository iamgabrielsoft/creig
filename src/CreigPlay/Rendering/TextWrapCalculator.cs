namespace CreigPlay.Rendering;

public static class TextWrapCalculator
{
    public static IReadOnlyList<string> WrapByCharacterBudget(string text, int maxCharactersPerLine)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<string>();

        var limit = Math.Max(8, maxCharactersPerLine);
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var lines = new List<string>();
        var current = string.Empty;

        foreach (var word in words)
        {
            if (current.Length == 0)
            {
                current = word;
                continue;
            }

            if (current.Length + 1 + word.Length <= limit)
            {
                current = $"{current} {word}";
            }
            else
            {
                lines.Add(current);
                current = word;
            }
        }

        if (current.Length > 0)
            lines.Add(current);

        return lines;
    }
}
