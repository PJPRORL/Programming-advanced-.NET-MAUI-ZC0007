namespace WebApi.Models;

public class Compatibiliteit : IModel
{
    public int Id { get; set; }
    public int BehuizingId { get; set; }
    public Behuizing? Behuizing { get; set; }
    public int VentilatorId { get; set; }
    public Ventilator? Ventilator { get; set; }
    public int AantalPlaatsen { get; set; }
}
