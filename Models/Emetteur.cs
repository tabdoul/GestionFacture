using System.ComponentModel.DataAnnotations;

namespace GestionFacture.Models;

public class Emetteur
{
    [Key]
    public int IdEmetteur { get; set; }

    [MaxLength(50)]
    public string? NomEmetteur { get; set; }

    [MaxLength(100)]
    public string? AdrEmetteur { get; set; }

    [MaxLength(10)]
    public string? CpostalEmettre { get; set; }

    [MaxLength(50)]
    public string? VilleEmetteur { get; set; }

    [MaxLength(20)]
    public string? IbanEmetteur { get; set; }

    [MaxLength(10)]
    public string? BicEmetteur { get; set; }
}
