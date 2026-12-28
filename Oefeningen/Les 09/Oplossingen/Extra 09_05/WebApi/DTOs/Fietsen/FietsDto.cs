namespace WebApi.DTOs.Fietsen;

public class FietsDto
{
    public int Id { get; set; }
    public string Type { get; set; } = default!;
    public int Framemaat { get; set; }
    public double PrijsPerDag { get; set; }
    public bool IsBeschikbaar { get; set; }
}
