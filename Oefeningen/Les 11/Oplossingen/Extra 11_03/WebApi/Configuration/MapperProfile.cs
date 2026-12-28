using Mapster;
using WebApi.DTOs.Bestellijnen;
using WebApi.DTOs.Bestellingen;
using WebApi.Models;

namespace WebApi.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Bestellijn, BestellijnDetailsDto>()
            .Map(dest => dest.Referentie, src => src.Bestelling!.Referentie)
            .Map(dest => dest.Klantnaam, src => src.Bestelling!.Klantnaam);

        config.NewConfig<Bestellijn, KlantLijnDto>()
            .Map(dest => dest.Referentie, src => src.Bestelling!.Referentie);

        config.NewConfig<Bestelling, BestellingDetailsDto>()
            .Map(dest => dest.TotaalActief, src => Totaal(src.Bestellijnen!))
            .Map(dest => dest.Lijnen, src => src.Bestellijnen);
    }

    // de som van de actieve lijnen. public, want ook het klantoverzicht heeft ze nodig
    public static double Totaal(IEnumerable<Bestellijn> lijnen)
    {
        return Math.Round(lijnen.Where(b => b.IsActief).Sum(b => b.Aantal * b.StukPrijs), 2);
    }
}
