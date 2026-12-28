namespace ExamenNovember.Models;

public class Docent
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public List<DocentKlas>? DocentKlassen { get; set; }
}
