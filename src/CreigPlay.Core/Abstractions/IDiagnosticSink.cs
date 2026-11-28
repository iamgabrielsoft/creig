using CreigPlay.Core.Models;

namespace CreigPlay.Core.Abstractions;

public interface IDiagnosticSink
{
    bool IsEnabled { get; }
    void Write(DiagnosticReport report);
    void WriteEntry(DiagnosticEntry entry);
}
