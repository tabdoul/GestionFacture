using Microsoft.EntityFrameworkCore;
using GestionFacture.Models;

namespace GestionFacture.Data;

public class OkayoDbContext : DbContext
{
    public OkayoDbContext(DbContextOptions<OkayoDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Facture> Factures { get; set; }
    public DbSet<Emetteur> Emetteurs { get; set; }
    public DbSet<Article> Articles { get; set; }
    public DbSet<Caracteristique> Caracteristiques { get; set; }
    public DbSet<Details> Details { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Client>().ToTable("Client");
        modelBuilder.Entity<Client>().HasIndex(c => c.CodeClient).IsUnique();

        modelBuilder.Entity<Facture>().ToTable("Facture");

        modelBuilder.Entity<Emetteur>().ToTable("Emetteur");

        modelBuilder.Entity<Article>().ToTable("Article");
        modelBuilder.Entity<Article>().HasIndex(a => a.CodeArticle).IsUnique();

        modelBuilder.Entity<Caracteristique>().ToTable("Caracteristique");
        modelBuilder.Entity<Details>().ToTable("Details");
    }
}
