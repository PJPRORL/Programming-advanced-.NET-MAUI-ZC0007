namespace WebApi.Models;

public class Ventilator
{
    public int Id { get; set; }
    public string Merk { get; set; } = default!;
    public int AfmetingInMm { get; set; }
    public string Verlichting { get; set; } = default!;
    public decimal Prijs { get; set; }
}
