using Microsoft.EntityFrameworkCore;
using GestionFacture.Data;
using GestionFacture.Models;

namespace GestionFacture.Services;

public class FactureService : IFactureService
{
    private readonly OkayoDbContext _context;

    public FactureService(OkayoDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Facture>> ObtenirFacturesAsync()
    {
        return await _context.Factures
            .Include(f => f.Client)
            .Include(f => f.Emetteur)
            .Include(f => f.Details)
            .OrderByDescending(f => f.DateFacturation)
            .ToListAsync();
    }

    public async Task<Facture?> ObtenirFactureParIdAsync(int id)
    {
        return await _context.Factures
            .Include(f => f.Client)
            .Include(f => f.Emetteur)
            .Include(f => f.Details)
                .ThenInclude(d => d.Article)
            .FirstOrDefaultAsync(f => f.IdFacture == id);
    }

    public async Task<Facture> CreerFactureAsync(Facture facture)
    {
        if (facture.Details == null) facture.Details = new List<Details>();

        double totalHt = 0;
        double totalTtc = 0;

        foreach (var detail in facture.Details)
        {
            var articleId = detail.IdArticle;
            if (articleId.HasValue)
            {
                var now = DateTime.UtcNow;
                var caracteristique = await _context.Caracteristiques
                    .Where(c => c.IdArticle == articleId && (c.DateDebut <= now && (c.DateFin == null || c.DateFin >= now)))
                    .FirstOrDefaultAsync();

                if (caracteristique != null)
                {
                    detail.PrixUnitaire = caracteristique.Prix;
                    detail.TauxTva = caracteristique.Tva;
                    detail.NomProduit = caracteristique.NomArticle;
                }
            }

            detail.TotalHt = (detail.PrixUnitaire ?? 0) * (detail.QuantiteProduit ?? 0);
            detail.TotalTtc = detail.TotalHt * (1 + (detail.TauxTva ?? 0) / 100);

            totalHt += detail.TotalHt ?? 0;
            totalTtc += detail.TotalTtc ?? 0;
        }

        facture.TotalHt = totalHt;
        facture.TotalTtc = totalTtc;
        facture.DateFacturation = DateTime.UtcNow;

        _context.Factures.Add(facture);
        await _context.SaveChangesAsync();

        return facture;
    }

    public async Task<Facture> CreerFactureSimpleAsync(string nomArticle, int quantite, double prix)
    {
        var now = DateTime.UtcNow;
        var caracteristique = await _context.Caracteristiques
            .FirstOrDefaultAsync(c => c.NomArticle == nomArticle && (c.DateDebut <= now && (c.DateFin == null || c.DateFin >= now)));

        int articleId;
        string nomProduit = nomArticle;
        double prixUnitaire = prix;
        double tauxTva = 20.0;

        if (caracteristique != null)
        {
            articleId = caracteristique.IdArticle ?? 0;
            nomProduit = caracteristique.NomArticle ?? nomArticle;
            if (prix <= 0) prixUnitaire = caracteristique.Prix ?? 10.0;
            tauxTva = caracteristique.Tva ?? 20.0;
        }
        else
        {
            var nouvelArticle = new Article { Description = nomArticle };
            _context.Articles.Add(nouvelArticle);
            await _context.SaveChangesAsync();
            articleId = nouvelArticle.IdArticle;
        }

        var facture = new Facture
        {
            IdClient = 1,
            IdEmetteur = 1,
            RefFacture = $"SIMP-{DateTime.UtcNow:yyyyMMddHHmm}",
            DateFacturation = DateTime.UtcNow,
            DateEcheance = DateTime.UtcNow.AddDays(30),
            Details = new List<Details>
            {
                new Details
                {
                    IdArticle = articleId,
                    NomProduit = nomProduit,
                    PrixUnitaire = prixUnitaire,
                    TauxTva = tauxTva,
                    QuantiteProduit = quantite
                }
            }
        };

        return await CreerFactureAsync(facture);
    }

    public async Task<bool> ModifierDateEcheanceAsync(int id, DateTime nouvelleDateEcheance)
    {
        var facture = await _context.Factures.FindAsync(id);
        if (facture == null) return false;

        facture.DateEcheance = nouvelleDateEcheance;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SupprimerFactureAsync(int id)
    {
        var facture = await _context.Factures.FindAsync(id);
        if (facture == null) return false;

        _context.Factures.Remove(facture);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<string> ExecuterSqlFichierAsync()
    {
        try
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "commandes_sql.sql");
            if (!File.Exists(filePath)) return "[]";

            string sql = await File.ReadAllTextAsync(filePath);

            using var connection = (Npgsql.NpgsqlConnection)_context.Database.GetDbConnection();
            await connection.OpenAsync();

            using var command = new Npgsql.NpgsqlCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();

            var results = new List<Dictionary<string, object>>();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.GetValue(i);
                }
                results.Add(row);
            }

            return System.Text.Json.JsonSerializer.Serialize(results);
        }
        catch (Exception ex)
        {
            return $"[{{\"Erreur\": \"{ex.Message}\"}}]";
        }
    }
}
