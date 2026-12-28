namespace ExamenRijschool.Models;

public class Voertuig : IModel
{
    public int Id { get; set; }
    public string Merk { get; set; } = default!;
    public string Model { get; set; } = default!;
    public string Nummerplaat { get; set; } = default!;
    public string Transmissie { get; set; } = default!;
    public List<InstructeurVoertuig>? InstructeurVoertuigen { get; set; }
}
