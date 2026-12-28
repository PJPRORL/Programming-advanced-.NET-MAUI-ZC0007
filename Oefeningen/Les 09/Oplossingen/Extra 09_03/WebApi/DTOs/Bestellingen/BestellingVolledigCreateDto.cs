using WebApi.DTOs.Bestellijnen;

namespace WebApi.DTOs.Bestellingen;

public class BestellingVolledigCreateDto
{
    public string Referentie { get; set; } = default!;
    public string Klantnaam { get; set; } = default!;
    public List<BestellijnUpdateDto>? Bestellijnen { get; set; }
}
