using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class BestellijnContext : DbContext
{
    public BestellijnContext(DbContextOptions<BestellijnContext> options)
        : base(options) { }

    public DbSet<Bestellijn> Bestellijnen { get; set; }
    public DbSet<Bestelling> Bestellingen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bestellijn>(entity =>
        {
            entity.ToTable("Bestellijnen");
            entity.Property(b => b.Omschrijving).IsRequired().HasMaxLength(200);

            entity.HasOne(x => x.Bestelling)
                .WithMany(x => x.Bestellijnen)
                .HasForeignKey(x => x.BestellingId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity<Bestelling>(entity =>
        {
            entity.ToTable("Bestellingen");
            entity.Property(b => b.Referentie).IsRequired().HasMaxLength(20);
            entity.Property(b => b.Klantnaam).IsRequired().HasMaxLength(100);
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bestelling>().HasData(
            new Bestelling { Id = 1, Referentie = "BB-2026-001", Klantnaam = "An Vermeulen" },
            new Bestelling { Id = 2, Referentie = "BB-2026-002", Klantnaam = "Pieter De Wilde" },
            new Bestelling { Id = 3, Referentie = "BB-2026-003", Klantnaam = "Lotte Jacobs" }
        );

        modelBuilder.Entity<Bestellijn>().HasData(
            new Bestellijn { Id = 1, Omschrijving = "Moederbord ASUS B650", Aantal = 1, StukPrijs = 249.99, IsActief = true, BestellingId = 1 },
            new Bestellijn { Id = 2, Omschrijving = "DDR5 32 GB kit", Aantal = 2, StukPrijs = 109.90, IsActief = true, BestellingId = 1 },
            new Bestellijn { Id = 3, Omschrijving = "NVMe SSD 2 TB", Aantal = 1, StukPrijs = 139.00, IsActief = true, BestellingId = 1 },
            new Bestellijn { Id = 4, Omschrijving = "Behuizing midi tower", Aantal = 1, StukPrijs = 89.95, IsActief = false, BestellingId = 1 },
            new Bestellijn { Id = 5, Omschrijving = "Voeding 750 W", Aantal = 1, StukPrijs = 119.00, IsActief = true, BestellingId = 2 },
            new Bestellijn { Id = 6, Omschrijving = "Casefan 120 mm", Aantal = 3, StukPrijs = 14.99, IsActief = true, BestellingId = 2 }
        );
    }
}
