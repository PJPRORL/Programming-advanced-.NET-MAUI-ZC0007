using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Fietsen;

public class FietsWriteDto
{
    [Required(ErrorMessage = "Een fiets moet een type hebben.")]
    [StringLength(30, ErrorMessage = "Het type mag hoogstens 30 tekens lang zijn.")]
    public string Type { get; set; } = default!;

    [Range(44, 62, ErrorMessage = "De framemaat moet tussen 44 en 62 liggen.")]
    public int Framemaat { get; set; }

    [Range(0.01, 100, ErrorMessage = "De prijs per dag moet groter zijn dan 0.")]
    public double PrijsPerDag { get; set; }
}
