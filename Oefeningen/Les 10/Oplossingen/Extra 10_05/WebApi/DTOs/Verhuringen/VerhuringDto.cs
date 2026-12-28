namespace WebApi.DTOs.Verhuringen;

public class VerhuringDto
{
    public int Id { get; set; }
    public string Actie { get; set; } = default!;
    public int FietsId { get; set; }
}
