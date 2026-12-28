using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Artikelen;

public class ArtikelWriteDto
{
    [Required(ErrorMessage = "Een artikel moet een naam hebben.")]
    [StringLength(100, ErrorMessage = "De naam van een artikel telt hoogstens 100 tekens.")]
    public string Naam { get; set; } = default!;

    [Required(ErrorMessage = "Een artikel moet een merk hebben.")]
    [StringLength(50, ErrorMessage = "Het merk telt hoogstens 50 tekens.")]
    public string Merk { get; set; } = default!;

    [Required(ErrorMessage = "Een artikel moet een soort hebben.")]
    [StringLength(30, ErrorMessage = "De soort telt hoogstens 30 tekens.")]
    public string Soort { get; set; } = default!;

    [Range(0.01, 10000, ErrorMessage = "De prijs ligt tussen 0,01 en 10000 euro.")]
    public double Prijs { get; set; }

    [Range(0, 1000, ErrorMessage = "De voorraad ligt tussen 0 en 1000 stuks.")]
    public int AantalOpVoorraad { get; set; }

    [Range(0, 10, ErrorMessage = "De garantie ligt tussen 0 en 10 jaar.")]
    public int Garantiejaren { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kies een leverancier.")]
    public int LeverancierId { get; set; }
}
