using Mapster;
using ExamenRijschool.DTOs.Instructeurs;
using ExamenRijschool.Models;

namespace ExamenRijschool.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // InstructeurNaam vindt Mapster zelf: Instructeur.Naam
        config.NewConfig<Instructeur, InstructeurDetailsDto>()
            .Map(dest => dest.AantalLeerlingen, src => src.Leerlingen!.Count)
            .Map(dest => dest.Voertuigen, src => src.InstructeurVoertuigen!.Select(iv => iv.Voertuig));
    }
}
