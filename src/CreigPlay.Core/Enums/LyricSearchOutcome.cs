namespace CreigPlay.Core.Enums;

public enum LyricSearchOutcome
{
    Hit = 0,
    NotFound = 1,
    Timeout = 2,
    WrongLanguage = 3,
    Cancelled = 4,
    Cooling = 5,
    RememberedMiss = 6,
    Abandoned = 7,
    Error = 8
}
