namespace WebApi.DTOs.Bestellijnen;

public class BestellijnCreateDto
{
    public string Omschrijving { get; set; } = default!;
    public int Aantal { get; set; }
    public double StukPrijs { get; set; }
    public int BestellingId { get; set; }
}
