using homework_9.DTOs;
using homework_9.Models;

namespace homework_9.Mappers;

public static class BookMapper
{
    public static BookDto ToDto(this Book book) => new(book.Id, book.Name, book.Author);
    
    public static List<BookDto> ToDto(this List<Book> books) => [.. books.Select(ToDto)];

    public static Book ToModel(this BookCreateDto dto) => new()
    {
        Name = dto.Name,
        Author = dto.Author
    };
    
    public static Book ToModel(this BookDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        Author = dto.Author
    };
}