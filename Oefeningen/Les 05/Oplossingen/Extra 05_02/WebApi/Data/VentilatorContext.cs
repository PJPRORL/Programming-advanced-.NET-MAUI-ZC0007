using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class VentilatorContext : DbContext
{
    public VentilatorContext(DbContextOptions<VentilatorContext> options)
        : base(options) { }

    public DbSet<Ventilator> Ventilatoren { get; set; }
    public DbSet<Wijziging> Wijzigingen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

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

        modelBuilder.Entity<Ventilator>().HasData(
            new Ventilator { Id = 1, Merk = "Noctua", AfmetingInMm = 120, Verlichting = "geen", Prijs = 29.90 },
            new Ventilator { Id = 2, Merk = "be quiet!", AfmetingInMm = 140, Verlichting = "geen", Prijs = 24.90 },
            new Ventilator { Id = 3, Merk = "Corsair", AfmetingInMm = 120, Verlichting = "RGB", Prijs = 34.90 },
            new Ventilator { Id = 4, Merk = "Arctic", AfmetingInMm = 140, Verlichting = "ARGB", Prijs = 19.99 }
        );
    }
}
