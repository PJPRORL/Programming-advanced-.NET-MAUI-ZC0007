namespace WebApi.DTOs.Accessoires;

public class AccessoireFietsDto
{
    public int FietsId { get; set; }
    public string Type { get; set; } = default!;
    public int Framemaat { get; set; }
    public double Aantal { get; set; }
}
