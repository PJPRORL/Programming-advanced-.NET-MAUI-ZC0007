using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class ConcertzaalContext : DbContext
{
    public ConcertzaalContext(DbContextOptions<ConcertzaalContext> options)
        : base(options) { }

    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Concert> Concerten { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("Tickets");
            entity.Property(t => t.Naam).IsRequired().HasMaxLength(100);

            entity.HasOne(x => x.Concert)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.ConcertId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity<Concert>(entity =>
        {
            entity.ToTable("Concerten");
            entity.Property(c => c.Titel).IsRequired().HasMaxLength(100);
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Concert>().HasData(
            new Concert { Id = 1, Titel = "Jazz in de Notenbalk", Datum = new DateTime(2026, 11, 14, 20, 0, 0, DateTimeKind.Utc) },
            new Concert { Id = 2, Titel = "Strijkkwartet Aurora", Datum = new DateTime(2026, 11, 21, 20, 0, 0, DateTimeKind.Utc) },
            new Concert { Id = 3, Titel = "Nieuwjaarsconcert", Datum = new DateTime(2027, 1, 2, 15, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Ticket>().HasData(
            new Ticket { Id = 1, Naam = "Sofie Peeters", Rij = 1, Stoel = 5, Prijs = 45.00, IsGeannuleerd = false, ConcertId = 1 },
            new Ticket { Id = 2, Naam = "Tom Janssens", Rij = 1, Stoel = 6, Prijs = 45.00, IsGeannuleerd = false, ConcertId = 1 },
            new Ticket { Id = 3, Naam = "Lisa Maes", Rij = 3, Stoel = 12, Prijs = 35.00, IsGeannuleerd = false, ConcertId = 1 },
            new Ticket { Id = 4, Naam = "Karim El Idrissi", Rij = 3, Stoel = 13, Prijs = 35.00, IsGeannuleerd = true, ConcertId = 1 },
            new Ticket { Id = 5, Naam = "Emma Claes", Rij = 7, Stoel = 2, Prijs = 25.00, IsGeannuleerd = false, ConcertId = 2 },
            new Ticket { Id = 6, Naam = "Noah Willems", Rij = 7, Stoel = 3, Prijs = 25.00, IsGeannuleerd = false, ConcertId = 2 }
        );
    }
}
