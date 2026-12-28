namespace WebApi.DTOs.Concerten;

public class ConcertCreateDto
{
    public string Titel { get; set; } = default!;
    public DateTime Datum { get; set; }
}
