namespace WebApi.Models;

public class Ventilator : IModel
{
    public int Id { get; set; }
    public string Merk { get; set; } = default!;
    public int AfmetingInMm { get; set; }
    public string Verlichting { get; set; } = default!;
    public double Prijs { get; set; }

    public List<Compatibiliteit>? Compatibiliteiten { get; set; }
}
