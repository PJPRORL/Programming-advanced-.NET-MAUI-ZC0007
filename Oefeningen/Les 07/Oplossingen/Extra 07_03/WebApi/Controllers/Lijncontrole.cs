using WebApi.Models;

namespace WebApi.Controllers;

// de controles op de lijn zelf: twee controllers hebben ze nodig
public static class Lijncontrole
{
    public static string? Controleer(Bestellijn lijn)
    {
        if (string.IsNullOrWhiteSpace(lijn.Omschrijving))
        {
            return "Een bestellijn moet een omschrijving hebben.";
        }

        if (lijn.Omschrijving.Length > 200)
        {
            return "De omschrijving mag hoogstens 200 tekens lang zijn.";
        }

        if (lijn.Aantal < 1)
        {
            return "Het aantal moet minstens 1 zijn.";
        }

        if (lijn.StukPrijs <= 0)
        {
            return "De stukprijs moet groter zijn dan 0.";
        }

        return null;
    }
}
