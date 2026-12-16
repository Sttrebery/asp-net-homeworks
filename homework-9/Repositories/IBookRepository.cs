using homework_9.Models;

namespace homework_9.Repositories;

public interface IBookRepository
{
    Task<List<Book>> FindAll(CancellationToken ct);
    
    Task<Book?> FindById(int id, CancellationToken ct);
    
    Task<Book> Add(Book book, CancellationToken ct);
    
    Task<Book> Update(Book book, CancellationToken ct);
    
    Task<bool> DeleteById(int id, CancellationToken ct);
}