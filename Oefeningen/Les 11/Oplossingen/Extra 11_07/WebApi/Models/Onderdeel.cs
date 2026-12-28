namespace WebApi.Models;

public class Onderdeel : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string? Beschrijving { get; set; }
    public decimal Prijs { get; set; }
    public List<HerstelOnderdeel>? HerstelOnderdelen { get; set; }
}
