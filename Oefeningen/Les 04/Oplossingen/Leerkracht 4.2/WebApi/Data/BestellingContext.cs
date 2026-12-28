using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class BestellingContext : DbContext
{
    public BestellingContext(DbContextOptions<BestellingContext> options)
        : base(options) { }

    public DbSet<Bestelling> Bestellingen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bestelling>(entity =>
        {
            entity.ToTable("Bestellingen");
            entity.Property(p => p.Naam).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Gerechten).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Status).IsRequired().HasMaxLength(100);
        });
    }
}
