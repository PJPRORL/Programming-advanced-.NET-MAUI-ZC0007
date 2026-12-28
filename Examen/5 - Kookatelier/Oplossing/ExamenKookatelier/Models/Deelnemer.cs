namespace ExamenKookatelier.Models;

public class Deelnemer
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime Inschrijfdatum { get; set; }
    public decimal Inschrijfgeld { get; set; }
    public int WorkshopId { get; set; }
    public Workshop? Workshop { get; set; }
}
