namespace WebApi.Models;

public class Technieker
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Specialisatie { get; set; } = default!;
    public DateTime InDienstSinds { get; set; }
    public List<Herstelling>? Herstellingen { get; set; }
}
