namespace WebApi.Models;

public class Verhuring
{
    public int Id { get; set; }
    public string Actie { get; set; } = default!;
    public int FietsId { get; set; }
}
