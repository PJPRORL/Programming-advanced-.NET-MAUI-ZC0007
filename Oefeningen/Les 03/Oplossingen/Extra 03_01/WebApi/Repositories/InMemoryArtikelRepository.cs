using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryArtikelRepository : IArtikelRepository
{
    private readonly List<Artikel> _artikelen = new List<Artikel>
    {
        new Artikel { Id = 1, Naam = "B650 Tomahawk", Merk = "MSI", Soort = "moederbord", Prijs = 219.00m, AantalOpVoorraad = 12 },
        new Artikel { Id = 2, Naam = "Ryzen 5 7600X", Merk = "AMD", Soort = "processor", Prijs = 199.00m, AantalOpVoorraad = 3 },
        new Artikel { Id = 3, Naam = "Ryzen 7 7800X3D", Merk = "AMD", Soort = "processor", Prijs = 389.00m, AantalOpVoorraad = 5 },
        new Artikel { Id = 4, Naam = "GeForce RTX 4070", Merk = "ASUS", Soort = "videokaart", Prijs = 589.00m, AantalOpVoorraad = 0 },
        new Artikel { Id = 5, Naam = "Radeon RX 7800 XT", Merk = "Sapphire", Soort = "videokaart", Prijs = 499.00m, AantalOpVoorraad = 2 },
        new Artikel { Id = 6, Naam = "NH-D15", Merk = "Noctua", Soort = "koeler", Prijs = 109.00m, AantalOpVoorraad = 7 }
    };

    public List<Artikel> GetAll()
    {
        return _artikelen;
    }

    public Artikel? GetById(int id)
    {
        return _artikelen.FirstOrDefault(a => a.Id == id);
    }

    public List<Artikel> GetBySoort(string soort)
    {
        return _artikelen
            .Where(a => a.Soort.Equals(soort, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Artikel> GetVoorradig()
    {
        return _artikelen.Where(a => a.AantalOpVoorraad > 0).ToList();
    }

    public List<Artikel> GetByMerk(string merk)
    {
        return _artikelen
            .Where(a => a.Merk.Equals(merk, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
