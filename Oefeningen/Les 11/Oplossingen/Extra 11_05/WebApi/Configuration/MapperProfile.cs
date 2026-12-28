using Mapster;
using WebApi.DTOs.Accessoires;
using WebApi.DTOs.Fietsen;
using WebApi.Models;

namespace WebApi.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<FietsAccessoire, FietsUitrustingDto>()
            .Map(dest => dest.Naam, src => src.Accessoire!.Naam);

        config.NewConfig<Fiets, FietsDetailsDto>()
            .Map(dest => dest.AantalStuks, src => src.FietsAccessoires!.Sum(fa => fa.Aantal))
            .Map(dest => dest.Uitrusting, src => src.FietsAccessoires);

        // dezelfde koppeling, van de andere kant bekeken
        config.NewConfig<FietsAccessoire, AccessoireFietsDto>()
            .Map(dest => dest.Type, src => src.Fiets!.Type)
            .Map(dest => dest.Framemaat, src => src.Fiets!.Framemaat);

        config.NewConfig<Accessoire, AccessoireDetailsDto>()
            .Map(dest => dest.Fietsen, src => src.FietsAccessoires);
    }
}
