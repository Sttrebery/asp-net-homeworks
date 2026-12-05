using System.Text.Json;
using homework_7.Loggers;
using homework_7.Middleware;
using homework_7.Models;
using homework_7.Repositories;
using homework_7.Routes;
using homework_7.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddFile(Path.Combine(builder.Environment.ContentRootPath, "logs.txt"));

builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
builder.Services.AddSingleton<ProductService>();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

app.MapProducts();

// Намеренная ошибка для проверки middleware
app.MapGet("/error", (HttpContext context) =>
{
    throw new InvalidOperationException("Test exception");
});

// Имитация критической ошибки 
app.MapGet("/critical", (HttpContext context, ILogger<Program> logger) =>
{
    logger.LogCritical("Critical component failure (simulation): {Method} {Path}",
        context.Request.Method, context.Request.Path);

    return Results.StatusCode(500);
});

app.Run();