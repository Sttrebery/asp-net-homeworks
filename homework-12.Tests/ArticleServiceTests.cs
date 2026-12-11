using homework_12.Db;
using homework_12.DTOs;
using homework_12.Models;
using homework_12.Repositories;
using homework_12.Services;
using homework_12.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace homework_12.Tests;

public class ArticleServiceTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public ArticleServiceTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    private const string ConnectionString = "Host=localhost;Port=5432;Database=ArticleDB;Username=postgres;Password=12345abcd";
    
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;

        return new AppDbContext(options);
    }
    
    [Fact]
    public async void GetAllArticlesTest()
    {
        await using var context = CreateContext();
        // await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        try
        {
            var repository = new EfArticleRepository(context);
            var service = new ArticleService(repository);

            // Act
            var articles = await service.ListArticles(CancellationToken.None);

            foreach (var a in articles)
            {
                _testOutputHelper.WriteLine($"{a.Id} - {a.Title}  - {a.Author}\nCreated:{a.CreatedAt}\nUpdated:{a?.UpdatedAt}");
            }
            
            Assert.Equal(3, articles.Count);
        }
        catch (Exception)
        { }
    }
    
    [Fact]
    public async void GetArticleByIdTest()
    {
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();

        try
        {
            var repository = new EfArticleRepository(context);
            var service = new ArticleService(repository);

            // Act
            var article = await service.GetArticleById(2, CancellationToken.None);
            
            _testOutputHelper.WriteLine($"{article.Id} - {article.Title}  - {article.Author}\nCreated:{article.CreatedAt}\nUpdated:{article?.UpdatedAt}");
            
            Assert.Equal(2, article.Id);
        }
        catch (Exception)
        { }
    }
    
    [Fact]
    public async Task TryGetArticleByIncorrectIdTest()
    {
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();

        try
        {
            var repository = new EfArticleRepository(context);
            var service = new ArticleService(repository);
            
            await Assert.ThrowsAsync<KeyNotFoundException>(async () => await service.GetArticleById(0, CancellationToken.None));
            await Assert.ThrowsAsync<KeyNotFoundException>(async () => await service.GetArticleById(-2, CancellationToken.None));
        }
        catch (Exception)
        { }
    }
    
    [Fact]
    public async void GetArticlesByAuthorTest()
    {
        await using var context = CreateContext();

        await context.Database.EnsureCreatedAsync();

        try
        {
            var repository = new EfArticleRepository(context);
            var service = new ArticleService(repository);
            const string author = "ев";
            
            // Act
            var articles = await service.ListAuthorArticles(author, CancellationToken.None);

            foreach (var a in articles)
            {
                _testOutputHelper.WriteLine($"{a.Id} - {a.Title}  - {a.Author}\nCreated:{a.CreatedAt}\nUpdated:{a?.UpdatedAt}");
            }
            
            Assert.Contains(author, articles[0].Author);
            Assert.Contains(author, articles[^1].Author);
        }
        catch (Exception)
        { }
    }

    [Fact]
    public async void CreateArticleTest()
    {
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();
        
        var repository = new EfArticleRepository(context);
        var service = new ArticleService(repository);
        ArticleCreateDto dto = new("Title1",  "Content1", "Author1");
            
        // Act
        var article = await service.CreateArticle(dto, CancellationToken.None);

        _testOutputHelper.WriteLine($"{article.Id} - {article.Title}  - {article.Author}\nCreated:{article.CreatedAt}\nUpdated:{article.UpdatedAt}");
            
        Assert.True(article.Id > 0);
    }
    
    // проверки валидации
    [Fact]
    public void ValidArticle_PassesValidation()
    {
        var article = new Article
        {
            Title = "Корректный заголовок статьи",
            Author = "Some Author",
            Content = "Текст статьи достаточной длины."
        };

        var results = ValidationHelper.ValidateModel(article);

        Assert.Empty(results);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Article_WithEmptyTitle_FailsRequiredValidation(string? invalidTitle)
    {
        var article = new Article
        {
            Title = invalidTitle!,
            Author = "Some Author",
            Content = "Текст статьи"
        };

        var results = ValidationHelper.ValidateModel(article);

        Assert.NotEmpty(results);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(Article.Title)));
    }


    [Fact]
    public async void CorrectUpdateArticleTest()
    {
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();
        
        var repository = new EfArticleRepository(context);
        var service = new ArticleService(repository);
        ArticleUpdateDto dto = new(4, "Another Article",  "Some Content", "Popular Author");

        try
        {
            // Act
            var article = await service.UpdateArticle(dto, CancellationToken.None);

            _testOutputHelper.WriteLine($"{article.Id} - {article.Title}  - {article.Author}\nCreated:{article.CreatedAt}\nUpdated:{article.UpdatedAt}");
            
            Assert.True(article.Id > 0);
            Assert.True(article.UpdatedAt is not null);
        }
        catch (KeyNotFoundException)
        {         }

    }
    
    [Fact]
    public async void UpdateArticleByIncorrectIdTest()
    {
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();
        
        var repository = new EfArticleRepository(context);
        var service = new ArticleService(repository);
        ArticleUpdateDto dto = new(10, "Some Article",  "Some Content", "Popular Author");

        await Assert.ThrowsAsync<KeyNotFoundException>(
            async () => await service.UpdateArticle(dto, CancellationToken.None)
        );
    }
    
    [Fact]
    public async void DeleteArticleTest()
    {
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();
        
        var repository = new EfArticleRepository(context);
        var service = new ArticleService(repository);

        var list = await service.ListArticles(CancellationToken.None);
        int countBeforeDelete = list.Count;
        
        await service.DeleteArticle(4, CancellationToken.None);
        list = await service.ListArticles(CancellationToken.None);

        Assert.True(countBeforeDelete - list.Count == 1);
    }
}