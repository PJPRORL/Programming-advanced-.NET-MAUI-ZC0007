namespace WebApi.Models;

public class Dier
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Soort { get; set; } = default!;
    public int LeeftijdInJaren { get; set; }
    public int Verblijfsnummer { get; set; }
    public bool IsGechipt { get; set; }
}
