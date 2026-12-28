using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class AsielContext : DbContext
{
    public AsielContext(DbContextOptions<AsielContext> options)
        : base(options) { }

    public DbSet<Dier> Dieren { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Dier>(entity =>
        {
            entity.ToTable("Dieren");
            entity.Property(d => d.Naam).IsRequired().HasMaxLength(50);
            entity.Property(d => d.Soort).IsRequired().HasMaxLength(30);
        });

        modelBuilder.Entity<Dier>().HasData(
            new Dier { Id = 1, Naam = "Mimi", Soort = "kat", LeeftijdInJaren = 3, Verblijfsnummer = 2, IsGechipt = true },
            new Dier { Id = 2, Naam = "Tommie", Soort = "kat", LeeftijdInJaren = 1, Verblijfsnummer = 2, IsGechipt = false },
            new Dier { Id = 3, Naam = "Rex", Soort = "hond", LeeftijdInJaren = 7, Verblijfsnummer = 5, IsGechipt = true },
            new Dier { Id = 4, Naam = "Bella", Soort = "hond", LeeftijdInJaren = 1, Verblijfsnummer = 5, IsGechipt = true },
            new Dier { Id = 5, Naam = "Flappie", Soort = "konijn", LeeftijdInJaren = 2, Verblijfsnummer = 8, IsGechipt = false },
            new Dier { Id = 6, Naam = "Kiki", Soort = "parkiet", LeeftijdInJaren = 4, Verblijfsnummer = 9, IsGechipt = false }
        );
    }
}
