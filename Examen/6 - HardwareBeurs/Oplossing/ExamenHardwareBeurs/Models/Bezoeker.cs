namespace ExamenHardwareBeurs.Models;

public class Bezoeker
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime Registratiedatum { get; set; }
    public int SessieId { get; set; }
    public Sessie? Sessie { get; set; }
}
