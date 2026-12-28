using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Bestellingen;

public class BestellingCreateDto
{
    [Required(ErrorMessage = "Een bestelling moet een referentie hebben.")]
    [StringLength(20, ErrorMessage = "De referentie telt hoogstens 20 tekens.")]
    public string Referentie { get; set; } = default!;

    [Required(ErrorMessage = "Een bestelling moet een klantnaam hebben.")]
    [StringLength(100, ErrorMessage = "De klantnaam telt hoogstens 100 tekens.")]
    public string Klantnaam { get; set; } = default!;
}
