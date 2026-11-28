namespace CreigPlay.Core.Models;

public sealed record ProviderCooldownState(
    string SourceId,
    DateTimeOffset CooldownUntil,
    string Reason)
{
    public bool IsActive(DateTimeOffset now) => now < CooldownUntil;
}
