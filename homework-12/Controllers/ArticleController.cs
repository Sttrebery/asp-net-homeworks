using homework_12.DTOs;
using homework_12.Services;
using homework_12.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace homework_12.Controllers;

[Route("articles")]
public class ArticleController(IArticleService service) : Controller
{
    [HttpGet]
    [OutputCache(PolicyName = CacheKeys.ArticleListHtmlPolicy)]
    public async Task<IActionResult> Index([FromQuery] string? author, CancellationToken ct)
    {
        List<ArticleDto> articles;
        
        if (author is not null)
        {
            articles = await service.ListAuthorArticles(author, ct);
        }
        else
        {
            articles = await service.ListArticles(ct);
        }
        
        return View(new ArticleIndexViewModel(articles, author));
    }

    [HttpGet("{id:int}")]
    [OutputCache(PolicyName = CacheKeys.ArticleHtmlPolicy)]
    public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var article = await service.GetArticleById(id, ct);
            
            return View(article);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("create")]
    public IActionResult CreatePage()
    {
        return View("Create", new ArticleCreateDto(string.Empty, string.Empty, string.Empty));
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromForm] ArticleCreateDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", dto);
        }

        var article = await service.CreateArticle(dto, ct);
        
        return RedirectToAction(nameof(Index), ct);
    }

    [HttpGet("{id:int}/edit")]
    public async Task<IActionResult> EditPage([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var article = await service.GetArticleById(id, ct);
            
            return View("Edit",
                new ArticleUpdateDto(
                    article.Id, 
                    article.Title, 
                    article.Content, 
                    article.Author
                )
            );
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
    
    [HttpPost("{id:int}/edit")]
    public async Task<IActionResult> Edit([FromRoute] int id, [FromForm] ArticleUpdateDto dto, CancellationToken ct)
    {
        if(id != dto.Id) return BadRequest();
        
        if (!ModelState.IsValid)
        {
            return View("Edit", dto);
        }
        
        try
        {
            await service.UpdateArticle(dto, ct);
            
            return RedirectToAction(nameof(Index), ct);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id:int}/delete")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        await service.DeleteArticle(id, ct);
        return RedirectToAction(nameof(Index), ct);
    }
}