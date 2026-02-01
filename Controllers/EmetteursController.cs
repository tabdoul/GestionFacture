using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionFacture.Data;
using GestionFacture.Models;

namespace GestionFacture.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmetteursController : ControllerBase
{
    private readonly OkayoDbContext _context;

    public EmetteursController(OkayoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Emetteur>>> GetEmetteurs()
    {
        return await _context.Emetteurs.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Emetteur>> GetEmetteur(int id)
    {
        var emetteur = await _context.Emetteurs.FindAsync(id);

        if (emetteur == null)
        {
            return NotFound();
        }

        return emetteur;
    }

    [HttpPost]
    public async Task<ActionResult<Emetteur>> PostEmetteur(Emetteur emetteur)
    {
        _context.Emetteurs.Add(emetteur);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEmetteur), new { id = emetteur.IdEmetteur }, emetteur);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutEmetteur(int id, Emetteur emetteur)
    {
        if (id != emetteur.IdEmetteur)
        {
            return BadRequest();
        }

        _context.Entry(emetteur).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmetteurExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmetteur(int id)
    {
        var emetteur = await _context.Emetteurs.FindAsync(id);
        if (emetteur == null)
        {
            return NotFound();
        }

        _context.Emetteurs.Remove(emetteur);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EmetteurExists(int id)
    {
        return _context.Emetteurs.Any(e => e.IdEmetteur == id);
    }
}
