namespace WebApi.DTOs.FietsAccessoires;

public class FietsAccessoireDetailsDto
{
    public int Id { get; set; }
    public double Aantal { get; set; }
    public int FietsId { get; set; }
    public string FietsType { get; set; } = default!;
    public int AccessoireId { get; set; }
    public string AccessoireNaam { get; set; } = default!;
}
