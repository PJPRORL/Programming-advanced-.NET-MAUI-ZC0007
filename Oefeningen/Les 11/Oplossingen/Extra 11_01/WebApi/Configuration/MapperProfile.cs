using Mapster;
using WebApi.DTOs.Leveranciers;
using WebApi.Models;

namespace WebApi.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // LeverancierNaam en LeverancierLand vindt Mapster zelf: Leverancier.Naam en Leverancier.Land
        config.NewConfig<Leverancier, LeverancierDetailsDto>()
            .Map(dest => dest.AantalArtikelen, src => src.Artikelen!.Count)
            .Map(dest => dest.TotaleVoorraad, src => src.Artikelen!.Sum(a => a.AantalOpVoorraad))
            .Map(dest => dest.Assortiment, src => src.Artikelen);
    }
}
