namespace CreigPlay.Core.Models;

public sealed record DiagnosticEntry(
    DateTimeOffset Timestamp,
    DiagnosticSeverity Severity,
    string Category,
    string Message);
