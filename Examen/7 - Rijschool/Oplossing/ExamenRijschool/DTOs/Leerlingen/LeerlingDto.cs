namespace ExamenRijschool.DTOs.Leerlingen;

public class LeerlingDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime Geboortedatum { get; set; }
    public int InstructeurId { get; set; }
    public string InstructeurNaam { get; set; } = default!;
}
