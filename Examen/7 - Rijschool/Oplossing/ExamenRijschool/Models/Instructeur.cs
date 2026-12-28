namespace ExamenRijschool.Models;

public class Instructeur : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public decimal Uurloon { get; set; }
    public List<Leerling>? Leerlingen { get; set; }
    public List<InstructeurVoertuig>? InstructeurVoertuigen { get; set; }
}
