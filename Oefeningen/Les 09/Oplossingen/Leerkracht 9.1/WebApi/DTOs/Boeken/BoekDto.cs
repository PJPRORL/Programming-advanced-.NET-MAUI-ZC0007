namespace WebApi.DTOs.Boeken;

public class BoekDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = default!;
    public string Auteur { get; set; } = default!;
    public string Isbn { get; set; } = default!;
}
