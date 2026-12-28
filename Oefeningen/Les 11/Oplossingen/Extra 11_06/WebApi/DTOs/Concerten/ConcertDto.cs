namespace WebApi.DTOs.Concerten;

public class ConcertDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = default!;
    public DateTime Datum { get; set; }
}
