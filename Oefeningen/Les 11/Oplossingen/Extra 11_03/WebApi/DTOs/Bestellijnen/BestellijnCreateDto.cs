using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Bestellijnen;

public class BestellijnCreateDto
{
    [Required(ErrorMessage = "Een bestellijn moet een omschrijving hebben.")]
    [StringLength(200, ErrorMessage = "De omschrijving telt hoogstens 200 tekens.")]
    public string Omschrijving { get; set; } = default!;

    [Range(1, 999, ErrorMessage = "Het aantal ligt tussen 1 en 999.")]
    public int Aantal { get; set; }

    [Range(0.01, 100000, ErrorMessage = "De stukprijs moet groter zijn dan 0.")]
    public double StukPrijs { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kies een bestelling.")]
    public int BestellingId { get; set; }
}
