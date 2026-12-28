namespace WebApi.Models;

public class Boek
{
    public int Id { get; set; }
    public string Titel { get; set; } = default!;
    public string Auteur { get; set; } = default!;
    public string Uitgeverij { get; set; } = default!;
    public int Jaartal { get; set; }
}
