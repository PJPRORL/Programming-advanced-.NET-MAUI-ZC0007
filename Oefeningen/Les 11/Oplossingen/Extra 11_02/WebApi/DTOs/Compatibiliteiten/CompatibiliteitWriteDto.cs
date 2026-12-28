using System.ComponentModel.DataAnnotations;

namespace WebApi.DTOs.Compatibiliteiten;

public class CompatibiliteitWriteDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Kies een behuizing.")]
    public int BehuizingId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kies een ventilator.")]
    public int VentilatorId { get; set; }

    [Range(1, 10, ErrorMessage = "Een ventilator neemt 1 tot 10 plaatsen in.")]
    public int AantalPlaatsen { get; set; }
}
