using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionFacture.Models;

public class Details
{
    [Key]
    public int Id { get; set; }

    public int? IdArticle { get; set; }

    [ForeignKey("IdArticle")]
    public Article? Article { get; set; }

    public int? IdFacture { get; set; }

    [ForeignKey("IdFacture")]
    public Facture? Facture { get; set; }

    [MaxLength(50)]
    public string? NomProduit { get; set; }
    public double? PrixUnitaire { get; set; }
    public double? TauxTva { get; set; }
    public int? QuantiteProduit { get; set; }
    public double? TotalHt { get; set; }
    public double? TotalTtc { get; set; }
}
