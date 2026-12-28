namespace WebApi.Models;

public class Fiets : IModel
{
    public int Id { get; set; }
    public string Type { get; set; } = default!;
    public int Framemaat { get; set; }
    public double PrijsPerDag { get; set; }
    public bool IsBeschikbaar { get; set; }

    public List<FietsAccessoire>? FietsAccessoires { get; set; }
}
