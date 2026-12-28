using Mapster;
using WebApi.DTOs.HerstelOnderdelen;
using WebApi.DTOs.Herstellingen;
using WebApi.DTOs.Techniekers;
using WebApi.Models;

namespace WebApi.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // OnderdeelNaam, TechniekerNaam en TechniekerSpecialisatie vindt Mapster zelf
        config.NewConfig<HerstelOnderdeel, HerstelOnderdeelDto>()
            .Map(dest => dest.TotaalPrijs, src => src.Onderdeel!.Prijs * (decimal)src.Aantal);

        config.NewConfig<Herstelling, HerstellingOverzichtDto>()
            .Map(dest => dest.OnderdelenPrijs, src => OnderdelenPrijs(src))
            .Map(dest => dest.TeBetalen, src => (decimal)src.Kostprijs + OnderdelenPrijs(src))
            .Map(dest => dest.Onderdelen, src => src.HerstelOnderdelen!.OrderBy(o => o.OnderdeelId));

        config.NewConfig<Technieker, WerkbonDto>()
            .Map(dest => dest.AantalOpen, src => src.Herstellingen!.Count(h => h.Status != "Klaar" && h.Status != "Afgehaald"))
            .Map(dest => dest.Herstellingen, src => src.Herstellingen!.OrderBy(h => h.Id));
    }

    // Prijs is een decimal en Aantal een double: zet het aantal om
    private static decimal OnderdelenPrijs(Herstelling herstelling)
    {
        return herstelling.HerstelOnderdelen!.Sum(o => o.Onderdeel!.Prijs * (decimal)o.Aantal);
    }
}
