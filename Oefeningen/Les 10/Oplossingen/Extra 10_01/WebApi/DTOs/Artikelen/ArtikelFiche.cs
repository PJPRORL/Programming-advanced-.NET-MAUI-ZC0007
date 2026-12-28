using WebApi.Models;

namespace WebApi.DTOs.Artikelen;

public class ArtikelFiche
{
    public ArtikelDto Artikel { get; set; } = default!;
    public bool IsVoorradig { get; set; }
    public int AantalVanDezelfdeSoort { get; set; }
    public bool IsGoedkoopsteVanDeSoort { get; set; }
}
