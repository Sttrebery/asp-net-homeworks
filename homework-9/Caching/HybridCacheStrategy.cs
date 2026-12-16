using Microsoft.Extensions.Caching.Hybrid;

namespace homework_9.Caching;

public class HybridCacheStrategy(HybridCache cache, ILogger<HybridCacheStrategy> logger) : ICacheStrategy
{
    public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(key, cancellationToken =>
            {
                logger.LogInformation("Cache miss {Key}", key);
                
                return new ValueTask<T>(factory(cancellationToken));
            },
            cancellationToken: ct);
    }

    public async Task InvalidateAsync(string key, CancellationToken ct)
    {
        logger.LogInformation("Invalidating {Key}", key);
        
        await cache.RemoveAsync(key, ct);
    }
}