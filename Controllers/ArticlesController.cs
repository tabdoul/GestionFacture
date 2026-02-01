using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionFacture.Data;
using GestionFacture.Models;

namespace GestionFacture.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly OkayoDbContext _context;

    public ArticlesController(OkayoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Article>>> GetArticles()
    {
        return await _context.Articles
            .Include(a => a.Caracteristiques)
            .ToListAsync();
    }

    [HttpGet("names")]
    public async Task<ActionResult<IEnumerable<string>>> GetArticleNames()
    {
        var names = await _context.Articles
            .Select(a => a.Description)
            .Where(d => d != null)
            .Distinct()
            .ToListAsync();

        return Ok(names.Cast<string>());
    }

    [HttpGet("price/{name}")]
    public async Task<ActionResult<double>> GetPriceByName(string name)
    {
        var now = DateTime.UtcNow;
        var caracteristique = await _context.Caracteristiques
            .FirstOrDefaultAsync(c => c.NomArticle == name && (c.DateDebut <= now && (c.DateFin == null || c.DateFin >= now)));

        if (caracteristique != null)
        {
            return Ok(caracteristique.Prix ?? 10.0);
        }

        return Ok(10.0);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Article>> GetArticle(int id)
    {
        var article = await _context.Articles
            .Include(a => a.Caracteristiques)
            .FirstOrDefaultAsync(a => a.IdArticle == id);

        if (article == null)
        {
            return NotFound();
        }

        return article;
    }

    [HttpPost]
    public async Task<ActionResult<Article>> PostArticle(Article article)
    {
        _context.Articles.Add(article);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetArticle), new { id = article.IdArticle }, article);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutArticle(int id, Article article)
    {
        if (id != article.IdArticle)
        {
            return BadRequest();
        }

        _context.Entry(article).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ArticleExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArticle(int id)
    {
        var article = await _context.Articles.FindAsync(id);
        if (article == null)
        {
            return NotFound();
        }

        _context.Articles.Remove(article);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ArticleExists(int id)
    {
        return _context.Articles.Any(e => e.IdArticle == id);
    }
}
