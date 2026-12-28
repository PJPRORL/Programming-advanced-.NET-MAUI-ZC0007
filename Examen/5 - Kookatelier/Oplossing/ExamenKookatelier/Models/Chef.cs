namespace ExamenKookatelier.Models;

public class Chef
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public List<ChefWorkshop>? ChefWorkshops { get; set; }
}
