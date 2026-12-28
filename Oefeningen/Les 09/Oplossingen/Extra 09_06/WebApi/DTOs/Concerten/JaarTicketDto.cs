namespace WebApi.DTOs.Concerten;

public class JaarTicketDto
{
    public string Titel { get; set; } = default!;
    public string Naam { get; set; } = default!;
    public int Rij { get; set; }
    public int Stoel { get; set; }
    public double Prijs { get; set; }
    public bool IsGeannuleerd { get; set; }
}
