using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class KlankkastContext : DbContext
{
    public KlankkastContext(DbContextOptions<KlankkastContext> options)
        : base(options) { }

    public DbSet<Zaal> Zalen { get; set; }
    public DbSet<Concert> Concerten { get; set; }
    public DbSet<Bezoeker> Bezoekers { get; set; }
    public DbSet<Ticket> Tickets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Zaal>(entity =>
        {
            entity.ToTable("Zalen");
            entity.Property(x => x.Naam).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Capaciteit).IsRequired();
        });

        modelBuilder.Entity<Concert>(entity =>
        {
            entity.ToTable("Concerten");
            entity.Property(x => x.Titel).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Artiest).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Datum).IsRequired();
            entity.Property(x => x.TicketPrijs).IsRequired().HasPrecision(8, 2);

            entity.HasOne(x => x.Zaal)
                .WithMany(x => x.Concerten)
                .HasForeignKey(x => x.ZaalId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity<Bezoeker>(entity =>
        {
            entity.ToTable("Bezoekers");
            entity.Property(x => x.Voornaam).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Naam).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("Tickets");
            entity.Property(x => x.Aantal).IsRequired();
            entity.Property(x => x.Korting).IsRequired();

            entity.HasOne(x => x.Concert)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.ConcertId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.HasOne(x => x.Bezoeker)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.BezoekerId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Zaal>().HasData(
            new Zaal { Id = 1, Naam = "Grote Zaal", Capaciteit = 800 },
            new Zaal { Id = 2, Naam = "Club", Capaciteit = 250 },
            new Zaal { Id = 3, Naam = "Kelder", Capaciteit = 120 }
        );

        modelBuilder.Entity<Concert>().HasData(
            new Concert { Id = 1, Titel = "Lichtjaren", Artiest = "Nova Lane", Datum = new DateTime(2026, 10, 17, 20, 0, 0, DateTimeKind.Utc), TicketPrijs = 42.50m, ZaalId = 1 },
            new Concert { Id = 2, Titel = "Mosselfeest", Artiest = "De Mosselband", Datum = new DateTime(2026, 11, 8, 15, 0, 0, DateTimeKind.Utc), TicketPrijs = 18.00m, ZaalId = 2 },
            new Concert { Id = 3, Titel = "Stille Wateren", Artiest = "Kaat Verbist", Datum = new DateTime(2026, 11, 21, 20, 30, 0, DateTimeKind.Utc), TicketPrijs = 25.00m, ZaalId = 3 },
            new Concert { Id = 4, Titel = "Synthwave Live", Artiest = "Pixel Pulse", Datum = new DateTime(2026, 12, 6, 19, 0, 0, DateTimeKind.Utc), TicketPrijs = 35.75m, ZaalId = 1 },
            new Concert { Id = 5, Titel = "Blauwe Uren", Artiest = "Jazzkwartet Blauw", Datum = new DateTime(2027, 1, 15, 20, 0, 0, DateTimeKind.Utc), TicketPrijs = 29.90m, ZaalId = 2 },
            new Concert { Id = 6, Titel = "Nieuwjaarsconcert", Artiest = "Orkest Zonder Naam", Datum = new DateTime(2027, 1, 3, 16, 0, 0, DateTimeKind.Utc), TicketPrijs = 55.00m, ZaalId = 1 }
        );

        modelBuilder.Entity<Bezoeker>().HasData(
            new Bezoeker { Id = 1, Voornaam = "An", Naam = "Peeters", Email = "an.peeters@mail.be" },
            new Bezoeker { Id = 2, Voornaam = "Wout", Naam = "Claes", Email = "wout.claes@mail.be" },
            new Bezoeker { Id = 3, Voornaam = "Sara", Naam = "Jacobs", Email = "sara.jacobs@mail.be" },
            new Bezoeker { Id = 4, Voornaam = "Lars", Naam = "Goossens", Email = "lars.goossens@mail.be" }
        );

        modelBuilder.Entity<Ticket>().HasData(
            new Ticket { Id = 1, ConcertId = 1, BezoekerId = 3, Aantal = 6, Korting = 0.25 },
            new Ticket { Id = 2, ConcertId = 1, BezoekerId = 1, Aantal = 2, Korting = 0 },
            new Ticket { Id = 3, ConcertId = 1, BezoekerId = 2, Aantal = 4, Korting = 0.1 },
            new Ticket { Id = 4, ConcertId = 2, BezoekerId = 2, Aantal = 3, Korting = 0 },
            new Ticket { Id = 5, ConcertId = 3, BezoekerId = 4, Aantal = 1, Korting = 0.5 },
            new Ticket { Id = 6, ConcertId = 4, BezoekerId = 3, Aantal = 1, Korting = 0 },
            new Ticket { Id = 7, ConcertId = 4, BezoekerId = 1, Aantal = 2, Korting = 0.1 },
            new Ticket { Id = 8, ConcertId = 6, BezoekerId = 4, Aantal = 5, Korting = 0.2 }
        );
    }
}
