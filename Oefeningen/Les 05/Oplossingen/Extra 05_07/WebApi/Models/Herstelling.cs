namespace WebApi.Models;

public class Herstelling
{
    public int Id { get; set; }
    public string KlantNaam { get; set; } = default!;
    public string Toestel { get; set; } = default!;
    public string Probleem { get; set; } = default!;
    public string Status { get; set; } = default!;
    public double Kostprijs { get; set; }
}
