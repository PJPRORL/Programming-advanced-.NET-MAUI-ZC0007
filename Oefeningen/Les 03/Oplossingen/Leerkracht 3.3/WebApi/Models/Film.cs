namespace WebApi.Models;

public class Film
{
    public int Id { get; set; }
    public string Titel { get; set; } = default!;
    public string Regisseur { get; set; } = default!;
    public string Genre { get; set; } = default!;
    public int Speelduur { get; set; }
}
