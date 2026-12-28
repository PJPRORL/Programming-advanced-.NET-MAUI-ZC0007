namespace WebApi.DTOs.Verblijven;

public class VerblijfWriteDto
{
    public string Naam { get; set; } = default!;
    public int Capaciteit { get; set; }
    public DateTime InGebruikSinds { get; set; }
}
