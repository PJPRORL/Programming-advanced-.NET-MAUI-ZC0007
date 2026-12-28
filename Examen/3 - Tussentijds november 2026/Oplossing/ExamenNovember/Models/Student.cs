namespace ExamenNovember.Models;

public class Student
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Voornaam { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DateTime Geboortedatum { get; set; }
    public int KlasId { get; set; }
    public Klas? Klas { get; set; }
}
