namespace WebApi.Models;

public class Bestelling
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public int Tafelnummer { get; set; }
    public string Gerechten { get; set; } = default!;
    public string Status { get; set; } = default!;
}
