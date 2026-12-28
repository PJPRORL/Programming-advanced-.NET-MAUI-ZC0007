using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class FietsverhuurContext : DbContext
{
    public FietsverhuurContext(DbContextOptions<FietsverhuurContext> options)
        : base(options) { }

    public DbSet<Fiets> Fietsen { get; set; }
    public DbSet<Verhuring> Verhuringen { get; set; }
    public DbSet<Accessoire> Accessoires { get; set; }
    public DbSet<FietsAccessoire> FietsAccessoires { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fiets>(entity =>
        {
            entity.ToTable("Fietsen");
            entity.Property(f => f.Type).IsRequired().HasMaxLength(30);
        });

        modelBuilder.Entity<Verhuring>(entity =>
        {
            entity.ToTable("Verhuringen");
            entity.Property(v => v.Actie).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Accessoire>(entity =>
        {
            entity.ToTable("Accessoires");
            entity.Property(a => a.Naam).IsRequired().HasMaxLength(50);
            entity.Property(a => a.PrijsPerDag).IsRequired().HasPrecision(6, 2);
        });

        modelBuilder.Entity<FietsAccessoire>(entity =>
        {
            entity.ToTable("FietsAccessoires");

            entity.HasOne(x => x.Fiets)
                .WithMany(x => x.FietsAccessoires)
                .HasForeignKey(x => x.FietsId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.HasOne(x => x.Accessoire)
                .WithMany(x => x.FietsAccessoires)
                .HasForeignKey(x => x.AccessoireId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Fiets>().HasData(
            new Fiets { Id = 1, Type = "stadsfiets", Framemaat = 54, PrijsPerDag = 12.50, IsBeschikbaar = true },
            new Fiets { Id = 2, Type = "mountainbike", Framemaat = 48, PrijsPerDag = 18.00, IsBeschikbaar = true },
            new Fiets { Id = 3, Type = "e-bike", Framemaat = 56, PrijsPerDag = 25.00, IsBeschikbaar = false },
            new Fiets { Id = 4, Type = "bakfiets", Framemaat = 52, PrijsPerDag = 30.00, IsBeschikbaar = true }
        );

        modelBuilder.Entity<Accessoire>().HasData(
            new Accessoire { Id = 1, Naam = "fietsslot", PrijsPerDag = 1.50m },
            new Accessoire { Id = 2, Naam = "helm", PrijsPerDag = 2.00m },
            new Accessoire { Id = 3, Naam = "kinderzitje", PrijsPerDag = 4.50m },
            new Accessoire { Id = 4, Naam = "fietstas", PrijsPerDag = 1.25m }
        );

        modelBuilder.Entity<FietsAccessoire>().HasData(
            new FietsAccessoire { Id = 1, FietsId = 1, AccessoireId = 1, Aantal = 1 },
            new FietsAccessoire { Id = 2, FietsId = 1, AccessoireId = 4, Aantal = 2 },
            new FietsAccessoire { Id = 3, FietsId = 2, AccessoireId = 1, Aantal = 1 },
            new FietsAccessoire { Id = 4, FietsId = 2, AccessoireId = 2, Aantal = 1 },
            new FietsAccessoire { Id = 5, FietsId = 4, AccessoireId = 3, Aantal = 2 },
            new FietsAccessoire { Id = 6, FietsId = 4, AccessoireId = 1, Aantal = 1 }
        );
    }
}
