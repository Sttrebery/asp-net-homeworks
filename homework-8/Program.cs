using homework_8;
using homework_8.Middlewares;
using homework_8.Routes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(10);
        options.Cookie.Name = "OurSessionId";
    }
);

var app = builder.Build();

app.UseSession();

// задание 1
app.UseItemsMiddlewares();

// задание 2
app.MapThemes();

// Задание 3
app.MapCarts();

app.Run();