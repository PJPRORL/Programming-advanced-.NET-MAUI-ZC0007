namespace WebApi.Models;

public class Ventilator
{
    public int Id { get; set; }
    public string Merk { get; set; } = string.Empty;
    public int AfmetingInMm { get; set; }
    public string Verlichting { get; set; } = string.Empty;
    public decimal Prijs { get; set; }
}
