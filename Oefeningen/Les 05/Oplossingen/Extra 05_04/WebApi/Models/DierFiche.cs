namespace WebApi.Models;

public class DierFiche
{
    public Dier Dier { get; set; } = default!;
    public bool IsJong { get; set; }
    public int AantalVanDezelfdeSoort { get; set; }
    public bool IsOudsteVanDeSoort { get; set; }
}
