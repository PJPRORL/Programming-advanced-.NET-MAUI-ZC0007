namespace WebApi.Models;

public class Evenement
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Locatie { get; set; } = default!;
    public string Datum { get; set; } = default!;
    public int MaxDeelnemers { get; set; }
    public int GeregistreerdeDeelnemers { get; set; }
}
