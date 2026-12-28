using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class WebshopContext : DbContext
{
    public WebshopContext(DbContextOptions<WebshopContext> options)
        : base(options) { }

    public DbSet<Klant> Klanten { get; set; }
    public DbSet<Product> Producten { get; set; }
    public DbSet<Bestelling> Bestellingen { get; set; }
    public DbSet<OrderLijn> OrderLijnen { get; set; }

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

        modelBuilder.Entity<OrderLijn>(entity =>
        {
            entity.ToTable("OrderLijn");

            entity.HasOne(x => x.Bestelling)
                .WithMany(x => x.OrderLijnen)
                .HasForeignKey(x => x.BestellingId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.HasOne(x => x.Product)
                .WithMany(x => x.OrderLijnen)
                .HasForeignKey(x => x.ProductId)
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

        modelBuilder.Entity<OrderLijn>().HasData(
            new OrderLijn { Id = 1, Aantal = 3, BestellingId = 1, ProductId = 1 },
            new OrderLijn { Id = 2, Aantal = 7, BestellingId = 1, ProductId = 2 },
            new OrderLijn { Id = 3, Aantal = 4, BestellingId = 2, ProductId = 1 },
            new OrderLijn { Id = 4, Aantal = 1, BestellingId = 2, ProductId = 2 },
            new OrderLijn { Id = 5, Aantal = 2, BestellingId = 3, ProductId = 1 },
            new OrderLijn { Id = 6, Aantal = 3, BestellingId = 4, ProductId = 1 },
            new OrderLijn { Id = 7, Aantal = 1, BestellingId = 4, ProductId = 3 },
            new OrderLijn { Id = 8, Aantal = 2, BestellingId = 5, ProductId = 1 },
            new OrderLijn { Id = 9, Aantal = 6, BestellingId = 5, ProductId = 2 },
            new OrderLijn { Id = 10, Aantal = 10, BestellingId = 5, ProductId = 3 }
        );
    }
}
