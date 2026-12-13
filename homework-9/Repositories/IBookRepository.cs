using homework_9.Models;

namespace homework_9.Repositories;

public interface IBookRepository
{
    Task<List<Book>> FindAll();
    
    Task<Book?> FindById(int id);
    
    Task<Book> Add(Book book);
    
    Task<Book> Update(Book book);
    
    Task<bool> DeleteById(int id);
}