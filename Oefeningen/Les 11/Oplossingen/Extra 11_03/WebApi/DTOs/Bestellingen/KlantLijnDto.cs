namespace WebApi.DTOs.Bestellingen;

public class KlantLijnDto
{
    public string Referentie { get; set; } = default!;
    public string Omschrijving { get; set; } = default!;
    public int Aantal { get; set; }
    public double StukPrijs { get; set; }
    public bool IsActief { get; set; }
}
