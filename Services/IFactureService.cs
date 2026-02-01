using GestionFacture.Models;

namespace GestionFacture.Services;

public interface IFactureService
{
    Task<IEnumerable<Facture>> ObtenirFacturesAsync();
    Task<Facture?> ObtenirFactureParIdAsync(int id);
    Task<Facture> CreerFactureAsync(Facture facture);
    Task<Facture> CreerFactureSimpleAsync(string nomArticle, int quantite, double prix);
    Task<bool> ModifierDateEcheanceAsync(int id, DateTime nouvelleDateEcheance);
    Task<bool> SupprimerFactureAsync(int id);
    Task<string> ExecuterSqlFichierAsync();
}
