namespace ExamenMuziekschool.Models;

public class Instrument
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Categorie { get; set; } = default!;
    public List<Leerling>? Leerlingen { get; set; }
    public List<LesgeverInstrument>? LesgeverInstrumenten { get; set; }
}
