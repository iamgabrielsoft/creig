using System.Globalization;
using System.Text;
using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;
using CreigPlay.Core.Time;

namespace CreigPlay.Lyrics.Diagnostics;

public sealed class FileDiagnosticSink : IDiagnosticSink
{
    private readonly object _gate = new();
    private readonly string _logPath;
    private readonly IClock _clock;
    private readonly long _maxBytes;

    public FileDiagnosticSink(string logPath, IClock? clock = null, long maxBytes = 2 * 1024 * 1024)
    {
        _logPath = logPath;
        _clock = clock ?? SystemClock.Instance;
        _maxBytes = maxBytes;
    }

    public bool IsEnabled => true;

    public void Write(DiagnosticReport report) =>
        Append(DiagnosticFormatter.FormatReport(report, _clock.UtcNow));

    public void WriteEntry(DiagnosticEntry entry)
    {
        var line = $"[{entry.Timestamp.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture)}] [{entry.Severity}] {entry.Category}: {entry.Message}{Environment.NewLine}";
        Append(line);
    }

    private void Append(string text)
    {
        lock (_gate)
        {
            var directory = Path.GetDirectoryName(_logPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            if (File.Exists(_logPath) && new FileInfo(_logPath).Length > _maxBytes)
                File.Move(_logPath, _logPath + ".1", overwrite: true);

            File.AppendAllText(_logPath, text, new UTF8Encoding(false));
        }
    }
}
