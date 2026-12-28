namespace ExamenRijschool.Models;

public class InstructeurVoertuig : IModel
{
    public int Id { get; set; }
    public int InstructeurId { get; set; }
    public Instructeur? Instructeur { get; set; }
    public int VoertuigId { get; set; }
    public Voertuig? Voertuig { get; set; }
}
