using Microsoft.EntityFrameworkCore;
using ExamenRijschool.Models;

namespace ExamenRijschool.Data;

public class RijschoolContext : DbContext
{
    public RijschoolContext(DbContextOptions<RijschoolContext> options)
        : base(options) { }

    public DbSet<Instructeur> Instructeurs { get; set; }
    public DbSet<Leerling> Leerlingen { get; set; }
    public DbSet<Voertuig> Voertuigen { get; set; }
    public DbSet<InstructeurVoertuig> InstructeurVoertuigen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        GenerateTables(modelBuilder);
        SeedData(modelBuilder);
    }

    private void GenerateTables(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Instructeur>(entity =>
        {
            entity.ToTable("Instructeurs");
            entity.Property(x => x.Naam).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Voornaam).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Uurloon).IsRequired().HasPrecision(6, 2);
        });

        modelBuilder.Entity<Leerling>(entity =>
        {
            entity.ToTable("Leerlingen");
            entity.Property(x => x.Naam).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Voornaam).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(100);

            entity.HasOne(x => x.Instructeur)
                .WithMany(x => x.Leerlingen)
                .HasForeignKey(x => x.InstructeurId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });

        modelBuilder.Entity<Voertuig>(entity =>
        {
            entity.ToTable("Voertuigen");
            entity.Property(x => x.Merk).IsRequired().HasMaxLength(30);
            entity.Property(x => x.Model).IsRequired().HasMaxLength(30);
            entity.Property(x => x.Nummerplaat).IsRequired().HasMaxLength(10);
            entity.Property(x => x.Transmissie).IsRequired().HasMaxLength(30);
        });

        modelBuilder.Entity<InstructeurVoertuig>(entity =>
        {
            entity.ToTable("InstructeurVoertuigen");

            entity.HasOne(x => x.Instructeur)
                .WithMany(x => x.InstructeurVoertuigen)
                .HasForeignKey(x => x.InstructeurId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            entity.HasOne(x => x.Voertuig)
                .WithMany(x => x.InstructeurVoertuigen)
                .HasForeignKey(x => x.VoertuigId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
        });
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Instructeur>().HasData(
            new Instructeur { Id = 1, Naam = "Claes", Voornaam = "Marc", Email = "marc.claes@rijschool.be", Uurloon = 32.50m },
            new Instructeur { Id = 2, Naam = "Vermeulen", Voornaam = "Ann", Email = "ann.vermeulen@rijschool.be", Uurloon = 29.75m },
            new Instructeur { Id = 3, Naam = "Desmet", Voornaam = "Pieter", Email = "pieter.desmet@rijschool.be", Uurloon = 27.00m },
            new Instructeur { Id = 4, Naam = "Lambrecht", Voornaam = "Nele", Email = "nele.lambrecht@rijschool.be", Uurloon = 25.50m }
        );

        modelBuilder.Entity<Leerling>().HasData(
            new Leerling { Id = 1, Naam = "Peeters", Voornaam = "Lotte", Email = "lotte.peeters@mail.com", Geboortedatum = new DateTime(2007, 3, 12, 0, 0, 0, DateTimeKind.Utc), InstructeurId = 1 },
            new Leerling { Id = 2, Naam = "Janssens", Voornaam = "Arne", Email = "arne.janssens@mail.com", Geboortedatum = new DateTime(2006, 11, 2, 0, 0, 0, DateTimeKind.Utc), InstructeurId = 1 },
            new Leerling { Id = 3, Naam = "Maes", Voornaam = "Emma", Email = "emma.maes@mail.com", Geboortedatum = new DateTime(2007, 7, 25, 0, 0, 0, DateTimeKind.Utc), InstructeurId = 2 },
            new Leerling { Id = 4, Naam = "Peeters", Voornaam = "Jonas", Email = "jonas.peeters@mail.com", Geboortedatum = new DateTime(2005, 1, 30, 0, 0, 0, DateTimeKind.Utc), InstructeurId = 2 },
            new Leerling { Id = 5, Naam = "Wouters", Voornaam = "Fien", Email = "fien.wouters@mail.com", Geboortedatum = new DateTime(2007, 9, 9, 0, 0, 0, DateTimeKind.Utc), InstructeurId = 1 },
            new Leerling { Id = 6, Naam = "Hermans", Voornaam = "Milan", Email = "milan.hermans@mail.com", Geboortedatum = new DateTime(2006, 5, 17, 0, 0, 0, DateTimeKind.Utc), InstructeurId = 3 }
        );

        modelBuilder.Entity<Voertuig>().HasData(
            new Voertuig { Id = 1, Merk = "Volkswagen", Model = "Polo", Nummerplaat = "1-ABC-123", Transmissie = "Manueel" },
            new Voertuig { Id = 2, Merk = "Toyota", Model = "Yaris", Nummerplaat = "1-DEF-456", Transmissie = "Automaat" },
            new Voertuig { Id = 3, Merk = "Peugeot", Model = "208", Nummerplaat = "1-GHI-789", Transmissie = "Manueel" },
            new Voertuig { Id = 4, Merk = "Renault", Model = "Clio", Nummerplaat = "1-JKL-012", Transmissie = "Automaat" }
        );

        modelBuilder.Entity<InstructeurVoertuig>().HasData(
            new InstructeurVoertuig { Id = 1, InstructeurId = 1, VoertuigId = 1 },
            new InstructeurVoertuig { Id = 2, InstructeurId = 1, VoertuigId = 2 },
            new InstructeurVoertuig { Id = 3, InstructeurId = 2, VoertuigId = 2 },
            new InstructeurVoertuig { Id = 4, InstructeurId = 2, VoertuigId = 3 },
            new InstructeurVoertuig { Id = 5, InstructeurId = 3, VoertuigId = 1 },
            new InstructeurVoertuig { Id = 6, InstructeurId = 3, VoertuigId = 3 }
        );
    }
}
