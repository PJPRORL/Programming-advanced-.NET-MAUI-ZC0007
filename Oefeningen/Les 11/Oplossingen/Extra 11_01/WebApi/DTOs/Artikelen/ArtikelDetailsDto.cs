namespace WebApi.DTOs.Artikelen;

public class ArtikelDetailsDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Merk { get; set; } = default!;
    public string Soort { get; set; } = default!;
    public double Prijs { get; set; }
    public int AantalOpVoorraad { get; set; }
    public int Garantiejaren { get; set; }
    public int LeverancierId { get; set; }
    public string LeverancierNaam { get; set; } = default!;
    public string LeverancierLand { get; set; } = default!;
}
