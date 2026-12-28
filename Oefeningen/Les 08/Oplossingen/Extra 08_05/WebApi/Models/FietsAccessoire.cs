namespace WebApi.Models;

public class FietsAccessoire : IModel
{
    public int Id { get; set; }
    public int FietsId { get; set; }
    public Fiets? Fiets { get; set; }
    public int AccessoireId { get; set; }
    public Accessoire? Accessoire { get; set; }
    public double Aantal { get; set; }
}
