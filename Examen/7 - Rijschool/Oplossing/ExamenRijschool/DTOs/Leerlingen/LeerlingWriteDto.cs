using System.ComponentModel.DataAnnotations;

namespace ExamenRijschool.DTOs.Leerlingen;

public class LeerlingWriteDto
{
    [Required(ErrorMessage = "Een leerling moet een naam hebben.")]
    [StringLength(50, ErrorMessage = "De naam telt hoogstens 50 tekens.")]
    public string Naam { get; set; } = default!;

    [Required(ErrorMessage = "Een leerling moet een voornaam hebben.")]
    [StringLength(50, ErrorMessage = "De voornaam telt hoogstens 50 tekens.")]
    public string Voornaam { get; set; } = default!;

    [Required(ErrorMessage = "Een leerling moet een e-mailadres hebben.")]
    [StringLength(100, ErrorMessage = "Het e-mailadres telt hoogstens 100 tekens.")]
    [EmailAddress(ErrorMessage = "Dat is geen geldig e-mailadres.")]
    public string Email { get; set; } = default!;

    public DateTime Geboortedatum { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kies een instructeur.")]
    public int InstructeurId { get; set; }
}
