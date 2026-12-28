namespace WebApi.DTOs.Trainingsgroepen;

public class TrainingsgroepDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Dag { get; set; } = default!;
    public int MaximumLeden { get; set; }
    public bool Actief { get; set; }
}
