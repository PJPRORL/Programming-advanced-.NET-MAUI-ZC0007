namespace WebApi.Models;

public class Dier : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Soort { get; set; } = default!;
    public int LeeftijdInJaren { get; set; }
    public bool IsGechipt { get; set; }

    public int VerblijfId { get; set; }
    public Verblijf? Verblijf { get; set; }
}
