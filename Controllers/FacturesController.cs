using Microsoft.AspNetCore.Mvc;
using GestionFacture.Models;
using GestionFacture.Services;

namespace GestionFacture.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FacturesController : ControllerBase
{
    private readonly IFactureService _factureService;

    public FacturesController(IFactureService factureService)
    {
        _factureService = factureService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Facture>>> GetFactures()
    {
        var factures = await _factureService.ObtenirFacturesAsync();
        return Ok(factures);
    }

    [HttpGet("execute-sql")]
    public async Task<ActionResult> ExecuteSqlFromFile()
    {
        var jsonResult = await _factureService.ExecuterSqlFichierAsync();
        return Content(jsonResult, "application/json");
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Facture>> DetailFacture(int id)
    {
        var facture = await _factureService.ObtenirFactureParIdAsync(id);

        if (facture == null)
        {
            return NotFound();
        }

        return Ok(facture);
    }

    [HttpPost]
    public async Task<ActionResult<Facture>> CreerFacture(Facture facture)
    {
        var createdFacture = await _factureService.CreerFactureAsync(facture);
        return CreatedAtAction(nameof(DetailFacture), new { id = createdFacture.IdFacture }, createdFacture);
    }

    [HttpPost("simple")]
    public async Task<ActionResult<Facture>> CreerFactureSimple(FactureSimpleDto dto)
    {
        var createdFacture = await _factureService.CreerFactureSimpleAsync(dto.NomArticle, dto.Quantite, dto.Prix);
        return CreatedAtAction(nameof(DetailFacture), new { id = createdFacture.IdFacture }, createdFacture);
    }

    [HttpPatch("{id}/echeance")]
    public async Task<IActionResult> ChangerEcheance(int id, [FromQuery] DateTime nouvelleDateEcheance)
    {
        var result = await _factureService.ModifierDateEcheanceAsync(id, nouvelleDateEcheance);
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> SupprimerFacture(int id)
    {
        var result = await _factureService.SupprimerFactureAsync(id);
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}
