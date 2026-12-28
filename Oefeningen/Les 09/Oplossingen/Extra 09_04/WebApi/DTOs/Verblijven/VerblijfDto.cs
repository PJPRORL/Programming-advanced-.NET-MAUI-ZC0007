namespace WebApi.DTOs.Verblijven;

public class VerblijfDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public int Capaciteit { get; set; }
    public DateTime InGebruikSinds { get; set; }
}
