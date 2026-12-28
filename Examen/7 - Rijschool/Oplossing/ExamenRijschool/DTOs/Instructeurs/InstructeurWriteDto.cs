using System.ComponentModel.DataAnnotations;

namespace ExamenRijschool.DTOs.Instructeurs;

public class InstructeurWriteDto
{
    [Required(ErrorMessage = "Een instructeur moet een naam hebben.")]
    [StringLength(50, ErrorMessage = "De naam telt hoogstens 50 tekens.")]
    public string Naam { get; set; } = default!;

    [Required(ErrorMessage = "Een instructeur moet een voornaam hebben.")]
    [StringLength(50, ErrorMessage = "De voornaam telt hoogstens 50 tekens.")]
    public string Voornaam { get; set; } = default!;

    [Required(ErrorMessage = "Een instructeur moet een e-mailadres hebben.")]
    [StringLength(100, ErrorMessage = "Het e-mailadres telt hoogstens 100 tekens.")]
    [EmailAddress(ErrorMessage = "Dat is geen geldig e-mailadres.")]
    public string Email { get; set; } = default!;

    [Range(15, 100, ErrorMessage = "Het uurloon ligt tussen 15 en 100 euro.")]
    public decimal Uurloon { get; set; }
}
