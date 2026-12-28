using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class BestellijnContext : DbContext
{
    public BestellijnContext(DbContextOptions<BestellijnContext> options)
        : base(options) { }

    public DbSet<Bestellijn> Bestellijnen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bestellijn>(entity =>
        {
            entity.ToTable("Bestellijnen");
            entity.Property(b => b.Omschrijving).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Bestellijn>().HasData(
            new Bestellijn { Id = 1, Omschrijving = "Moederbord ASUS B650", Aantal = 1, StukPrijs = 249.99, IsActief = true },
            new Bestellijn { Id = 2, Omschrijving = "DDR5 32 GB kit", Aantal = 2, StukPrijs = 109.90, IsActief = true },
            new Bestellijn { Id = 3, Omschrijving = "NVMe SSD 2 TB", Aantal = 1, StukPrijs = 139.00, IsActief = true },
            new Bestellijn { Id = 4, Omschrijving = "Behuizing midi tower", Aantal = 1, StukPrijs = 89.95, IsActief = false },
            new Bestellijn { Id = 5, Omschrijving = "Voeding 750 W", Aantal = 1, StukPrijs = 119.00, IsActief = true },
            new Bestellijn { Id = 6, Omschrijving = "Casefan 120 mm", Aantal = 3, StukPrijs = 14.99, IsActief = true }
        );
    }
}
