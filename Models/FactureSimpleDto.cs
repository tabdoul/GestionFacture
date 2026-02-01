namespace GestionFacture.Models;

public class FactureSimpleDto
{
    public string NomArticle { get; set; } = string.Empty;
    public int Quantite { get; set; }
    public double Prix { get; set; }
}
