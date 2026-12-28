namespace WebApi.Models;

public class Concert : IModel
{
    public int Id { get; set; }
    public string Titel { get; set; } = default!;
    public DateTime Datum { get; set; }
    public List<Ticket>? Tickets { get; set; }
}
