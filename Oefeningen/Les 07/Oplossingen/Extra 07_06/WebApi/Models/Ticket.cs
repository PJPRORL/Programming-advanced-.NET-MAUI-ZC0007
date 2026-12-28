namespace WebApi.Models;

public class Ticket : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public int Rij { get; set; }
    public int Stoel { get; set; }
    public double Prijs { get; set; }
    public bool IsGeannuleerd { get; set; }

    public int ConcertId { get; set; }
    public Concert? Concert { get; set; }
}
