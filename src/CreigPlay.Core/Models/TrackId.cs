namespace CreigPlay.Core.Models;

public readonly record struct TrackId(string Value)
{
    public bool IsEmpty => string.IsNullOrWhiteSpace(Value);

    public override string ToString() => Value ?? string.Empty;
}
