using WebApi.Models;

namespace WebApi.Repositories;

public static class Startlijst
{
    public static List<Ticket> Maak()
    {
        return new List<Ticket>
        {
            new Ticket { Id = 1, Naam = "Anna Peeters", Rij = 1, Stoel = 4, Prijs = 45.00m, IsGeannuleerd = false },
            new Ticket { Id = 2, Naam = "Bram Claes", Rij = 1, Stoel = 5, Prijs = 45.00m, IsGeannuleerd = false },
            new Ticket { Id = 3, Naam = "Chloé Maes", Rij = 2, Stoel = 5, Prijs = 38.00m, IsGeannuleerd = false },
            new Ticket { Id = 4, Naam = "Daan Wouters", Rij = 3, Stoel = 1, Prijs = 32.00m, IsGeannuleerd = true },
            new Ticket { Id = 5, Naam = "Eva Jacobs", Rij = 4, Stoel = 8, Prijs = 32.00m, IsGeannuleerd = false }
        };
    }
}
