using CreigPlay.Core.Models;

namespace CreigPlay.Core.Abstractions;

public interface ISessionRepository
{
    AuthTokenSnapshot? Load();
    void Save(AuthTokenSnapshot token);
    void Clear();
}
