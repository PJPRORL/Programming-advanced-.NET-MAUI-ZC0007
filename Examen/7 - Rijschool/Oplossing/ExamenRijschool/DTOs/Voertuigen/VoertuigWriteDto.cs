using System.ComponentModel.DataAnnotations;

namespace ExamenRijschool.DTOs.Voertuigen;

public class VoertuigWriteDto
{
    [Required(ErrorMessage = "Een voertuig moet een merk hebben.")]
    [StringLength(30, ErrorMessage = "Het merk telt hoogstens 30 tekens.")]
    public string Merk { get; set; } = default!;

    [Required(ErrorMessage = "Een voertuig moet een model hebben.")]
    [StringLength(30, ErrorMessage = "Het model telt hoogstens 30 tekens.")]
    public string Model { get; set; } = default!;

    [Required(ErrorMessage = "Een voertuig moet een nummerplaat hebben.")]
    [StringLength(10, ErrorMessage = "De nummerplaat telt hoogstens 10 tekens.")]
    public string Nummerplaat { get; set; } = default!;

    [Required(ErrorMessage = "Een voertuig moet een transmissie hebben.")]
    [StringLength(30, ErrorMessage = "De transmissie telt hoogstens 30 tekens.")]
    public string Transmissie { get; set; } = default!;
}
