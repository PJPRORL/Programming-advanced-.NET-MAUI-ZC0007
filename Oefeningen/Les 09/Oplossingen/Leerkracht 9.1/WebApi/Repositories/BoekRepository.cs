using WebApi.Models;

namespace WebApi.Repositories;

public class BoekRepository : IBoekRepository
{
    private readonly List<Boek> _boeken = new List<Boek>
    {
        new Boek { Id = 1, Titel = "De ontdekking van de hemel", Auteur = "Harry Mulisch", Isbn = "9789023494508", InterneNotitie = "Rug beschadigd", VoorraadLocatie = "Rek A3" },
        new Boek { Id = 2, Titel = "Het verdriet van België", Auteur = "Hugo Claus", Isbn = "9789023414711", InterneNotitie = "Tweede exemplaar bestellen", VoorraadLocatie = "Rek B1" },
        new Boek { Id = 3, Titel = "Max Havelaar", Auteur = "Multatuli", Isbn = "9789025363314", InterneNotitie = "Enkel in de leeszaal", VoorraadLocatie = "Kluis" }
    };

    public List<Boek> GetAll()
    {
        return _boeken;
    }

    public Boek? GetById(int id)
    {
        return _boeken.FirstOrDefault(b => b.Id == id);
    }
}
