namespace WebApi.DTOs.Fietsen;

public class FietsWriteDto
{
    public string Type { get; set; } = default!;
    public int Framemaat { get; set; }
    public double PrijsPerDag { get; set; }
}
