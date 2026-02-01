using System.ComponentModel.DataAnnotations;

namespace GestionFacture.Models;

public class Article
{
    [Key]
    public int IdArticle { get; set; }

    public int? CodeArticle { get; set; }

    [MaxLength(100)]
    public string? Description { get; set; }

    public ICollection<Caracteristique> Caracteristiques { get; set; } = new List<Caracteristique>();
    public ICollection<Details> Details { get; set; } = new List<Details>();
}
