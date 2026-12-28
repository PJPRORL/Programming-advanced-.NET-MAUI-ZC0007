namespace WebApi.Models;

public class Artikel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Merk { get; set; } = default!;
    public string Soort { get; set; } = default!;
    public decimal Prijs { get; set; }
    public int AantalOpVoorraad { get; set; }
}
