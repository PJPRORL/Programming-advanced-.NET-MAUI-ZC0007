using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class FilmCatalogusContext : DbContext
{
    public FilmCatalogusContext(DbContextOptions<FilmCatalogusContext> options)
        : base(options) { }

    public DbSet<Film> Films { get; set; }
    public DbSet<Regisseur> Regisseurs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Film>(entity =>
        {
            entity.ToTable("Films");
            entity.Property(p => p.Titel).IsRequired().HasMaxLength(150);
            entity.Property(p => p.Regisseur).IsRequired().HasMaxLength(150);
            entity.Property(p => p.Genre).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Regisseur>(entity =>
        {
            entity.ToTable("Regisseurs");
        });

        modelBuilder.Entity<Film>().HasData(
            new Film { Id = 1, Titel = "The Shawshank Redemption", Regisseur = "Frank Darabont", Genre = "Drama", Speelduur = 142 },
            new Film { Id = 2, Titel = "Inception", Regisseur = "Christopher Nolan", Genre = "Sci-Fi", Speelduur = 148 },
            new Film { Id = 3, Titel = "De Ontdekking van de Hemel", Regisseur = "Jeroen Krabbé", Genre = "Drama", Speelduur = 165 },
            new Film { Id = 4, Titel = "Interstellar", Regisseur = "Christopher Nolan", Genre = "Sci-Fi", Speelduur = 169 },
            new Film { Id = 5, Titel = "De Avonturen van Pi", Regisseur = "Ang Lee", Genre = "Avontuur", Speelduur = 127 }
        );
    }
}
