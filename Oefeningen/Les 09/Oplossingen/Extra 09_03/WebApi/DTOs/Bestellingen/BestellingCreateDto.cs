namespace WebApi.DTOs.Bestellingen;

public class BestellingCreateDto
{
    public string Referentie { get; set; } = default!;
    public string Klantnaam { get; set; } = default!;
}
