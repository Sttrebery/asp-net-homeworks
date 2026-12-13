using homework_12.DTOs;

namespace homework_12.Services;

public interface IArticleService
{
    Task<List<ArticleDto>> ListArticles(CancellationToken ct);
    
    Task<ArticleDto> GetArticleById(int id, CancellationToken ct);
    
    Task<List<ArticleDto>> ListAuthorArticles(string author, CancellationToken ct);
    
    Task<ArticleDto> CreateArticle(ArticleCreateDto dto, CancellationToken ct);

    Task<ArticleDto> UpdateArticle(ArticleUpdateDto dto, CancellationToken ct);
    
    Task<bool> DeleteArticle(int id, CancellationToken ct);
}