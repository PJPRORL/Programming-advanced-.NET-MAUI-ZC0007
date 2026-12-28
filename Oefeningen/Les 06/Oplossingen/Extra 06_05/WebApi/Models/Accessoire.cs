namespace WebApi.Models;

public class Accessoire
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public decimal PrijsPerDag { get; set; }
    public List<FietsAccessoire>? FietsAccessoires { get; set; }
}
