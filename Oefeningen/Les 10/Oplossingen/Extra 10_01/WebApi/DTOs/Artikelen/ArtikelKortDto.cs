namespace WebApi.DTOs.Artikelen;

public class ArtikelKortDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Soort { get; set; } = default!;
    public double Prijs { get; set; }
}
