namespace WebApi.Models;

public class Boek
{
    public int Id { get; set; }
    public string Titel { get; set; } = default!;
    public string Auteur { get; set; } = default!;
    public string Isbn { get; set; } = default!;
    public string InterneNotitie { get; set; } = default!;
    public string VoorraadLocatie { get; set; } = default!;
}
