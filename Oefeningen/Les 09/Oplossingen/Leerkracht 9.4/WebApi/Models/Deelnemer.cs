namespace WebApi.Models;

public class Deelnemer
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public List<Inschrijving> Inschrijvingen { get; set; } = new();
}
