namespace CreigPlay.Localization;

public sealed record LocaleDescriptor(
    string Code,
    string EnglishName,
    string NativeName,
    string FallbackCode = "en-US",
    bool IsRightToLeft = false);
