namespace WebApi.DTOs.Accessoires;

public class AccessoireDetailsDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public List<AccessoireFietsDto> Fietsen { get; set; } = new();
}
