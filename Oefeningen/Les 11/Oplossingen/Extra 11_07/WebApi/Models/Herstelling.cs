namespace WebApi.Models;

public class Herstelling : IModel
{
    public int Id { get; set; }
    public string KlantNaam { get; set; } = default!;
    public string Toestel { get; set; } = default!;
    public string Probleem { get; set; } = default!;
    public string Status { get; set; } = default!;
    public double Kostprijs { get; set; }

    public int TechniekerId { get; set; }
    public Technieker? Technieker { get; set; }

    public List<HerstelOnderdeel>? HerstelOnderdelen { get; set; }
}
