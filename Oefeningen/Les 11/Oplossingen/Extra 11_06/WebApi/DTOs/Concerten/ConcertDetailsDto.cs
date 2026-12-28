using WebApi.DTOs.Tickets;

namespace WebApi.DTOs.Concerten;

public class ConcertDetailsDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = default!;
    public DateTime Datum { get; set; }
    public double Opbrengst { get; set; }
    public List<TicketKortDto> Tickets { get; set; } = new();
}
