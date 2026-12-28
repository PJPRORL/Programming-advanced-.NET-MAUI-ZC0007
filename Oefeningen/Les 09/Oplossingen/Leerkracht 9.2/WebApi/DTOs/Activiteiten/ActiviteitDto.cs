namespace WebApi.DTOs.Activiteiten;

public class ActiviteitDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Beschrijving { get; set; } = default!;
    public int MaximumDeelnemers { get; set; }
    public bool Goedgekeurd { get; set; }
}
