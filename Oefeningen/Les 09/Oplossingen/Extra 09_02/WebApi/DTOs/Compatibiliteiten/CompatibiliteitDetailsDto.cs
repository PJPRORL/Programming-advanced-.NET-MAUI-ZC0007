namespace WebApi.DTOs.Compatibiliteiten;

public class CompatibiliteitDetailsDto
{
    public int Id { get; set; }
    public int AantalPlaatsen { get; set; }
    public int BehuizingId { get; set; }
    public string BehuizingNaam { get; set; } = default!;
    public int VentilatorId { get; set; }
    public string VentilatorMerk { get; set; } = default!;
}
