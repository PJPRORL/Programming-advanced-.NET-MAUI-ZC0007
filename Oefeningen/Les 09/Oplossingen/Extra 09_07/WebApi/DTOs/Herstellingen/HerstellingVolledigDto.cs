using WebApi.DTOs.HerstelOnderdelen;

namespace WebApi.DTOs.Herstellingen;

public class HerstellingVolledigDto
{
    public string KlantNaam { get; set; } = default!;
    public string Toestel { get; set; } = default!;
    public string Probleem { get; set; } = default!;
    public string Status { get; set; } = default!;
    public double Kostprijs { get; set; }
    public int TechniekerId { get; set; }
    public List<HerstelOnderdeelWriteDto>? HerstelOnderdelen { get; set; }
}
