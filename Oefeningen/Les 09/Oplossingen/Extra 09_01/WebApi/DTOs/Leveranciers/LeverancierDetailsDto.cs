using WebApi.DTOs.Artikelen;

namespace WebApi.DTOs.Leveranciers;

public class LeverancierDetailsDto
{
    public int Id { get; set; }
    public string Naam { get; set; } = default!;
    public string Land { get; set; } = default!;
    public int AantalArtikelen { get; set; }
    public int TotaleVoorraad { get; set; }
    public List<ArtikelKortDto> Assortiment { get; set; } = new();
}
