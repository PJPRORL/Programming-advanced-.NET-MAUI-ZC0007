namespace WebApi.Models;

public class Bezoeker
{
    public int Id { get; set; }
    public string Voornaam { get; set; } = default!;
    public string Naam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public List<Ticket>? Tickets { get; set; }
}
