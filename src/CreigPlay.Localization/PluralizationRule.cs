namespace CreigPlay.Localization;

public enum PluralCategory
{
    Zero = 0,
    One = 1,
    Few = 2,
    Many = 3,
    Other = 4
}

public static class PluralizationRule
{
    public static PluralCategory Resolve(string localeCode, int count)
    {
        var abs = Math.Abs(count);
        if (abs == 0)
            return PluralCategory.Zero;

        var language = localeCode.Split('-')[0].ToLowerInvariant();
        return language switch
        {
            "fr" => abs <= 1 ? PluralCategory.One : PluralCategory.Other,
            "pl" => ResolvePolish(abs),
            "cs" => ResolveCzech(abs),
            "ro" => abs == 1 ? PluralCategory.One : (abs % 100 is >= 1 and <= 19 ? PluralCategory.Few : PluralCategory.Other),
            "vi" or "id" or "tr" => PluralCategory.Other,
            _ => abs == 1 ? PluralCategory.One : PluralCategory.Other
        };
    }

    private static PluralCategory ResolvePolish(int abs)
    {
        if (abs == 1)
            return PluralCategory.One;

        var mod10 = abs % 10;
        var mod100 = abs % 100;
        if (mod10 is >= 2 and <= 4 && mod100 is not (>= 12 and <= 14))
            return PluralCategory.Few;

        return PluralCategory.Many;
    }

    private static PluralCategory ResolveCzech(int abs) => abs switch
    {
        1 => PluralCategory.One,
        >= 2 and <= 4 => PluralCategory.Few,
        _ => PluralCategory.Other
    };
}
