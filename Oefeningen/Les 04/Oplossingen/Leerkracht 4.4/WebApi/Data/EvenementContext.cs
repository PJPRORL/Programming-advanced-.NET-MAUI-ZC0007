using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class EvenementContext : DbContext
{
    public EvenementContext(DbContextOptions<EvenementContext> options)
        : base(options) { }

    public DbSet<Evenement> Evenementen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Evenement>(entity =>
        {
            entity.ToTable("Evenementen");
            entity.Property(p => p.Naam).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Locatie).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Datum).IsRequired().HasMaxLength(10);
        });

        modelBuilder.Entity<Evenement>().HasData(
            new Evenement { Id = 1, Naam = "Summer Music Festival", Locatie = "Antwerpen", Datum = "15-07-2026", MaxDeelnemers = 5000, GeregistreerdeDeelnemers = 3200 },
            new Evenement { Id = 2, Naam = "Culinaire Dagen", Locatie = "Brugge", Datum = "22-08-2026", MaxDeelnemers = 200, GeregistreerdeDeelnemers = 145 },
            new Evenement { Id = 3, Naam = "Tech Conference", Locatie = "Gent", Datum = "10-09-2026", MaxDeelnemers = 300, GeregistreerdeDeelnemers = 300 }
        );
    }
}
