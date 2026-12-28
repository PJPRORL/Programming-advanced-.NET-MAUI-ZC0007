namespace WebApi.Models;

public class Wijziging
{
    public int Id { get; set; }
    public string Actie { get; set; } = default!;
    public int VentilatorId { get; set; }
}
