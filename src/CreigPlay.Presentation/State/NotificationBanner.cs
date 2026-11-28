namespace CreigPlay.Presentation.State;

public sealed record NotificationBanner(string Title, string Message, bool IsError, DateTimeOffset CreatedAtUtc);
