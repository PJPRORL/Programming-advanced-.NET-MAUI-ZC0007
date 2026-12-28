using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Ventilatoren;

public class VentilatorWriteDto
{
    [Required(ErrorMessage = "Een ventilator moet een merk hebben.")]
    [StringLength(50, ErrorMessage = "Het merk mag hoogstens 50 tekens lang zijn.")]
    public string Merk { get; set; } = default!;

    public int AfmetingInMm { get; set; }

    [Required(ErrorMessage = "Geef de verlichting, of geen.")]
    [StringLength(20, ErrorMessage = "De verlichting mag hoogstens 20 tekens lang zijn.")]
    public string Verlichting { get; set; } = default!;

    [Range(0.01, 500, ErrorMessage = "De prijs ligt tussen 0,01 en 500 euro.")]
    public double Prijs { get; set; }
}
