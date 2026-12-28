namespace ExamenHardwareBeurs.Models;

public class Spreker
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public List<SprekerSessie>? SprekerSessies { get; set; }
}
