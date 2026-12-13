using homework_12.Models;

namespace homework_12.Repositories;

public interface IArticleRepository
{
    Task<List<Article>> FindAll(CancellationToken ct);
    
    Task<Article?> FindById(int id, CancellationToken ct);
    
    Task<List<Article>> FindByAuthor(string author, CancellationToken ct);
    
    Task<Article> Insert(Article article, CancellationToken ct);
    
    Task<Article> Update(Article article, CancellationToken ct);
    
    Task<bool> DeleteById(int id, CancellationToken ct);
}