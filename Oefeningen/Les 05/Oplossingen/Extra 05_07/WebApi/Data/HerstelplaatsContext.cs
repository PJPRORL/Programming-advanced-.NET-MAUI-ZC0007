using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class HerstelplaatsContext : DbContext
{
    public HerstelplaatsContext(DbContextOptions<HerstelplaatsContext> options)
        : base(options) { }

    public DbSet<Herstelling> Herstellingen { get; set; }
    public DbSet<Technieker> Techniekers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Herstelling>(entity =>
        {
            entity.ToTable("Herstellingen");
            entity.Property(h => h.KlantNaam).IsRequired().HasMaxLength(100);
            entity.Property(h => h.Toestel).IsRequired().HasMaxLength(50);
            entity.Property(h => h.Probleem).IsRequired().HasMaxLength(200);
            entity.Property(h => h.Status).IsRequired().HasMaxLength(30);
        });

        modelBuilder.Entity<Technieker>(entity =>
        {
            entity.ToTable("Techniekers");
            entity.Property(t => t.Naam).IsRequired().HasMaxLength(100);
            entity.Property(t => t.Specialisatie).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Herstelling>().HasData(
            new Herstelling { Id = 1, KlantNaam = "Peeters", Toestel = "Laptop", Probleem = "Scherm gebarsten", Status = "In behandeling", Kostprijs = 189.50 },
            new Herstelling { Id = 2, KlantNaam = "Janssens", Toestel = "Desktop", Probleem = "Start niet op", Status = "Ontvangen", Kostprijs = 75.00 },
            new Herstelling { Id = 3, KlantNaam = "Maes", Toestel = "Laptop", Probleem = "Batterij laadt niet op", Status = "Klaar", Kostprijs = 129.75 },
            new Herstelling { Id = 4, KlantNaam = "Claes", Toestel = "Printer", Probleem = "Papier loopt vast", Status = "Afgehaald", Kostprijs = 45.25 },
            new Herstelling { Id = 5, KlantNaam = "Wouters", Toestel = "Smartphone", Probleem = "Laadpoort defect", Status = "Klaar", Kostprijs = 59.50 },
            new Herstelling { Id = 6, KlantNaam = "Willems", Toestel = "Desktop", Probleem = "Ventilator maakt lawaai", Status = "In behandeling", Kostprijs = 35.50 }
        );

        modelBuilder.Entity<Technieker>().HasData(
            new Technieker { Id = 1, Naam = "Sven Mertens", Specialisatie = "Laptops" },
            new Technieker { Id = 2, Naam = "Nora Aerts", Specialisatie = "Desktops" },
            new Technieker { Id = 3, Naam = "Bram De Wilde", Specialisatie = "Randapparatuur" },
            new Technieker { Id = 4, Naam = "Lotte Vos", Specialisatie = "Netwerken" }
        );
    }
}
