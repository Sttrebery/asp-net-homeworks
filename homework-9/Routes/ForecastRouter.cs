using homework_9.Db;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace homework_9.Routes;

public static class ForecastRouter
{
    public static void MapWeather(this IEndpointRouteBuilder app)
    {
        app.MapGet("/weather/{city}", async (
            string city,
            IMemoryCache cache,
            AppDbContext db,
            ILogger<Program> logger) =>
        {
            city = city.Trim().ToLowerInvariant();
            var cacheKey = $"weather:{city}";

            var forecast = await cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                logger.LogInformation("[CACHE MISS] Запрос прогноза для '{City}' из БД", city);

                var cacheOptions = new MemoryCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromSeconds(15),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(45)
                };

                cacheOptions.RegisterPostEvictionCallback((key, value, reason, state) =>
                {
                    logger.LogWarning(
                        "[CACHE EVICTED] Ключ '{Key}' удален из кэша. Причина: {Reason}",
                        key,
                        reason);
                });

                entry.SetOptions(cacheOptions);

                var dbForecast = await db.Forecasts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(f => f.City.ToLower() == city);

                // null чтобы не пришлось возвращать IResult
                if (dbForecast is null)
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(5);
                }

                return dbForecast;
            });

            return forecast is not null ? Results.Ok(forecast) : Results.NotFound(new { Message = $"Прогноз для города '{city}' не найден." });
        });
    }
}