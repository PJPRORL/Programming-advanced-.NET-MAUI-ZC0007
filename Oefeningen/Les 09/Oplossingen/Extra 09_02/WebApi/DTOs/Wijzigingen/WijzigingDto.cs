namespace WebApi.DTOs.Wijzigingen;

public class WijzigingDto
{
    public int Id { get; set; }
    public string Actie { get; set; } = default!;
    public int VentilatorId { get; set; }
}
