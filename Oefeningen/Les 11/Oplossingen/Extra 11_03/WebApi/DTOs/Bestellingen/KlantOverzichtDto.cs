namespace WebApi.DTOs.Bestellingen;

public class KlantOverzichtDto
{
    public string Klantnaam { get; set; } = default!;
    public int AantalBestellingen { get; set; }
    public double TotaalActief { get; set; }
    public List<KlantLijnDto> Lijnen { get; set; } = new();
}
