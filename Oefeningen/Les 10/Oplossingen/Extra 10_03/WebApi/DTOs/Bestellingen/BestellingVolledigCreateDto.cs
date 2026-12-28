using System.ComponentModel.DataAnnotations;
using WebApi.DTOs.Bestellijnen;

namespace WebApi.DTOs.Bestellingen;

public class BestellingVolledigCreateDto
{
    [Required(ErrorMessage = "Een bestelling moet een referentie hebben.")]
    [StringLength(20, ErrorMessage = "De referentie telt hoogstens 20 tekens.")]
    public string Referentie { get; set; } = default!;

    [Required(ErrorMessage = "Een bestelling moet een klantnaam hebben.")]
    [StringLength(100, ErrorMessage = "De klantnaam telt hoogstens 100 tekens.")]
    public string Klantnaam { get; set; } = default!;

    [Required(ErrorMessage = "Een bestelling moet minstens één bestellijn hebben.")]
    [MinLength(1, ErrorMessage = "Een bestelling moet minstens één bestellijn hebben.")]
    public List<BestellijnUpdateDto> Bestellijnen { get; set; } = default!;
}
