using System.ComponentModel.DataAnnotations;

namespace GestionFacture.Models;

public class Client
{
    [Key]
    public int IdClient { get; set; }

    public int? CodeClient { get; set; }

    [MaxLength(50)]
    public string? NomClient { get; set; }

    [MaxLength(50)]
    public string? PrenomClient { get; set; }

    [MaxLength(50)]
    public string? CpostalClient { get; set; }

    [MaxLength(100)]
    public string? VilleClient { get; set; }
}
