using homework_12.DTOs;
using homework_12.Models;

namespace homework_12.Mappers;

public static class ArticleMapper
{
    public static ArticleDto ToDto(this Article article) => new(article.Id, article.Title, article.Content, article.Author, article.CreatedAt, article.UpdatedAt);
    
    public static List<ArticleDto> ToDto(this List<Article> articles) => [.. articles.Select(ToDto)];

    public static Article ToModel(this ArticleDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Title,
        Content = dto.Content,
        Author = dto.Author,
        CreatedAt = dto.CreatedAt,
        UpdatedAt = dto.UpdatedAt
    };

    public static Article ToModel(this ArticleCreateDto dto) => new()
    {
        // тоже проверить
        Title = dto.Title,
        Content = dto.Content,
        Author = dto.Author
    };
    

    public static Article ToModel(this ArticleUpdateDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Title,
        Content = dto.Content,
        Author = dto.Author,
        UpdatedAt = DateTime.UtcNow
    };
}