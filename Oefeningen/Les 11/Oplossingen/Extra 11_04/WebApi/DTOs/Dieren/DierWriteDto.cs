using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Dieren;

public class DierWriteDto
{
    [Required(ErrorMessage = "Een dier moet een naam hebben.")]
    [StringLength(50, ErrorMessage = "De naam van een dier telt hoogstens 50 tekens.")]
    public string Naam { get; set; } = default!;

    [Required(ErrorMessage = "Een dier moet een soort hebben.")]
    [StringLength(30, ErrorMessage = "De soort telt hoogstens 30 tekens.")]
    public string Soort { get; set; } = default!;

    [Range(0, 40, ErrorMessage = "Een leeftijd ligt tussen 0 en 40 jaar.")]
    public int LeeftijdInJaren { get; set; }

    public bool IsGechipt { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kies een verblijf.")]
    public int VerblijfId { get; set; }
}
