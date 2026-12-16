using Microsoft.Extensions.Caching.Memory;

namespace homework_9.Caching;

public interface ICacheStrategy
{
    Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, CancellationToken ct);
    
    Task InvalidateAsync(string key, CancellationToken ct);
}