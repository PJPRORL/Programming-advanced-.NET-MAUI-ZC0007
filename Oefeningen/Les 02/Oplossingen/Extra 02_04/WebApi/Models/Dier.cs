namespace WebApi.Models;

public class Dier
{
    public int Id { get; set; }
    public string Naam { get; set; } = string.Empty;
    public string Soort { get; set; } = string.Empty;
    public int LeeftijdInJaren { get; set; }
    public int Verblijfsnummer { get; set; }
}
