namespace WebApi.Models;

public class ArtikelFiche
{
    public Artikel Artikel { get; set; } = default!;
    public bool IsVoorradig { get; set; }
    public int AantalVanDezelfdeSoort { get; set; }
    public bool IsGoedkoopsteVanDeSoort { get; set; }
}
