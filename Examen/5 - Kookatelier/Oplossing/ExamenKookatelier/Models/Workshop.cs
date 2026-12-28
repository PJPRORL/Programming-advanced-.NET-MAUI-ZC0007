namespace ExamenKookatelier.Models;

public class Workshop
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Lokaal { get; set; } = default!;
    public List<Deelnemer>? Deelnemers { get; set; }
    public List<ChefWorkshop>? ChefWorkshops { get; set; }
}
