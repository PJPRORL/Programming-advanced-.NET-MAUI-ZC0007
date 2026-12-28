namespace WebApi.Models;

public class Bestelling
{
    public int Id { get; set; }
    public string Referentie { get; set; } = default!;
    public string Klantnaam { get; set; } = default!;
    public List<Bestellijn>? Bestellijnen { get; set; }
}
