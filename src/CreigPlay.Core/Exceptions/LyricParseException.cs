using CreigPlay.Core.Models;

namespace CreigPlay.Core.Exceptions;

public sealed class LyricParseException : CreigPlayException
{
    public LyricParseException(LyricFormat format, string message, Exception? innerException = null)
        : base(message, innerException!)
    {
        Format = format;
    }

    public LyricFormat Format { get; }
}
