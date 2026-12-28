using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class ConcertzaalContext : DbContext
{
    public ConcertzaalContext(DbContextOptions<ConcertzaalContext> options)
        : base(options) { }

    public DbSet<Ticket> Tickets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("Tickets");
            entity.Property(t => t.Naam).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Ticket>().HasData(
            new Ticket { Id = 1, Naam = "Sofie Peeters", Rij = 1, Stoel = 5, Prijs = 45.00, IsGeannuleerd = false },
            new Ticket { Id = 2, Naam = "Tom Janssens", Rij = 1, Stoel = 6, Prijs = 45.00, IsGeannuleerd = false },
            new Ticket { Id = 3, Naam = "Lisa Maes", Rij = 3, Stoel = 12, Prijs = 35.00, IsGeannuleerd = false },
            new Ticket { Id = 4, Naam = "Karim El Idrissi", Rij = 3, Stoel = 13, Prijs = 35.00, IsGeannuleerd = true },
            new Ticket { Id = 5, Naam = "Emma Claes", Rij = 7, Stoel = 2, Prijs = 25.00, IsGeannuleerd = false },
            new Ticket { Id = 6, Naam = "Noah Willems", Rij = 7, Stoel = 3, Prijs = 25.00, IsGeannuleerd = false }
        );
    }
}
