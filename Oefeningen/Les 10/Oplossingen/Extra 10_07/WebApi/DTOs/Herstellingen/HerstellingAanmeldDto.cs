namespace WebApi.DTOs.Herstellingen;

public class HerstellingAanmeldDto
{
    public string KlantNaam { get; set; } = default!;
    public string Toestel { get; set; } = default!;
    public string Probleem { get; set; } = default!;
    public double Kostprijs { get; set; }
}
