using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.HerstelOnderdelen;

public class HerstelOnderdeelWriteDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Kies een onderdeel.")]
    public int OnderdeelId { get; set; }

    [Range(0.5, 20, ErrorMessage = "Het aantal ligt tussen 0,5 en 20.")]
    public double Aantal { get; set; }
}
