using CreigPlay.Core.Models;

namespace CreigPlay.Core.Abstractions;

public interface IRateLimitRepository
{
    RateLimitWindow? Load();
    void Save(RateLimitWindow window);
    void Clear();
}
