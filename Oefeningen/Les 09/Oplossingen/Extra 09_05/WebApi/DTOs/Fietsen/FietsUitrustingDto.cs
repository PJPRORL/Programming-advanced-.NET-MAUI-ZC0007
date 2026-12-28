namespace WebApi.DTOs.Fietsen;

public class FietsUitrustingDto
{
    public int AccessoireId { get; set; }
    public string Naam { get; set; } = default!;
    public double Aantal { get; set; }
}
