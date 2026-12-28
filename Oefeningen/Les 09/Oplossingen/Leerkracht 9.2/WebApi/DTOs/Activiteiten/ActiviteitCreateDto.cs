namespace WebApi.DTOs.Activiteiten;

public class ActiviteitCreateDto
{
    public string Naam { get; set; } = default!;
    public string Beschrijving { get; set; } = default!;
    public int MaximumDeelnemers { get; set; }
}
