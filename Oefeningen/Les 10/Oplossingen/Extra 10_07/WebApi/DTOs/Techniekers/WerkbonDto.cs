using WebApi.DTOs.Herstellingen;

namespace WebApi.DTOs.Techniekers;

public class WerkbonDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Specialisatie { get; set; } = default!;
    public int AantalOpen { get; set; }
    public List<HerstellingOverzichtDto> Herstellingen { get; set; } = new();
}
