namespace ExamenHardwareBeurs.Models;

public class SprekerSessie
{
    public int Id { get; set; }
    public int SessieId { get; set; }
    public Sessie? Sessie { get; set; }
    public int SprekerId { get; set; }
    public Spreker? Spreker { get; set; }
}
