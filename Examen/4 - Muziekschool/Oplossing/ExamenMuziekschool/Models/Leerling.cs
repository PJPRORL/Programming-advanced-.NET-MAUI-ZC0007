namespace ExamenMuziekschool.Models;

public class Leerling
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime Inschrijfdatum { get; set; }
    public int InstrumentId { get; set; }
    public Instrument? Instrument { get; set; }
}
