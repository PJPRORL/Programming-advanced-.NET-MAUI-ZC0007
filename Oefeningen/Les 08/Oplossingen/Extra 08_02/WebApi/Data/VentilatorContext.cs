using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class VentilatorContext : DbContext
{
    public VentilatorContext(DbContextOptions<VentilatorContext> options)
        : base(options) { }

    public DbSet<Ventilator> Ventilatoren { get; set; }
    public DbSet<Wijziging> Wijzigingen { get; set; }
    public DbSet<Behuizing> Behuizingen { get; set; }
    public DbSet<Compatibiliteit> Compatibiliteiten { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ventilator>(entity =>
        {
            entity.ToTable("Ventilatoren");
            entity.Property(v => v.Merk).IsRequired().HasMaxLength(50);
            entity.Property(v => v.Verlichting).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Wijziging>(entity =>
        {
            entity.ToTable("Wijzigingen");
            entity.Property(w => w.Actie).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Behuizing>(entity =>
        {
            entity.ToTable("Behuizingen");
            entity.Property(b => b.Naam).IsRequired().HasMaxLength(50);
            entity.Property(b => b.Formaat).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Compatibiliteit>(entity =>
        {
            entity.ToTable("Compatibiliteiten");

            entity.HasOne(x => x.Behuizing)
                .WithMany(x => x.Compatibiliteiten)
                .HasForeignKey(x => x.BehuizingId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            entity.HasOne(x => x.Ventilator)
                .WithMany(x => x.Compatibiliteiten)
                .HasForeignKey(x => x.VentilatorId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ventilator>().HasData(
            new Ventilator { Id = 1, Merk = "Noctua", AfmetingInMm = 120, Verlichting = "geen", Prijs = 29.90 },
            new Ventilator { Id = 2, Merk = "be quiet!", AfmetingInMm = 140, Verlichting = "geen", Prijs = 24.90 },
            new Ventilator { Id = 3, Merk = "Corsair", AfmetingInMm = 120, Verlichting = "RGB", Prijs = 34.90 },
            new Ventilator { Id = 4, Merk = "Arctic", AfmetingInMm = 140, Verlichting = "ARGB", Prijs = 19.99 }
        );

        modelBuilder.Entity<Behuizing>().HasData(
            new Behuizing { Id = 1, Naam = "Silent Base", Formaat = "midi tower" },
            new Behuizing { Id = 2, Naam = "Airflow Mini", Formaat = "mini tower" },
            new Behuizing { Id = 3, Naam = "Studio XL", Formaat = "big tower" }
        );

        modelBuilder.Entity<Compatibiliteit>().HasData(
            new Compatibiliteit { Id = 1, BehuizingId = 1, VentilatorId = 1, AantalPlaatsen = 3 },
            new Compatibiliteit { Id = 2, BehuizingId = 1, VentilatorId = 2, AantalPlaatsen = 2 },
            new Compatibiliteit { Id = 3, BehuizingId = 2, VentilatorId = 1, AantalPlaatsen = 2 },
            new Compatibiliteit { Id = 4, BehuizingId = 2, VentilatorId = 3, AantalPlaatsen = 2 },
            new Compatibiliteit { Id = 5, BehuizingId = 3, VentilatorId = 2, AantalPlaatsen = 4 },
            new Compatibiliteit { Id = 6, BehuizingId = 3, VentilatorId = 4, AantalPlaatsen = 3 }
        );
    }
}
