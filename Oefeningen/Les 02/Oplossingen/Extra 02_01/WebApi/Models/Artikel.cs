namespace WebApi.Models;

public class Artikel
{
    public int Id { get; set; }
    public string Naam { get; set; } = string.Empty;
    public string Merk { get; set; } = string.Empty;
    public string Soort { get; set; } = string.Empty;
    public decimal Prijs { get; set; }
    public int AantalOpVoorraad { get; set; }
}
