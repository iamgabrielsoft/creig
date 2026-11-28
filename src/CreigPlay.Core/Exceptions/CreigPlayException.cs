namespace CreigPlay.Core.Exceptions;

public class CreigPlayException : Exception
{
    public CreigPlayException(string message)
        : base(message)
    {
    }

    public CreigPlayException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
