namespace WebApi.Models;

public class Product : IModel
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public decimal Prijs { get; set; }
    public int Voorraad { get; set; }
}
