namespace WebApi.Models;

public class Fiets : IModel
{
    public int Id { get; set; }
    public string Merk { get; set; } = default!;
    public string Type { get; set; } = default!;
    public string Kleur { get; set; } = default!;
    public decimal Prijs { get; set; }
    public int Voorraad { get; set; }
}
