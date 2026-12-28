namespace WebApi.DTOs.Bestellijnen;

public class BestellijnDetailsDto
{
    public int Id { get; set; }
    public string Omschrijving { get; set; } = default!;
    public int Aantal { get; set; }
    public double StukPrijs { get; set; }
    public bool IsActief { get; set; }
    public int BestellingId { get; set; }
    public string Referentie { get; set; } = default!;
    public string Klantnaam { get; set; } = default!;
}
