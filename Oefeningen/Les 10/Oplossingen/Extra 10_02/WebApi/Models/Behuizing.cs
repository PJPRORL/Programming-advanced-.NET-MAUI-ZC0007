namespace WebApi.Models;

public class Behuizing : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Formaat { get; set; } = default!;
    public List<Compatibiliteit>? Compatibiliteiten { get; set; }
}
