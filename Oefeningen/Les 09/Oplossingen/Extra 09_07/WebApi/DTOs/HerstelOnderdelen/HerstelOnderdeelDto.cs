namespace WebApi.DTOs.HerstelOnderdelen;

public class HerstelOnderdeelDto
{
    public int Id { get; set; }
    public int OnderdeelId { get; set; }
    public string OnderdeelNaam { get; set; } = default!;
    public double Aantal { get; set; }
    public decimal TotaalPrijs { get; set; }
}
