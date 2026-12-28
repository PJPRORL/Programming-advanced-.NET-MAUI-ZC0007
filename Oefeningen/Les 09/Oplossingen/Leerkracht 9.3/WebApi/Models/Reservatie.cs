namespace WebApi.Models;

public class Reservatie
{
    public int Id { get; set; }
    public int KlantId { get; set; }
    public Klant Klant { get; set; } = default!;
    public List<Reservatieregel> Regels { get; set; } = new();
}
