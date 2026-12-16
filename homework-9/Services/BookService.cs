using homework_9.Caching;
using homework_9.DTOs;
using homework_9.Mappers;
using homework_9.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace homework_9.Services;

public class BookService(IBookRepository repository, ICacheStrategy cache)
{
    private const string BookListCacheKey = "BookList";
    private const string BookCacheKey = "book-";
    
    public async Task<List<BookDto>> GetBooks(CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(BookListCacheKey, async cancellationToken =>
        {
            var books = await repository.FindAll(cancellationToken);
            return books.ToDto();
        }, ct);
    }

    public async Task<BookDto> GetBookById(int id, CancellationToken ct)
    {
        return await cache.GetOrCreateAsync(BookCacheKey + id, async cancellationToken =>
        {
            var book = await repository.FindById(id, cancellationToken);
        
            return book?.ToDto() ?? throw new KeyNotFoundException("Book not found");
        }, ct);
    }

    public async Task<BookDto> CreateBook(BookCreateDto dto, CancellationToken ct)
    {
        var book = await repository.Add(dto.ToModel(), ct);

        await cache.InvalidateAsync(BookListCacheKey, ct);
        
        return book.ToDto();
    }
    
    public async Task<BookDto> UpdateBook(BookDto dto, CancellationToken ct)
    {
        var book = await repository.Update(dto.ToModel(), ct);

        if (book is null)
        {
            throw new KeyNotFoundException($"Book with id {dto.Id} not found");
        }
        
        await cache.InvalidateAsync(BookListCacheKey, ct);
        await cache.InvalidateAsync(BookCacheKey + book.Id, ct);
        
        return book.ToDto();
    }

    public async Task DeleteBook(int id, CancellationToken ct)
    {
        if (await repository.DeleteById(id, ct))
        {
            await cache.InvalidateAsync(BookListCacheKey, ct);
            await cache.InvalidateAsync(BookCacheKey + id, ct);
        }
    }
}