namespace WebApi.Models;

public class Klant : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;

    public List<Bestelling>? Bestellingen { get; set; }
}
