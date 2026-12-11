using homework_12.DTOs;
using homework_12.Mappers;
using homework_12.Repositories;

namespace homework_12.Services;

public class ArticleService(IArticleRepository repository) : IArticleService
{
    public async Task<List<ArticleDto>> ListArticles(CancellationToken ct)
    {
        var articles = await repository.FindAll(ct);

        return articles.ToDto();
    }

    public async Task<ArticleDto> GetArticleById(int id, CancellationToken ct)
    {
        var article = await repository.FindById(id, ct);
        
        return article is null? throw new KeyNotFoundException($"Article with id {id} not found") : article.ToDto();
    }

    public async Task<List<ArticleDto>> ListAuthorArticles(string author, CancellationToken ct)
    {
        var articles = await repository.FindByAuthor(author, ct);
        
        return articles.ToDto();
    }

    public async Task<ArticleDto> CreateArticle(ArticleCreateDto dto, CancellationToken ct)
    {
        var article = await repository.Insert(dto.ToModel(), ct);
        
        return article.ToDto();
    }

    public async Task<ArticleDto> UpdateArticle(ArticleUpdateDto dto, CancellationToken ct)
    {
        var article = await repository.Update(dto.ToModel(), ct);
        return article?.ToDto() ?? throw new KeyNotFoundException($"Article with id {dto.Id} not found");
    }

    public async Task DeleteArticle(int id, CancellationToken ct)
    {
        await repository.DeleteById(id, ct);
    }
}