namespace ExamenMuziekschool.Models;

public class Lesgever
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public List<LesgeverInstrument>? LesgeverInstrumenten { get; set; }
}
