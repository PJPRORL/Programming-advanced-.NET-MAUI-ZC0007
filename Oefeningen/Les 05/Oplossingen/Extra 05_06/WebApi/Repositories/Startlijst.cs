using WebApi.Models;

namespace WebApi.Repositories;

public static class Startlijst
{
    public static List<Ticket> Maak()
    {
        return new List<Ticket>
        {
            new Ticket { Id = 1, Naam = "Sofie Peeters", Rij = 1, Stoel = 5, Prijs = 45.00, IsGeannuleerd = false },
            new Ticket { Id = 2, Naam = "Tom Janssens", Rij = 1, Stoel = 6, Prijs = 45.00, IsGeannuleerd = false },
            new Ticket { Id = 3, Naam = "Lisa Maes", Rij = 3, Stoel = 12, Prijs = 35.00, IsGeannuleerd = false },
            new Ticket { Id = 4, Naam = "Karim El Idrissi", Rij = 3, Stoel = 13, Prijs = 35.00, IsGeannuleerd = true },
            new Ticket { Id = 5, Naam = "Emma Claes", Rij = 7, Stoel = 2, Prijs = 25.00, IsGeannuleerd = false },
            new Ticket { Id = 6, Naam = "Noah Willems", Rij = 7, Stoel = 3, Prijs = 25.00, IsGeannuleerd = false }
        };
    }
}
