namespace WebApi.DTOs.Ventilatoren;

public class VentilatorBehuizingDto
{
    public int BehuizingId { get; set; }
    public string Naam { get; set; } = default!;
    public string Formaat { get; set; } = default!;
    public int AantalPlaatsen { get; set; }
}
