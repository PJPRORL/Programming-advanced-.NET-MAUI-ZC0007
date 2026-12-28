namespace WebApi.DTOs.Reserveringen;

public class ReserveringDto
{
    public int Id { get; set; }
    public int ApparaatId { get; set; }
    public string ApparaatNaam { get; set; } = default!;
    public decimal Dagprijs { get; set; }
    public string Klantnaam { get; set; } = default!;
    public int AantalDagen { get; set; }
    public decimal TotaalPrijs { get; set; }
}
