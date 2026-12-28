namespace WebApi.DTOs.Tickets;

public class TicketDetailsDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public int Rij { get; set; }
    public int Stoel { get; set; }
    public double Prijs { get; set; }
    public bool IsGeannuleerd { get; set; }
    public int ConcertId { get; set; }
    public string Titel { get; set; } = default!;
    public DateTime Datum { get; set; }
}
