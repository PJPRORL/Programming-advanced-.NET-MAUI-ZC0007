namespace WebApi.DTOs.Bestellijnen;

public class BestellijnUpdateDto
{
    public string Omschrijving { get; set; } = default!;
    public int Aantal { get; set; }
    public double StukPrijs { get; set; }
}
