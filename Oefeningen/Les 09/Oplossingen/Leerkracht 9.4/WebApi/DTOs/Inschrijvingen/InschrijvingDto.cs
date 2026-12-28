namespace WebApi.DTOs.Inschrijvingen;

public class InschrijvingDto
{
    public int CursusId { get; set; }
    public string CursusTitel { get; set; } = default!;
    public int AantalPlaatsen { get; set; }
    public decimal TotaalPrijs { get; set; }
}
