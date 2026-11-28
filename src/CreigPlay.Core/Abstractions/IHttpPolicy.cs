namespace CreigPlay.Core.Abstractions;

public interface IHttpPolicy
{
    void EnsureAvailable(HttpResponseMessage response, string sourceId);
}
