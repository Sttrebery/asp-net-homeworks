using homework_12.Db;
using homework_12.Models;
using Microsoft.EntityFrameworkCore;

namespace homework_12.Repositories;

public class EfArticleRepository(AppDbContext context) : IArticleRepository
{
    public async Task<List<Article>> FindAll(CancellationToken ct)
        => await context.Articles.AsNoTracking().ToListAsync(ct);

    public async Task<Article?> FindById(int id, CancellationToken ct)
        => await context.Articles.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<List<Article>> FindByAuthor(string author, CancellationToken ct)
    {
        return await context.Articles.AsNoTracking()
            .Where(a => EF.Functions.ILike(a.Author, $"%{author.Trim()}%"))
            .ToListAsync(ct); 
    }

    public async Task<Article> Insert(Article article, CancellationToken ct)
    {
        await context.Articles.AddAsync(article, ct);
        await context.SaveChangesAsync(ct);
        
        return article;
    }

    public async Task<Article> Update(Article article, CancellationToken ct)
    {
        try
        {
            var existing = await context.Articles
                .FirstOrDefaultAsync(a => a.Id == article.Id, ct);

            if (existing is null)
            {
                throw new KeyNotFoundException($"Article with id {article.Id} not found");
            }

            existing.Title = article.Title;
            existing.Content = article.Content;
            existing.Author = article.Author;
            existing.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync(ct);

            return existing;
        }
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }
    }

    public async Task<bool> DeleteById(int id, CancellationToken ct)
    {
        var article = await FindById(id, ct);

        if (article is null)
        {
            return false;
        }
        
        context.Articles.Remove(article);
        await context.SaveChangesAsync(ct);
        
        return true;
    }
}