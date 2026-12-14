using homework_12;
using homework_12.Db;
using homework_12.Repositories;
using homework_12.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("Postgres")
));

builder.Services.AddScoped<IArticleRepository, EfArticleRepository>();
builder.Services.AddScoped<IArticleService, ArticleService>();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "ArticleService";
});

builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new()
    {
        Expiration = TimeSpan.FromMinutes(10),
        LocalCacheExpiration = TimeSpan.FromMinutes(2),
    };
});

builder.Services.AddOutputCache(options =>
{
    options.AddPolicy(CacheKeys.ArticleListHtmlPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromMinutes(1))
            .SetVaryByQuery("author")
            .Tag(CacheKeys.ArticleListPolicyTag, CacheKeys.HtmlPolicyTag);
    });
    
    options.AddPolicy(CacheKeys.ArticleListApiPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromSeconds(30))
            .SetVaryByQuery("author")
            .Tag(CacheKeys.ArticleListPolicyTag, CacheKeys.ApiPolicyTag);
    });
    
    options.AddPolicy(CacheKeys.ArticleHtmlPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromMinutes(1))
            .SetVaryByQuery("id")
            .Tag(CacheKeys.HtmlPolicyTag);
    });
    
    options.AddPolicy(CacheKeys.ArticleApiPolicy, policy =>
    {
        policy
            .Expire(TimeSpan.FromSeconds(30))
            .SetVaryByQuery("id")
            .Tag(CacheKeys.ApiPolicyTag);
    });
});

builder.Services.AddControllersWithViews();
// builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

app.UseOutputCache();

app.MapStaticAssets();
app.MapControllers();

app.Run();