using Mapster;
using WebApi.DTOs.Inschrijvingen;
using WebApi.Models;

namespace WebApi.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // CursusTitel vindt Mapster zelf: Cursus.Titel
        config.NewConfig<Inschrijving, InschrijvingDto>()
            .Map(dest => dest.TotaalPrijs, src => src.AantalPlaatsen * src.Cursus.Prijs);
    }
}
