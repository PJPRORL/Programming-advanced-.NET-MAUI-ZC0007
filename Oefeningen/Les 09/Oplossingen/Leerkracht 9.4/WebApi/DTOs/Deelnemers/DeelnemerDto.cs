using WebApi.DTOs.Inschrijvingen;

namespace WebApi.DTOs.Deelnemers;

public class DeelnemerDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public List<InschrijvingDto> Inschrijvingen { get; set; } = new();
}
