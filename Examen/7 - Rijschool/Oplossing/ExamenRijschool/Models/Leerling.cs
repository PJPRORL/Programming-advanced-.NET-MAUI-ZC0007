namespace ExamenRijschool.Models;

public class Leerling : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime Geboortedatum { get; set; }
    public int InstructeurId { get; set; }
    public Instructeur? Instructeur { get; set; }
}
