namespace ExamenNovember.Models;

public class Klas
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Schooljaar { get; set; } = default!;
    public List<Student>? Studenten { get; set; }
    public List<DocentKlas>? DocentKlassen { get; set; }
}
