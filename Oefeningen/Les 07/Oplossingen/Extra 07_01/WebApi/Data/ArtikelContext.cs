using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class ArtikelContext : DbContext
{
    public ArtikelContext(DbContextOptions<ArtikelContext> options)
        : base(options) { }

    public DbSet<Artikel> Artikelen { get; set; }
    public DbSet<Leverancier> Leveranciers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artikel>(entity =>
        {
            entity.ToTable("Artikelen");
            entity.Property(a => a.Naam).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Merk).IsRequired().HasMaxLength(50);
            entity.Property(a => a.Soort).IsRequired().HasMaxLength(30);

            entity.HasOne(x => x.Leverancier)
                .WithMany(x => x.Artikelen)
                .HasForeignKey(x => x.LeverancierId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity<Leverancier>(entity =>
        {
            entity.ToTable("Leveranciers");
            entity.Property(l => l.Naam).IsRequired().HasMaxLength(50);
            entity.Property(l => l.Land).IsRequired().HasMaxLength(30);
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Leverancier>().HasData(
            new Leverancier { Id = 1, Naam = "TechDistri", Land = "België", PartnerSinds = new DateTime(2015, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Leverancier { Id = 2, Naam = "Componentenhuis", Land = "Nederland", PartnerSinds = new DateTime(2019, 6, 15, 0, 0, 0, DateTimeKind.Utc) },
            new Leverancier { Id = 3, Naam = "ChipCentraal", Land = "Duitsland", PartnerSinds = new DateTime(2018, 9, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Leverancier { Id = 4, Naam = "Koelwerk", Land = "België", PartnerSinds = new DateTime(2023, 1, 10, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Artikel>().HasData(
            new Artikel { Id = 1, Naam = "ROG Strix B650-A", Merk = "Asus", Soort = "moederbord", Prijs = 249.99, AantalOpVoorraad = 12, Garantiejaren = 3, LeverancierId = 1 },
            new Artikel { Id = 2, Naam = "MAG B650 Tomahawk", Merk = "MSI", Soort = "moederbord", Prijs = 219.00, AantalOpVoorraad = 5, Garantiejaren = 2, LeverancierId = 2 },
            new Artikel { Id = 3, Naam = "Ryzen 5 7600X", Merk = "AMD", Soort = "processor", Prijs = 229.50, AantalOpVoorraad = 3, Garantiejaren = 3, LeverancierId = 3 },
            new Artikel { Id = 4, Naam = "Ryzen 7 7800X3D", Merk = "AMD", Soort = "processor", Prijs = 389.00, AantalOpVoorraad = 0, Garantiejaren = 3, LeverancierId = 3 },
            new Artikel { Id = 5, Naam = "TUF Gaming RTX 4070", Merk = "Asus", Soort = "videokaart", Prijs = 649.00, AantalOpVoorraad = 2, Garantiejaren = 3, LeverancierId = 1 },
            new Artikel { Id = 6, Naam = "Ventus 2X RTX 4060", Merk = "MSI", Soort = "videokaart", Prijs = 299.99, AantalOpVoorraad = 0, Garantiejaren = 2, LeverancierId = 2 }
        );
    }
}
