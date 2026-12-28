namespace WebApi.DTOs.Dieren;

public class DierKortDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Soort { get; set; } = default!;
    public int LeeftijdInJaren { get; set; }
}
