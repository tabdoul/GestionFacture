using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionFacture.Models;

public class Facture
{
    [Key]
    public int IdFacture { get; set; }

    [MaxLength(50)]
    public string? RefFacture { get; set; }

    public DateTime? DateFacturation { get; set; }

    public DateTime? DateEcheance { get; set; }

    public int? IdClient { get; set; }

    [ForeignKey("IdClient")]
    public Client? Client { get; set; }

    public int? IdEmetteur { get; set; }

    [ForeignKey("IdEmetteur")]
    public Emetteur? Emetteur { get; set; }

    public double? TotalHt { get; set; }
    public double? TotalTtc { get; set; }

    public ICollection<Details> Details { get; set; } = new List<Details>();
}
