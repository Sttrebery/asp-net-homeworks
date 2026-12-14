using homework_12.DTOs;
using homework_12.Mappers;
using homework_12.Repositories;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Caching.Hybrid;

namespace homework_12.Services;

public class ArticleService(IArticleRepository repository, HybridCache cache, 
    ILogger<ArticleService> logger, IOutputCacheStore outputCacheStore) : IArticleService
{
    public async Task<List<ArticleDto>> ListArticles(CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(CacheKeys.ArticleListCacheKey, async cancellationToken =>
        {
            logger.LogInformation("Requesting article list from DB");
            
            var articles = await repository.FindAll(cancellationToken);
            return articles.ToDto();
        }, cancellationToken: ct);
    }

    public async Task<ArticleDto> GetArticleById(int id, CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(CacheKeys.ArticleCacheKey + id, async cancellationToken =>
        {
            logger.LogInformation("Requesting article [Id=${Id}] from DB", id);
            
            var article = await repository.FindById(id, cancellationToken);
        
            return article is null? throw new KeyNotFoundException($"Article with id {id} not found") : article.ToDto();
        }, cancellationToken: ct);
    }

    public async Task<List<ArticleDto>> ListAuthorArticles(string author, CancellationToken ct)
    {
        var articlesList = await ListArticles(ct); 
        
        return articlesList
            .Where(a => a.Author.Contains(author, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<ArticleDto> CreateArticle(ArticleCreateDto dto, CancellationToken ct)
    {
        var article = await repository.Insert(dto.ToModel(), ct);
        
        await cache.RemoveAsync(CacheKeys.ArticleListCacheKey, ct);
        await outputCacheStore.EvictByTagAsync(CacheKeys.ArticleListPolicyTag, ct);
        
        return article.ToDto();
    }

    public async Task<ArticleDto> UpdateArticle(ArticleUpdateDto dto, CancellationToken ct)
    {
        var article = await repository.Update(dto.ToModel(), ct);

        if (article is null)
        {
            throw new KeyNotFoundException($"Article with id {dto.Id} not found");
        }
        
        await cache.RemoveAsync(CacheKeys.ArticleListCacheKey, ct);
        await cache.RemoveAsync(CacheKeys.ArticleCacheKey + article.Id, ct);
        await outputCacheStore.EvictByTagAsync(CacheKeys.ArticleListPolicyTag, ct);

        return article.ToDto();
    }

    public async Task<bool> DeleteArticle(int id, CancellationToken ct)
    {
        if (!await repository.DeleteById(id, ct))
        {
            return false;
        }
        
        await cache.RemoveAsync(CacheKeys.ArticleListCacheKey, ct);
        await cache.RemoveAsync(CacheKeys.ArticleCacheKey + id, ct);
        await outputCacheStore.EvictByTagAsync(CacheKeys.ArticleListPolicyTag, ct);
            
        return true;
    }
}