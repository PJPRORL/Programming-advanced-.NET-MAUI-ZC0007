using WebApi.DTOs.Bestellijnen;

namespace WebApi.DTOs.Bestellingen;

public class BestellingDetailsDto
{
    public int Id { get; set; }
    public string Referentie { get; set; } = default!;
    public string Klantnaam { get; set; } = default!;
    public double TotaalActief { get; set; }
    public List<BestellijnKortDto> Lijnen { get; set; } = new();
}
