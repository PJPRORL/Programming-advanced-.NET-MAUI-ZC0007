namespace WebApi.DTOs.FietsAccessoires;

public class FietsAccessoireDto
{
    public int Id { get; set; }
    public int FietsId { get; set; }
    public int AccessoireId { get; set; }
    public double Aantal { get; set; }
}
