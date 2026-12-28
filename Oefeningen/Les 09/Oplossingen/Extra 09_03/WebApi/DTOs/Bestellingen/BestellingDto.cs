namespace WebApi.DTOs.Bestellingen;

public class BestellingDto
{
    public int Id { get; set; }
    public string Referentie { get; set; } = default!;
    public string Klantnaam { get; set; } = default!;
}
