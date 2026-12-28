namespace WebApi.DTOs.Ventilatoren;

public class VentilatorDetailsDto
{
    public int Id { get; set; }
    public string Merk { get; set; } = default!;
    public int AfmetingInMm { get; set; }
    public string Verlichting { get; set; } = default!;
    public double Prijs { get; set; }
    public List<VentilatorBehuizingDto> Behuizingen { get; set; } = new();
}
