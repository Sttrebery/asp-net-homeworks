using Microsoft.Extensions.Caching.Memory;

namespace homework_9.Caching;

public class MemoryCacheStrategy(IMemoryCache cache, ILogger<MemoryCacheStrategy> logger) : ICacheStrategy
{
    public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory)
    {
        if (cache.TryGetValue(key, out T? value))
        {
            logger.LogInformation("Cache hit");
            
            return value!;
        }
        
        logger.LogInformation("Cache miss");
        
        var newValue = await factory();
        cache.Set(key, newValue, TimeSpan.FromSeconds(30));
        
        return newValue;
    }
    
    //перегрузка принимающую MemoryOptions
    public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, MemoryCacheEntryOptions options)
    {
        if (cache.TryGetValue(key, out T? value))
        {
            logger.LogInformation("Cache hit");
            
            return value!;
        }
        
        logger.LogInformation("Cache miss");
        
        var newValue = await factory();
        
        options.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);
        cache.Set(key, newValue, options);
        
        return newValue;
    }

    public Task InvalidateAsync(string key)
    {
        logger.LogInformation("Invalidate: {Key}", key);
        
        cache.Remove(key);
        
        return Task.CompletedTask;
    }
}