using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class FietsverhuurContext : DbContext
{
    public FietsverhuurContext(DbContextOptions<FietsverhuurContext> options)
        : base(options) { }

    public DbSet<Fiets> Fietsen { get; set; }
    public DbSet<Verhuring> Verhuringen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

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

        modelBuilder.Entity<Fiets>().HasData(
            new Fiets { Id = 1, Type = "stadsfiets", Framemaat = 54, PrijsPerDag = 12.50, IsBeschikbaar = true },
            new Fiets { Id = 2, Type = "mountainbike", Framemaat = 48, PrijsPerDag = 18.00, IsBeschikbaar = true },
            new Fiets { Id = 3, Type = "e-bike", Framemaat = 56, PrijsPerDag = 25.00, IsBeschikbaar = false },
            new Fiets { Id = 4, Type = "bakfiets", Framemaat = 52, PrijsPerDag = 30.00, IsBeschikbaar = true }
        );
    }
}
