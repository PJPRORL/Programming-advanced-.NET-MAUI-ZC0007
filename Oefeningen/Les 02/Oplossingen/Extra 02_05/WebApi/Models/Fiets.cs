namespace WebApi.Models;

public class Fiets
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Framemaat { get; set; }
    public decimal PrijsPerDag { get; set; }
    public bool IsBeschikbaar { get; set; }
}
