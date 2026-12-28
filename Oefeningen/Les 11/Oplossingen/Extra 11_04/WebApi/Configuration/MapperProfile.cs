using Mapster;
using WebApi.DTOs.Verblijven;
using WebApi.Models;

namespace WebApi.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // VerblijfNaam en VerblijfCapaciteit vindt Mapster zelf
        config.NewConfig<Verblijf, VerblijfDetailsDto>()
            .Map(dest => dest.AantalDieren, src => src.Dieren!.Count)
            .Map(dest => dest.VrijePlaatsen, src => Math.Max(0, src.Capaciteit - src.Dieren!.Count))
            .Map(dest => dest.Bewoners, src => src.Dieren);
    }
}
