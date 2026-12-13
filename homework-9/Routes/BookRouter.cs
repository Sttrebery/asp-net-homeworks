using homework_9.DTOs;
using homework_9.Services;
using Microsoft.AspNetCore.Mvc;

namespace homework_9.Routes;

public static class BookRouter
{
    public static void MapBooks(this IEndpointRouteBuilder app)
    {
        app.MapGet("/books", async (HttpContext _, BookService service) =>
        {
            return Results.Ok(await service.GetBooks());
        });

        app.MapGet("/books/{id:int}", async (HttpContext _, int id, BookService service) =>
        {
            try
            {
                return Results.Ok(await service.GetBookById(id));
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        });

        app.MapPost("/books", async ([FromBody] BookCreateDto dto, BookService service) =>
        {
            var book = await service.CreateBook(dto);
            
            return Results.Created($"/books/{book.Id}", book);
        });
        
        app.MapPut("/books", async ([FromBody] BookDto dto, BookService service) =>
        {
            try
            {
                var book = await service.UpdateBook(dto);
            
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
            
        });
        
        app.MapDelete("/books/{id:int}", async (int id, BookService service) =>
        {
            await service.DeleteBook(id);
            
            return Results.NoContent();
        });
    }
}