namespace WebApi.DTOs.Cursussen;

public class CursusDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = default!;
    public decimal Prijs { get; set; }
}
