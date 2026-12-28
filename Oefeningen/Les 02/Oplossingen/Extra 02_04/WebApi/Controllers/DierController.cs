using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DierController : ControllerBase
{
    private static List<Dier> dieren = new List<Dier>
    {
        new Dier { Id = 1, Naam = "Bo", Soort = "hond", LeeftijdInJaren = 6, Verblijfsnummer = 12 },
        new Dier { Id = 2, Naam = "Luna", Soort = "hond", LeeftijdInJaren = 1, Verblijfsnummer = 14 },
        new Dier { Id = 3, Naam = "Minou", Soort = "kat", LeeftijdInJaren = 9, Verblijfsnummer = 3 },
        new Dier { Id = 4, Naam = "Pluis", Soort = "kat", LeeftijdInJaren = 0, Verblijfsnummer = 4 },
        new Dier { Id = 5, Naam = "Snuf", Soort = "konijn", LeeftijdInJaren = 3, Verblijfsnummer = 21 },
        new Dier { Id = 6, Naam = "Kiwi", Soort = "parkiet", LeeftijdInJaren = 2, Verblijfsnummer = 30 }
    };
    [HttpGet]
    public ActionResult<List<Dier>> GetAlle()
    {
        return Ok(dieren);
    }

    [HttpGet("{id}")]
    public ActionResult<Dier> GetById(int id)
    {
        Dier? dier = dieren.FirstOrDefault(d => d.Id == id);

        if (dier == null)
        {
            return NotFound($"We vonden geen dier met Id {id}.");
        }

        return Ok(dier);
    }

    [HttpGet("soort/{soort}")]
    public ActionResult<List<Dier>> GetPerSoort(string soort)
    {
        List<Dier> resultaat = dieren
            .Where(d => d.Soort.Equals(soort, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (resultaat.Count == 0)
        {
            return NotFound($"We hebben op dit moment geen {soort} in het asiel.");
        }

        return Ok(resultaat);
    }

    [HttpGet("jong")]
    public ActionResult<List<Dier>> GetJong()
    {
        return Ok(dieren.Where(d => IsJong(d)).ToList());
    }

    private bool IsJong(Dier dier)
    {
        return dier.LeeftijdInJaren < 2;
    }

    [HttpGet("fiche/{id}")]
    public ActionResult<DierFiche> GetFiche(int id)
    {
        Dier? dier = dieren.FirstOrDefault(d => d.Id == id);

        if (dier == null)
        {
            return NotFound($"We vonden geen dier met Id {id}.");
        }

        List<Dier> andereVanDezelfdeSoort = dieren
            .Where(d => d.Soort == dier.Soort && d.Id != dier.Id)
            .ToList();

        DierFiche fiche = new DierFiche
        {
            Dier = dier,
            IsJong = IsJong(dier),
            AantalVanDezelfdeSoort = andereVanDezelfdeSoort.Count,
            IsOudsteVanDeSoort = !andereVanDezelfdeSoort.Any(d => d.LeeftijdInJaren > dier.LeeftijdInJaren)
        };

        return Ok(fiche);
    }
}
