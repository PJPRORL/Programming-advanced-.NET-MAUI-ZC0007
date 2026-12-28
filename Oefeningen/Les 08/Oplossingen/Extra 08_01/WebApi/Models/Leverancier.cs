namespace WebApi.Models;

public class Leverancier : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Land { get; set; } = default!;
    public DateTime PartnerSinds { get; set; }
    public List<Artikel>? Artikelen { get; set; }
}
