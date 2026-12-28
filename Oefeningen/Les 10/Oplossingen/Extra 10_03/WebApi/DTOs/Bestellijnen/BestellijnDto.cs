namespace WebApi.DTOs.Bestellijnen;

public class BestellijnDto
{
    public int Id { get; set; }
    public string Omschrijving { get; set; } = default!;
    public int Aantal { get; set; }
    public double StukPrijs { get; set; }
    public bool IsActief { get; set; }
    public int BestellingId { get; set; }
}
