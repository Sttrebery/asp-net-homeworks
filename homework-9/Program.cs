using homework_9.Caching;
using homework_9.Db;
using homework_9.DTOs;
using homework_9.Repositories;
using homework_9.Routes;
using homework_9.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("Postgres")
));

builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddSingleton<ICacheStrategy, MemoryCacheStrategy>();
builder.Services.AddScoped<BookService>();

builder.Services.AddMemoryCache();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureDeletedAsync();
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

app.MapBooks();
app.MapWeather();

app.Run();