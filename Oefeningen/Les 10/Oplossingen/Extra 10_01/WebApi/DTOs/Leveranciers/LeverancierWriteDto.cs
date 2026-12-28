using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Leveranciers;

public class LeverancierWriteDto
{
    [Required(ErrorMessage = "Een leverancier moet een naam hebben.")]
    [StringLength(50, ErrorMessage = "De naam van een leverancier telt hoogstens 50 tekens.")]
    public string Naam { get; set; } = default!;

    [Required(ErrorMessage = "Een leverancier moet een land hebben.")]
    [StringLength(30, ErrorMessage = "Het land telt hoogstens 30 tekens.")]
    public string Land { get; set; } = default!;

    public DateTime PartnerSinds { get; set; }
}
