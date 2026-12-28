using ExamenRijschool.DTOs.Voertuigen;

namespace ExamenRijschool.DTOs.Instructeurs;

public class InstructeurDetailsDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public int AantalLeerlingen { get; set; }
    public List<VoertuigDto> Voertuigen { get; set; } = new();
}
