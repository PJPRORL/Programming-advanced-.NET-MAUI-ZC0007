using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtikelController : ControllerBase
{
    private static List<Artikel> artikelen = new List<Artikel>
    {
        new Artikel { Id = 1, Naam = "B650 Tomahawk", Merk = "MSI", Soort = "moederbord", Prijs = 219.00m, AantalOpVoorraad = 12 },
        new Artikel { Id = 2, Naam = "Ryzen 5 7600X", Merk = "AMD", Soort = "processor", Prijs = 199.00m, AantalOpVoorraad = 3 },
        new Artikel { Id = 3, Naam = "Ryzen 7 7800X3D", Merk = "AMD", Soort = "processor", Prijs = 389.00m, AantalOpVoorraad = 5 },
        new Artikel { Id = 4, Naam = "GeForce RTX 4070", Merk = "ASUS", Soort = "videokaart", Prijs = 589.00m, AantalOpVoorraad = 0 },
        new Artikel { Id = 5, Naam = "Radeon RX 7800 XT", Merk = "Sapphire", Soort = "videokaart", Prijs = 499.00m, AantalOpVoorraad = 2 },
        new Artikel { Id = 6, Naam = "NH-D15", Merk = "Noctua", Soort = "koeler", Prijs = 109.00m, AantalOpVoorraad = 7 }
    };
    [HttpGet]
    public ActionResult<List<Artikel>> GetAlle()
    {
        return Ok(artikelen);
    }

    [HttpGet("{id}")]
    public ActionResult<Artikel> GetById(int id)
    {
        Artikel? artikel = artikelen.FirstOrDefault(a => a.Id == id);

        if (artikel == null)
        {
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        return Ok(artikel);
    }

    [HttpGet("soort/{soort}")]
    public ActionResult<List<Artikel>> GetPerSoort(string soort)
    {
        List<Artikel> resultaat = artikelen
            .Where(a => a.Soort.Equals(soort, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (resultaat.Count == 0)
        {
            return NotFound($"We vonden geen artikelen van de soort {soort}.");
        }

        return Ok(resultaat);
    }

    [HttpGet("voorradig")]
    public ActionResult<List<Artikel>> GetVoorradig()
    {
        List<Artikel> voorradig = artikelen
            .Where(a => a.AantalOpVoorraad > 0)
            .ToList();

        return Ok(voorradig);
    }

    [HttpGet("fiche/{id}")]
    public ActionResult<ArtikelFiche> GetFiche(int id)
    {
        Artikel? artikel = artikelen.FirstOrDefault(a => a.Id == id);

        if (artikel == null)
        {
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        List<Artikel> andereVanDezelfdeSoort = artikelen
            .Where(a => a.Soort == artikel.Soort && a.Id != artikel.Id)
            .ToList();

        ArtikelFiche fiche = new ArtikelFiche
        {
            Artikel = artikel,
            IsVoorradig = artikel.AantalOpVoorraad > 0,
            AantalVanDezelfdeSoort = andereVanDezelfdeSoort.Count,
            IsGoedkoopsteVanDeSoort = !andereVanDezelfdeSoort.Any(a => a.Prijs < artikel.Prijs)
        };

        return Ok(fiche);
    }
}
