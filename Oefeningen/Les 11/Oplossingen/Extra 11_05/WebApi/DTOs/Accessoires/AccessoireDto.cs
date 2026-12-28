namespace WebApi.DTOs.Accessoires;

public class AccessoireDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public decimal PrijsPerDag { get; set; }
}
