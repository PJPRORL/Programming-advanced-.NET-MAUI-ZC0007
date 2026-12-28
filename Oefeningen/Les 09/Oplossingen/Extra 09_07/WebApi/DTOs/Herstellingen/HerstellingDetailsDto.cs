namespace WebApi.DTOs.Herstellingen;

public class HerstellingDetailsDto
{
    public int Id { get; set; }
    public string KlantNaam { get; set; } = default!;
    public string Toestel { get; set; } = default!;
    public string Probleem { get; set; } = default!;
    public string Status { get; set; } = default!;
    public double Kostprijs { get; set; }
    public int TechniekerId { get; set; }
    public string TechniekerNaam { get; set; } = default!;
    public string TechniekerSpecialisatie { get; set; } = default!;
}
