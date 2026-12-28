namespace WebApi.DTOs.Ventilatoren;

public class VentilatorDto
{
    public int Id { get; set; }
    public string Merk { get; set; } = default!;
    public int AfmetingInMm { get; set; }
    public string Verlichting { get; set; } = default!;
    public double Prijs { get; set; }
}
