using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace homework_9.Caching;

public class DistributedCacheStrategy(IDistributedCache cache, ILogger<DistributedCacheStrategy> logger) : ICacheStrategy
{
    public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, CancellationToken ct)
    {
        var json = await cache.GetStringAsync(key, ct);

        if (json is null)
        {
            logger.LogInformation("Cache miss");
            
            var newValue = await factory(ct);
        
            await cache.SetStringAsync(key, JsonSerializer.Serialize(newValue), 
                new DistributedCacheEntryOptions()
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                    SlidingExpiration = TimeSpan.FromMinutes(1)
                }, ct);
        
            return newValue;
        }
        
        logger.LogInformation("Cache hit");
        return JsonSerializer.Deserialize<T>(json)!;
    }

    public async Task InvalidateAsync(string key, CancellationToken ct)
    {
        logger.LogInformation("Invalidating: {Key}", key);
        
        await cache.RemoveAsync(key, ct);
    }
}