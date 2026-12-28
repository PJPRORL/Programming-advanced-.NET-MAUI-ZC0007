using WebApi.DTOs.Dieren;

namespace WebApi.DTOs.Verblijven;

public class VerblijfDetailsDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public int Capaciteit { get; set; }
    public int AantalDieren { get; set; }
    public int VrijePlaatsen { get; set; }
    public List<DierKortDto> Bewoners { get; set; } = new();
}
