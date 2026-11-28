using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Diagnostics;

public sealed class NullDiagnosticSink : IDiagnosticSink
{
    public static NullDiagnosticSink Instance { get; } = new();

    public bool IsEnabled => false;

    public void Write(DiagnosticReport report)
    {
    }

    public void WriteEntry(DiagnosticEntry entry)
    {
    }
}
