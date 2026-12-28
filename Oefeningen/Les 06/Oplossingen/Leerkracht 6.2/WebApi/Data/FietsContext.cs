using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class FietsContext : DbContext
{
    public FietsContext(DbContextOptions<FietsContext> options)
        : base(options) { }

    public DbSet<Klant> Klanten { get; set; }
    public DbSet<Product> Producten { get; set; }
    public DbSet<Bestelling> Bestellingen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Klant>(entity =>
        {
            entity.ToTable("Klant");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product");
            entity.Property(p => p.Prijs).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Bestelling>(entity =>
        {
            entity.ToTable("Bestelling");

            entity.HasOne(x => x.Klant)
                .WithMany(x => x.Bestellingen)
                .HasForeignKey(x => x.KlantId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Klant>().HasData(
            new Klant { Id = 1, Voornaam = "Leon", Naam = "Van Der Neffe", AangemaaktDatum = new DateTime(2022, 10, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Klant { Id = 2, Voornaam = "Firmin", Naam = "Van De Kasseinen", AangemaaktDatum = new DateTime(2022, 10, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Klant { Id = 3, Voornaam = "Marcel", Naam = "Kiekeboe", AangemaaktDatum = new DateTime(2022, 10, 3, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Naam = "fiets", Beschrijving = "Dit is een fiets", Prijs = 100.00m },
            new Product { Id = 2, Naam = "koersfiets", Beschrijving = "Dit is een mooie koersfiets", Prijs = 200.00m },
            new Product { Id = 3, Naam = "auto", Beschrijving = "Dit is een auto", Prijs = 2000.00m }
        );

        modelBuilder.Entity<Bestelling>().HasData(
            new Bestelling { Id = 1, KlantId = 1 },
            new Bestelling { Id = 2, KlantId = 2 },
            new Bestelling { Id = 3, KlantId = 3 },
            new Bestelling { Id = 4, KlantId = 2 },
            new Bestelling { Id = 5, KlantId = 3 }
        );
    }
}
