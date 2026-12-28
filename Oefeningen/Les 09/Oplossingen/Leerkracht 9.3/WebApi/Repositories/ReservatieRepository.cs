using WebApi.Models;

namespace WebApi.Repositories;

public class ReservatieRepository : IReservatieRepository
{
    private readonly List<Reservatie> _reservaties = MaakReservaties();

    public Reservatie? GetById(int id)
    {
        return _reservaties.FirstOrDefault(r => r.Id == id);
    }

    private static List<Reservatie> MaakReservaties()
    {
        Klant an = new Klant { Id = 1, Voornaam = "An", Familienaam = "Vermeulen" };
        Klant bram = new Klant { Id = 2, Voornaam = "Bram", Familienaam = "De Wilde" };

        return new List<Reservatie>
        {
            new Reservatie
            {
                Id = 1, KlantId = an.Id, Klant = an,
                Regels = new List<Reservatieregel>
                {
                    new Reservatieregel { Id = 1, ReservatieId = 1, MateriaalNaam = "Partytent", Aantal = 2, Dagprijs = 45.50m },
                    new Reservatieregel { Id = 2, ReservatieId = 1, MateriaalNaam = "Klapstoel", Aantal = 30, Dagprijs = 0.75m }
                }
            },
            new Reservatie
            {
                Id = 2, KlantId = bram.Id, Klant = bram,
                Regels = new List<Reservatieregel>
                {
                    new Reservatieregel { Id = 3, ReservatieId = 2, MateriaalNaam = "Betonmolen", Aantal = 1, Dagprijs = 32.00m }
                }
            },
            // een reservatie zonder regels
            new Reservatie { Id = 3, KlantId = an.Id, Klant = an }
        };
    }
}
