namespace WebApi.Models;

public class Artikel : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Merk { get; set; } = default!;
    public string Soort { get; set; } = default!;
    public double Prijs { get; set; }
    public int AantalOpVoorraad { get; set; }
    public int Garantiejaren { get; set; }

    public int LeverancierId { get; set; }
    public Leverancier? Leverancier { get; set; }
}
