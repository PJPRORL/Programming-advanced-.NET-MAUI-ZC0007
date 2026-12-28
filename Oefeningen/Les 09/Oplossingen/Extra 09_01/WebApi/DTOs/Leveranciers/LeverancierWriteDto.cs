namespace WebApi.DTOs.Leveranciers;

public class LeverancierWriteDto
{
    public string Naam { get; set; } = default!;
    public string Land { get; set; } = default!;
    public DateTime PartnerSinds { get; set; }
}
