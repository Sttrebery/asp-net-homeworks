using homework_9.Db;
using homework_9.Models;
using Microsoft.EntityFrameworkCore;

namespace homework_9.Repositories;

public class EfBookRepository(AppDbContext context) : IBookRepository
{
    public async Task<List<Book>> FindAll()
    {
        return await context.Books.AsNoTracking().ToListAsync();
    }

    public async Task<Book?> FindById(int id)
    {
        return await context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book> Add(Book book)
    {
        await context.Books.AddAsync(book);
        await context.SaveChangesAsync();
        
        return book;
    }

    public async Task<Book> Update(Book book)
    {
        try
        {
            context.Books.Update(book);
            await context.SaveChangesAsync();
        
            return book;
        }
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }
    }

    public async Task<bool> DeleteById(int id)
    {
        var book = await FindById(id);

        if (book is null)
        {
            return false;
        }
        
        context.Books.Remove(book);
        await context.SaveChangesAsync();
            
        return true;

    }
}