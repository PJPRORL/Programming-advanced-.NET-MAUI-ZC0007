namespace WebApi.DTOs.Tentoonstellingen;

public class TentoonstellingDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = default!;
    public string Beschrijving { get; set; } = default!;
    public int MaximaalAantalBezoekers { get; set; }
    public bool Gepubliceerd { get; set; }
}
