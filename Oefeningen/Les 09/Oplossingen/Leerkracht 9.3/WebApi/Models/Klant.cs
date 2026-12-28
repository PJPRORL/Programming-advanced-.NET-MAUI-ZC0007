namespace WebApi.Models;

public class Klant
{
    public int Id { get; set; }
    public string Voornaam { get; set; } = default!;
    public string Familienaam { get; set; } = default!;
}
