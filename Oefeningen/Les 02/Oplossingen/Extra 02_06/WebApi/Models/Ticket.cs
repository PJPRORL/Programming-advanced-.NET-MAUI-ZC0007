namespace WebApi.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Naam { get; set; } = string.Empty;
    public int Rij { get; set; }
    public int Stoel { get; set; }
    public decimal Prijs { get; set; }
    public bool IsGeannuleerd { get; set; }
}
