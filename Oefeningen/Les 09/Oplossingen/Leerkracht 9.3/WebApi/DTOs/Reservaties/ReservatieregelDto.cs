namespace WebApi.DTOs.Reservaties;

public class ReservatieregelDto
{
    public string MateriaalNaam { get; set; } = default!;
    public int Aantal { get; set; }
    public decimal Dagprijs { get; set; }
    public decimal RegelTotaal { get; set; }
}
