namespace WebApi.DTOs.Behuizingen;

public class BehuizingDetailsDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Formaat { get; set; } = default!;
    public int TotaalPlaatsen { get; set; }
    public List<BehuizingVentilatorDto> Ventilatoren { get; set; } = new();
}
