using WebApi.Models;

namespace WebApi.Repositories;

public static class Startlijst
{
    public static List<Bestellijn> Maak()
    {
        return new List<Bestellijn>
        {
            new Bestellijn { Id = 1, Omschrijving = "Ryzen 5 7600X", Aantal = 1, StukPrijs = 199.00m, IsActief = true },
            new Bestellijn { Id = 2, Omschrijving = "DDR5 16 GB", Aantal = 2, StukPrijs = 54.90m, IsActief = true },
            new Bestellijn { Id = 3, Omschrijving = "B650 Tomahawk", Aantal = 1, StukPrijs = 219.00m, IsActief = true },
            new Bestellijn { Id = 4, Omschrijving = "Casefan 120 mm", Aantal = 3, StukPrijs = 14.90m, IsActief = true },
            new Bestellijn { Id = 5, Omschrijving = "Thermische pasta", Aantal = 1, StukPrijs = 8.50m, IsActief = false }
        };
    }
}
