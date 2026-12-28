namespace WebApi.Models;

public class Bestellijn
{
    public int Id { get; set; }
    public string Omschrijving { get; set; } = string.Empty;
    public int Aantal { get; set; }
    public decimal StukPrijs { get; set; }
    public bool IsActief { get; set; }
}
