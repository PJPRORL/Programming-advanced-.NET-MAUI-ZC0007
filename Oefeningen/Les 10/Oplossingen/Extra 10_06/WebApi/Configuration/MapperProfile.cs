using Mapster;
using WebApi.DTOs.Concerten;
using WebApi.DTOs.Tickets;
using WebApi.Models;

namespace WebApi.Configuration;

public class MapperProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Ticket, TicketDetailsDto>()
            .Map(dest => dest.Titel, src => src.Concert!.Titel)
            .Map(dest => dest.Datum, src => src.Concert!.Datum);

        config.NewConfig<Ticket, JaarTicketDto>()
            .Map(dest => dest.Titel, src => src.Concert!.Titel);

        config.NewConfig<Concert, ConcertDetailsDto>()
            .Map(dest => dest.Opbrengst, src => Opbrengst(src.Tickets!));
    }

    // de som van de geldige tickets. public, want ook het jaaroverzicht heeft ze nodig
    public static double Opbrengst(IEnumerable<Ticket> tickets)
    {
        return Math.Round(tickets.Where(t => !t.IsGeannuleerd).Sum(t => t.Prijs), 2);
    }
}
