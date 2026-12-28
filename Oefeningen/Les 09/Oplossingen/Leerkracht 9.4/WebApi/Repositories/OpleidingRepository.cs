using WebApi.Models;

namespace WebApi.Repositories;

public class OpleidingRepository : IOpleidingRepository
{
    private readonly List<Cursus> _cursussen;
    private readonly List<Deelnemer> _deelnemers;
    private int _volgendeId = 1;

    public OpleidingRepository()
    {
        _cursussen = new List<Cursus>
        {
            new Cursus { Id = 1, Titel = "EHBO voor beginners", Prijs = 35.00m, InternCommentaar = "Lesgever nog te betalen" },
            new Cursus { Id = 2, Titel = "Fotografie", Prijs = 120.50m, InternCommentaar = "Lokaal te klein" },
            new Cursus { Id = 3, Titel = "Spaans niveau 1", Prijs = 89.99m, InternCommentaar = "Minstens 6 cursisten" }
        };

        _deelnemers = new List<Deelnemer>
        {
            new Deelnemer { Id = 1, Naam = "Sofie Peeters", Email = "sofie@example.be" },
            new Deelnemer { Id = 2, Naam = "Tom Janssens", Email = "tom@example.be" },
            new Deelnemer { Id = 3, Naam = "Lisa Maes", Email = "lisa@example.be" }
        };

        // Sofie volgt twee cursussen, en cursus 1 heeft twee deelnemers
        SchrijfIn(_deelnemers[0], _cursussen[0], 1);
        SchrijfIn(_deelnemers[0], _cursussen[1], 2);
        SchrijfIn(_deelnemers[1], _cursussen[0], 1);
    }

    public List<Cursus> GetCursussen()
    {
        return _cursussen;
    }

    public Cursus? GetCursusById(int id)
    {
        return _cursussen.FirstOrDefault(c => c.Id == id);
    }

    public Deelnemer? GetDeelnemerById(int id)
    {
        return _deelnemers.FirstOrDefault(d => d.Id == id);
    }

    public Inschrijving SchrijfIn(Deelnemer deelnemer, Cursus cursus, int aantalPlaatsen)
    {
        Inschrijving inschrijving = new Inschrijving
        {
            Id = _volgendeId++,
            DeelnemerId = deelnemer.Id,
            CursusId = cursus.Id,
            Cursus = cursus,
            AantalPlaatsen = aantalPlaatsen
        };

        deelnemer.Inschrijvingen.Add(inschrijving);

        return inschrijving;
    }
}
