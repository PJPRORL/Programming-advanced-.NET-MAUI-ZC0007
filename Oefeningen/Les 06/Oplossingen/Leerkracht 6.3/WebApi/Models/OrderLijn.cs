namespace WebApi.Models;

public class OrderLijn
{
    public int Id { get; set; }
    public int BestellingId { get; set; }
    public Bestelling? Bestelling { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public double Aantal { get; set; }
}
