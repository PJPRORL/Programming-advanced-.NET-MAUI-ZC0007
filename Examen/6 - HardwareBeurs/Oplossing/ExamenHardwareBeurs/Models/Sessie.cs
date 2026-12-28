namespace ExamenHardwareBeurs.Models;

public class Sessie
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Zaal { get; set; } = default!;
    public List<Bezoeker>? Bezoekers { get; set; }
    public List<SprekerSessie>? SprekerSessies { get; set; }
}
