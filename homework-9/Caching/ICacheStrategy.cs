using Microsoft.Extensions.Caching.Memory;

namespace homework_9.Caching;

public interface ICacheStrategy
{
    Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory);
    Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, MemoryCacheEntryOptions options);
    
    Task InvalidateAsync(string key);
}