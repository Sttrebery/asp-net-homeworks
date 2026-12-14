using homework_12.DTOs;
using homework_12.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace homework_12.Controllers;

[ApiController]
[Route("api/articles")]
public class ArticleApiController(IArticleService service) : ControllerBase
{
    [HttpGet]
    [OutputCache(PolicyName = CacheKeys.ArticleListApiPolicy)]
    public async Task<ActionResult<List<ArticleDto>>> Index([FromQuery] string? author, CancellationToken ct)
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
        
        return Ok(articles);
    }

    [HttpGet("{id:int}")]
    [OutputCache(PolicyName = CacheKeys.ArticleApiPolicy)]
    public async Task<ActionResult<ArticleDto>> Details([FromRoute] int id, CancellationToken ct)
    {
        try
        {
            var article = await service.GetArticleById(id, ct);
            
            return Ok(article);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost("create")]
    public async Task<ActionResult> Create(ArticleCreateDto dto, CancellationToken ct)
    {
        var article = await service.CreateArticle(dto, ct);
        
        return CreatedAtAction(nameof(Details), new { id = article.Id }, article);
    }

    [HttpPut("edit")]
    public async Task<ActionResult> Update(ArticleUpdateDto dto, CancellationToken ct)
    {
        try
        {
            var article = await service.UpdateArticle(dto, ct);
                
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
    
    [HttpDelete("{id:int}/delete")]
    public async Task<ActionResult> DeleteBook([FromRoute] int id, CancellationToken ct)
    {
        if (await service.DeleteArticle(id, ct))
        {
            return NoContent();
        }
        
        return NotFound();
    }
    
}