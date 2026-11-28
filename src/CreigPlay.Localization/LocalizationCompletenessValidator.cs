namespace CreigPlay.Localization;

public sealed record LocaleValidationReport(
    string LocaleCode,
    IReadOnlyList<string> MissingKeys,
    IReadOnlyList<string> EmptyKeys,
    IReadOnlyList<string> ExtraKeys)
{
    public bool IsValid => MissingKeys.Count == 0 && EmptyKeys.Count == 0;
}

public static class LocalizationCompletenessValidator
{
    public static LocaleValidationReport Validate(
        string localeCode,
        IReadOnlyDictionary<string, string> candidate,
        IReadOnlyCollection<string>? requiredKeys = null)
    {
        var expected = requiredKeys ?? LocalizationKeyCatalog.RequiredKeys;
        var expectedSet = new HashSet<string>(expected, StringComparer.Ordinal);

        var missing = new List<string>();
        var empty = new List<string>();

        foreach (var key in expected)
        {
            if (!candidate.TryGetValue(key, out var value))
                missing.Add(key);
            else if (string.IsNullOrWhiteSpace(value))
                empty.Add(key);
        }

        var extra = candidate.Keys
            .Where(key => !expectedSet.Contains(key))
            .OrderBy(key => key, StringComparer.Ordinal)
            .ToList();

        return new LocaleValidationReport(localeCode, missing, empty, extra);
    }
}
