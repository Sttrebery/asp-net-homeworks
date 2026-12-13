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
    
    public async Task<List<BookDto>> GetBooks()
    {
        // задание 1
        // return await cache.GetOrCreateAsync(BookListCacheKey, async () =>
        // {
        //     var books = await repository.FindAll();
        //     return books.ToDto();
        // });
        
        // задание 3
        return await cache.GetOrCreateAsync(BookListCacheKey, async () =>
        {
            var books = await repository.FindAll();
            return books.ToDto();
        }, new MemoryCacheEntryOptions().SetSize(4).SetPriority(CacheItemPriority.High));
    }

    public async Task<BookDto> GetBookById(int id)
    {
        // задание 1
        // return await cache.GetOrCreateAsync(BookCacheKey + id, async () =>
        // {
        //     var book = await repository.FindById(id);
        //
        //     return book?.ToDto() ?? throw new KeyNotFoundException("Product not found");
        // });
        
        // задание 3
        return await cache.GetOrCreateAsync(BookCacheKey + id, async () =>
        {
            var book = await repository.FindById(id);

            return book?.ToDto() ?? throw new KeyNotFoundException("Product not found");
        }, new MemoryCacheEntryOptions().SetSize(1).SetPriority(CacheItemPriority.Low));
    }

    public async Task<BookDto> CreateBook(BookCreateDto dto)
    {
        var book = await repository.Add(dto.ToModel());

        await cache.InvalidateAsync(BookListCacheKey);
        
        return book.ToDto();
    }
    
    public async Task<BookDto> UpdateBook(BookDto dto)
    {
        var book = await repository.Update(dto.ToModel());

        if (book is null)
        {
            throw new KeyNotFoundException($"Book with id {dto.Id} not found");
        }
        
        await cache.InvalidateAsync(BookListCacheKey);
        await cache.InvalidateAsync(BookCacheKey + book.Id);
        
        return book.ToDto();
    }

    public async Task DeleteBook(int id)
    {
        if (await repository.DeleteById(id))
        {
            await cache.InvalidateAsync(BookListCacheKey);
            await cache.InvalidateAsync(BookCacheKey + id);
        }
    }
}