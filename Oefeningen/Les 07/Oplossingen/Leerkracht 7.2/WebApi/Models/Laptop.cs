namespace WebApi.Models;

public class Laptop : IModel
{
    public int Id { get; set; }
    public string Merk { get; set; } = default!;
    public string Processor { get; set; } = default!;
    public int RamInGB { get; set; }
    public decimal Prijs { get; set; }
    public string GPU { get; set; } = default!;
}
