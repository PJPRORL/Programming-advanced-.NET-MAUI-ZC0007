namespace WebApi.Models;

public class HerstelOnderdeel : IModel
{
    public int Id { get; set; }
    public int HerstellingId { get; set; }
    public Herstelling? Herstelling { get; set; }
    public int OnderdeelId { get; set; }
    public Onderdeel? Onderdeel { get; set; }
    public double Aantal { get; set; }
}
