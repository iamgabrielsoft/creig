namespace CreigPlay.Localization;

public static class LocaleCatalog
{
    public const string DefaultLocaleCode = "en-US";

    public static IReadOnlyList<LocaleDescriptor> Supported { get; } =
    [
        new("en-US", "English (United States)", "English (US)"),
        new("en-GB", "English (United Kingdom)", "English (UK)", "en-US"),
        new("es-ES", "Spanish (Spain)", "Español (España)", "en-US"),
        new("es-MX", "Spanish (Mexico)", "Español (México)", "es-ES"),
        new("fr-FR", "French (France)", "Français (France)", "en-US"),
        new("fr-CA", "French (Canada)", "Français (Canada)", "fr-FR"),
        new("de-DE", "German (Germany)", "Deutsch", "en-US"),
        new("pt-BR", "Portuguese (Brazil)", "Português (Brasil)", "en-US"),
        new("pt-PT", "Portuguese (Portugal)", "Português (Portugal)", "pt-BR"),
        new("it-IT", "Italian (Italy)", "Italiano", "en-US"),
        new("nl-NL", "Dutch (Netherlands)", "Nederlands", "en-US"),
        new("pl-PL", "Polish (Poland)", "Polski", "en-US"),
        new("sv-SE", "Swedish (Sweden)", "Svenska", "en-US"),
        new("tr-TR", "Turkish (Turkey)", "Türkçe", "en-US"),
        new("vi-VN", "Vietnamese (Vietnam)", "Tiếng Việt", "en-US"),
        new("id-ID", "Indonesian (Indonesia)", "Bahasa Indonesia", "en-US"),
        new("ro-RO", "Romanian (Romania)", "Română", "en-US"),
        new("cs-CZ", "Czech (Czechia)", "Čeština", "en-US")
    ];

    public static LocaleDescriptor FindOrDefault(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Supported[0];

        var exact = Supported.FirstOrDefault(item =>
            string.Equals(item.Code, code.Trim(), StringComparison.OrdinalIgnoreCase));

        if (exact is not null)
            return exact;

        var prefix = code.Trim().Split('-')[0];
        var prefixMatch = Supported.FirstOrDefault(item =>
            item.Code.StartsWith(prefix + "-", StringComparison.OrdinalIgnoreCase));

        return prefixMatch ?? Supported[0];
    }
}
