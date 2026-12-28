using WebApi.DTOs.HerstelOnderdelen;

namespace WebApi.DTOs.Herstellingen;

public class HerstellingOverzichtDto
{
    public int Id { get; set; }
    public string KlantNaam { get; set; } = default!;
    public string Toestel { get; set; } = default!;
    public string Status { get; set; } = default!;
    public double Kostprijs { get; set; }
    public string TechniekerNaam { get; set; } = default!;
    public decimal OnderdelenPrijs { get; set; }
    public decimal TeBetalen { get; set; }
    public List<HerstelOnderdeelDto> Onderdelen { get; set; } = new();
}
