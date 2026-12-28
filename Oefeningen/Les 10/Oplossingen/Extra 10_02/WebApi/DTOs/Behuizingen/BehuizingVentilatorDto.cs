namespace WebApi.DTOs.Behuizingen;

public class BehuizingVentilatorDto
{
    public int VentilatorId { get; set; }
    public string Merk { get; set; } = default!;
    public int AfmetingInMm { get; set; }
    public double Prijs { get; set; }
    public int AantalPlaatsen { get; set; }
}
