namespace CreigPlay.Storage.Core.Offsets;

public sealed record TrackOffsetRecord(string Key, double OffsetSeconds, DateTimeOffset UpdatedAtUtc);
