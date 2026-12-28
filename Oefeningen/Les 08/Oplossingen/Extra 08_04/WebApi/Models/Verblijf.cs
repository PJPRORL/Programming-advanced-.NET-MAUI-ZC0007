namespace WebApi.Models;

public class Verblijf : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public int Capaciteit { get; set; }
    public DateTime InGebruikSinds { get; set; }
    public List<Dier>? Dieren { get; set; }
}
