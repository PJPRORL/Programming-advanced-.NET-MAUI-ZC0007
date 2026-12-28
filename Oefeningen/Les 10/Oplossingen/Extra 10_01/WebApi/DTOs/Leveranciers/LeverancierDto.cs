namespace WebApi.DTOs.Leveranciers;

public class LeverancierDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Land { get; set; } = default!;
    public DateTime PartnerSinds { get; set; }
}
