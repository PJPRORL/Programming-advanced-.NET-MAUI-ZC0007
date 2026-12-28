using Mapster;
using WebApi.DTOs.Reservaties;
using WebApi.Models;

namespace WebApi.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Reservatieregel, ReservatieregelDto>()
            .Map(dest => dest.RegelTotaal, src => src.Aantal * src.Dagprijs);

        config.NewConfig<Reservatie, ReservatieOverzichtDto>()
            .Map(dest => dest.KlantNaam, src => src.Klant.Voornaam + " " + src.Klant.Familienaam)
            .Map(dest => dest.TotaalPrijs, src => src.Regels.Sum(r => r.Aantal * r.Dagprijs));
    }
}
