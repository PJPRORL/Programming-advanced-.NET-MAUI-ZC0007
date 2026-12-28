namespace WebApi.DTOs.Onderdelen;

public class OnderdeelWriteDto
{
    public string Naam { get; set; } = default!;
    public string? Beschrijving { get; set; }
    public decimal Prijs { get; set; }
}
