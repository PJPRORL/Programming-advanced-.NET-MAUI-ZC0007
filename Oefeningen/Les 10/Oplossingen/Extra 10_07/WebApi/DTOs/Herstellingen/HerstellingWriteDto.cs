using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Herstellingen;

public class HerstellingWriteDto
{
    [Required(ErrorMessage = "Een herstelling moet een klantnaam hebben.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "De klantnaam telt 2 tot 60 tekens.")]
    public string KlantNaam { get; set; } = default!;

    [Required(ErrorMessage = "Een herstelling moet een toestel hebben.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Het toestel telt 2 tot 50 tekens.")]
    public string Toestel { get; set; } = default!;

    [Required(ErrorMessage = "Een herstelling moet een probleem hebben.")]
    [StringLength(200, ErrorMessage = "Het probleem telt hoogstens 200 tekens.")]
    public string Probleem { get; set; } = default!;

    [Range(0, 2000, ErrorMessage = "De kostprijs ligt tussen 0 en 2000 euro.")]
    public double Kostprijs { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kies een technieker.")]
    public int TechniekerId { get; set; }
}
