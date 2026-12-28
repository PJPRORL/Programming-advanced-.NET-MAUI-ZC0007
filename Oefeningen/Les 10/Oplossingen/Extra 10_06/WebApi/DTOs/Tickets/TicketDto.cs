namespace WebApi.DTOs.Tickets;

public class TicketDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public int Rij { get; set; }
    public int Stoel { get; set; }
    public double Prijs { get; set; }
    public bool IsGeannuleerd { get; set; }
    public int ConcertId { get; set; }
}
