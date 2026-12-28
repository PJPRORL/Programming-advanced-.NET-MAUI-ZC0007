namespace WebApi.Models;

public class BestelFiche
{
    public int AantalActieveLijnen { get; set; }
    public int AantalGeschrapteLijnen { get; set; }
    public decimal TotaalActief { get; set; }
    public decimal TotaalGeschrapt { get; set; }
    public Bestellijn? DuursteActieveLijn { get; set; }
    public bool IsLeeg { get; set; }
}
