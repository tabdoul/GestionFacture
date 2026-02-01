using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionFacture.Models;
public class Caracteristique
{
    [Key]
    public int Id { get; set; }

    public int? IdArticle { get; set; }

    [ForeignKey("IdArticle")]
    public Article? Article { get; set; }

    public double? Tva { get; set; }
    public double? Prix { get; set; }
    public DateTime? DateDebut { get; set; }
    public DateTime? DateFin { get; set; }

    [MaxLength(50)]
    public string? NomArticle { get; set; }
}
