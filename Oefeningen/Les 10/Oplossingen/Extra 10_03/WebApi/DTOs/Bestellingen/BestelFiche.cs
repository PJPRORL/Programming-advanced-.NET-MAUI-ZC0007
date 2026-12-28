using WebApi.DTOs.Bestellijnen;

namespace WebApi.DTOs.Bestellingen;

public class BestelFiche
{
    public int AantalActieveLijnen { get; set; }
    public int AantalGeschrapteLijnen { get; set; }
    public double TotaalActief { get; set; }
    public double TotaalGeschrapt { get; set; }
    public BestellijnDto? DuursteActieveLijn { get; set; }
    public bool IsLeeg { get; set; }
}
