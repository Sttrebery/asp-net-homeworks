using homework_9.Db;
using homework_9.Models;
using Microsoft.EntityFrameworkCore;

namespace homework_9.Repositories;

public class EfBookRepository(AppDbContext context) : IBookRepository
{
    public async Task<List<Book>> FindAll(CancellationToken ct)
    {
        return await context.Books.AsNoTracking().ToListAsync(ct);
    }

    public async Task<Book?> FindById(int id, CancellationToken ct)
    {
        return await context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task<Book> Add(Book book, CancellationToken ct)
    {
        await context.Books.AddAsync(book, ct);
        await context.SaveChangesAsync(ct);
        
        return book;
    }

    public async Task<Book> Update(Book book, CancellationToken ct)
    {
        try
        {
            context.Books.Update(book);
            await context.SaveChangesAsync(ct);
        
            return book;
        }
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }
    }

    public async Task<bool> DeleteById(int id, CancellationToken ct)
    {
        var book = await FindById(id, ct);

        if (book is null)
        {
            return false;
        }
        
        context.Books.Remove(book);
        await context.SaveChangesAsync(ct);
            
        return true;

    }
}