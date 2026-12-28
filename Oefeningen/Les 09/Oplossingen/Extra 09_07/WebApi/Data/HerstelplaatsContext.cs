using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class HerstelplaatsContext : DbContext
{
    public HerstelplaatsContext(DbContextOptions<HerstelplaatsContext> options)
        : base(options) { }

    public DbSet<Herstelling> Herstellingen { get; set; }
    public DbSet<Technieker> Techniekers { get; set; }
    public DbSet<Onderdeel> Onderdelen { get; set; }
    public DbSet<HerstelOnderdeel> HerstelOnderdelen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Herstelling>(entity =>
        {
            entity.ToTable("Herstellingen");
            entity.Property(h => h.KlantNaam).IsRequired().HasMaxLength(100);
            entity.Property(h => h.Toestel).IsRequired().HasMaxLength(50);
            entity.Property(h => h.Probleem).IsRequired().HasMaxLength(200);
            entity.Property(h => h.Status).IsRequired().HasMaxLength(30);

            entity.HasOne(x => x.Technieker)
                .WithMany(x => x.Herstellingen)
                .HasForeignKey(x => x.TechniekerId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity<Technieker>(entity =>
        {
            entity.ToTable("Techniekers");
            entity.Property(t => t.Naam).IsRequired().HasMaxLength(100);
            entity.Property(t => t.Specialisatie).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Onderdeel>(entity =>
        {
            entity.ToTable("Onderdelen");
            entity.Property(o => o.Naam).IsRequired().HasMaxLength(100);
            entity.Property(o => o.Beschrijving).HasMaxLength(200);
            entity.Property(o => o.Prijs).IsRequired().HasPrecision(8, 2);
        });

        modelBuilder.Entity<HerstelOnderdeel>(entity =>
        {
            entity.ToTable("HerstelOnderdelen");

            entity.HasOne(x => x.Herstelling)
                .WithMany(x => x.HerstelOnderdelen)
                .HasForeignKey(x => x.HerstellingId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.HasOne(x => x.Onderdeel)
                .WithMany(x => x.HerstelOnderdelen)
                .HasForeignKey(x => x.OnderdeelId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Technieker>().HasData(
            new Technieker { Id = 1, Naam = "Sven Mertens", Specialisatie = "Laptops", InDienstSinds = new DateTime(2019, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Technieker { Id = 2, Naam = "Nora Aerts", Specialisatie = "Desktops", InDienstSinds = new DateTime(2021, 9, 15, 0, 0, 0, DateTimeKind.Utc) },
            new Technieker { Id = 3, Naam = "Bram De Wilde", Specialisatie = "Randapparatuur", InDienstSinds = new DateTime(2024, 1, 8, 0, 0, 0, DateTimeKind.Utc) },
            new Technieker { Id = 4, Naam = "Lotte Vos", Specialisatie = "Netwerken", InDienstSinds = new DateTime(2025, 6, 30, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Herstelling>().HasData(
            new Herstelling { Id = 1, KlantNaam = "Peeters", Toestel = "Laptop", Probleem = "Scherm gebarsten", Status = "In behandeling", Kostprijs = 189.50, TechniekerId = 1 },
            new Herstelling { Id = 2, KlantNaam = "Janssens", Toestel = "Desktop", Probleem = "Start niet op", Status = "Ontvangen", Kostprijs = 75.00, TechniekerId = 2 },
            new Herstelling { Id = 3, KlantNaam = "Maes", Toestel = "Laptop", Probleem = "Batterij laadt niet op", Status = "Klaar", Kostprijs = 129.75, TechniekerId = 1 },
            new Herstelling { Id = 4, KlantNaam = "Claes", Toestel = "Printer", Probleem = "Papier loopt vast", Status = "Afgehaald", Kostprijs = 45.25, TechniekerId = 3 },
            new Herstelling { Id = 5, KlantNaam = "Wouters", Toestel = "Smartphone", Probleem = "Laadpoort defect", Status = "Klaar", Kostprijs = 59.50, TechniekerId = 3 },
            new Herstelling { Id = 6, KlantNaam = "Willems", Toestel = "Desktop", Probleem = "Ventilator maakt lawaai", Status = "In behandeling", Kostprijs = 35.50, TechniekerId = 2 }
        );

        modelBuilder.Entity<Onderdeel>().HasData(
            new Onderdeel { Id = 1, Naam = "Laptopscherm 15,6 inch", Beschrijving = "Full HD, mat", Prijs = 119.00m },
            new Onderdeel { Id = 2, Naam = "Laptopbatterij", Beschrijving = "4 cellen, 56 Wh", Prijs = 69.50m },
            new Onderdeel { Id = 3, Naam = "Voeding 500 W", Beschrijving = null, Prijs = 54.75m },
            new Onderdeel { Id = 4, Naam = "Ventilator 120 mm", Beschrijving = "Stil, 3 pinnen", Prijs = 12.25m },
            new Onderdeel { Id = 5, Naam = "Thermische pasta", Beschrijving = null, Prijs = 7.50m },
            new Onderdeel { Id = 6, Naam = "Laadpoort USB-C", Beschrijving = "Voor smartphones", Prijs = 18.00m }
        );

        modelBuilder.Entity<HerstelOnderdeel>().HasData(
            new HerstelOnderdeel { Id = 1, HerstellingId = 1, OnderdeelId = 1, Aantal = 1 },
            new HerstelOnderdeel { Id = 2, HerstellingId = 1, OnderdeelId = 5, Aantal = 0.5 },
            new HerstelOnderdeel { Id = 3, HerstellingId = 3, OnderdeelId = 2, Aantal = 1 },
            new HerstelOnderdeel { Id = 4, HerstellingId = 6, OnderdeelId = 5, Aantal = 0.5 },
            new HerstelOnderdeel { Id = 5, HerstellingId = 6, OnderdeelId = 4, Aantal = 2 },
            new HerstelOnderdeel { Id = 6, HerstellingId = 2, OnderdeelId = 3, Aantal = 1 },
            new HerstelOnderdeel { Id = 7, HerstellingId = 5, OnderdeelId = 6, Aantal = 1 }
        );
    }
}
