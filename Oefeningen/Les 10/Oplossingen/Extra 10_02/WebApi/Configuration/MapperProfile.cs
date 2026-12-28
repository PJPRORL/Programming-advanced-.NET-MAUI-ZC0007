using Mapster;
using WebApi.DTOs.Behuizingen;
using WebApi.DTOs.Ventilatoren;
using WebApi.Models;

namespace WebApi.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // één regel per compatibiliteit, met de gegevens van de behuizing
        config.NewConfig<Compatibiliteit, VentilatorBehuizingDto>()
            .Map(dest => dest.Naam, src => src.Behuizing!.Naam)
            .Map(dest => dest.Formaat, src => src.Behuizing!.Formaat);

        config.NewConfig<Ventilator, VentilatorDetailsDto>()
            .Map(dest => dest.Behuizingen, src => src.Compatibiliteiten);

        // dezelfde compatibiliteit, van de andere kant bekeken
        config.NewConfig<Compatibiliteit, BehuizingVentilatorDto>()
            .Map(dest => dest.Merk, src => src.Ventilator!.Merk)
            .Map(dest => dest.AfmetingInMm, src => src.Ventilator!.AfmetingInMm)
            .Map(dest => dest.Prijs, src => src.Ventilator!.Prijs);

        config.NewConfig<Behuizing, BehuizingDetailsDto>()
            .Map(dest => dest.TotaalPlaatsen, src => src.Compatibiliteiten!.Sum(c => c.AantalPlaatsen))
            .Map(dest => dest.Ventilatoren, src => src.Compatibiliteiten);
    }
}
