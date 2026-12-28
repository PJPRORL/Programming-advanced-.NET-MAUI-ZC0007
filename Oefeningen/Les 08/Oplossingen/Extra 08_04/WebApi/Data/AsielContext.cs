using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class AsielContext : DbContext
{
    public AsielContext(DbContextOptions<AsielContext> options)
        : base(options) { }

    public DbSet<Dier> Dieren { get; set; }
    public DbSet<Verblijf> Verblijven { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dier>(entity =>
        {
            entity.ToTable("Dieren");
            entity.Property(d => d.Naam).IsRequired().HasMaxLength(50);
            entity.Property(d => d.Soort).IsRequired().HasMaxLength(30);

            entity.HasOne(x => x.Verblijf)
                .WithMany(x => x.Dieren)
                .HasForeignKey(x => x.VerblijfId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity<Verblijf>(entity =>
        {
            entity.ToTable("Verblijven");
            entity.Property(v => v.Naam).IsRequired().HasMaxLength(30);
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Verblijf>().HasData(
            new Verblijf { Id = 1, Naam = "Kattenkamer", Capaciteit = 6, InGebruikSinds = new DateTime(2012, 4, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Verblijf { Id = 2, Naam = "Hondenren", Capaciteit = 4, InGebruikSinds = new DateTime(2012, 4, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Verblijf { Id = 3, Naam = "Konijnenhok", Capaciteit = 5, InGebruikSinds = new DateTime(2016, 5, 20, 0, 0, 0, DateTimeKind.Utc) },
            new Verblijf { Id = 4, Naam = "Vogelkooi", Capaciteit = 10, InGebruikSinds = new DateTime(2020, 2, 14, 0, 0, 0, DateTimeKind.Utc) },
            new Verblijf { Id = 5, Naam = "Quarantaine", Capaciteit = 2, InGebruikSinds = new DateTime(2024, 9, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Dier>().HasData(
            new Dier { Id = 1, Naam = "Mimi", Soort = "kat", LeeftijdInJaren = 3, IsGechipt = true, VerblijfId = 1 },
            new Dier { Id = 2, Naam = "Tommie", Soort = "kat", LeeftijdInJaren = 1, IsGechipt = false, VerblijfId = 1 },
            new Dier { Id = 3, Naam = "Rex", Soort = "hond", LeeftijdInJaren = 7, IsGechipt = true, VerblijfId = 2 },
            new Dier { Id = 4, Naam = "Bella", Soort = "hond", LeeftijdInJaren = 1, IsGechipt = true, VerblijfId = 2 },
            new Dier { Id = 5, Naam = "Flappie", Soort = "konijn", LeeftijdInJaren = 2, IsGechipt = false, VerblijfId = 3 },
            new Dier { Id = 6, Naam = "Kiki", Soort = "parkiet", LeeftijdInJaren = 4, IsGechipt = false, VerblijfId = 4 }
        );
    }
}
