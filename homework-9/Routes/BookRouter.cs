using homework_9.DTOs;
using homework_9.Services;
using Microsoft.AspNetCore.Mvc;

namespace homework_9.Routes;

public static class BookRouter
{
    public static void MapBooks(this IEndpointRouteBuilder app)
    {
        app.MapGet("/books", async (BookService service, CancellationToken ct) =>
        {
            return Results.Ok(await service.GetBooks(ct));
        });

        app.MapGet("/books/{id:int}", async (int id, BookService service, CancellationToken ct) =>
        {
            try
            {
                return Results.Ok(await service.GetBookById(id, ct));
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        });

        app.MapPost("/books", async ([FromBody] BookCreateDto dto, BookService service, CancellationToken ct) =>
        {
            var book = await service.CreateBook(dto, ct);
            
            return Results.Created($"/books/{book.Id}", book);
        });
        
        app.MapPut("/books", async ([FromBody] BookDto dto, BookService service, CancellationToken ct) =>
        {
            try
            {
                var book = await service.UpdateBook(dto, ct);
            
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
            
        });
        
        app.MapDelete("/books/{id:int}", async (int id, BookService service, CancellationToken ct) =>
        {
            await service.DeleteBook(id, ct);
            
            return Results.NoContent();
        });
    }
}