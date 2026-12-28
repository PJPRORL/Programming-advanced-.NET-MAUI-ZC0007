namespace WebApi.DTOs.Dieren;

public class DierDetailsDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Soort { get; set; } = default!;
    public int LeeftijdInJaren { get; set; }
    public bool IsGechipt { get; set; }
    public int VerblijfId { get; set; }
    public string VerblijfNaam { get; set; } = default!;
    public int VerblijfCapaciteit { get; set; }
}
