namespace WebApi.DTOs.Reservaties;

public class ReservatieOverzichtDto
{
    public int Id { get; set; }
    public string KlantNaam { get; set; } = default!;
    public decimal TotaalPrijs { get; set; }
    public List<ReservatieregelDto> Regels { get; set; } = new();
}
