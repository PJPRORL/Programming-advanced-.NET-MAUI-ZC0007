using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestellijnController : ControllerBase
{
    private static List<Bestellijn> lijnen = new List<Bestellijn>
    {
        new Bestellijn { Id = 1, Omschrijving = "Ryzen 5 7600X", Aantal = 1, StukPrijs = 199.00m, IsActief = true },
        new Bestellijn { Id = 2, Omschrijving = "DDR5 16 GB", Aantal = 2, StukPrijs = 54.90m, IsActief = true },
        new Bestellijn { Id = 3, Omschrijving = "B650 Tomahawk", Aantal = 1, StukPrijs = 219.00m, IsActief = true },
        new Bestellijn { Id = 4, Omschrijving = "Casefan 120 mm", Aantal = 3, StukPrijs = 14.90m, IsActief = true },
        new Bestellijn { Id = 5, Omschrijving = "Thermische pasta", Aantal = 1, StukPrijs = 8.50m, IsActief = false }
    };
    [HttpGet]
    public ActionResult<List<Bestellijn>> GetActief()
    {
        return Ok(lijnen.Where(l => l.IsActief).ToList());
    }

    [HttpGet("alles")]
    public ActionResult<List<Bestellijn>> GetAlles()
    {
        return Ok(lijnen);
    }

    [HttpGet("{id}")]
    public ActionResult<Bestellijn> GetById(int id)
    {
        Bestellijn? lijn = ZoekActief(id);

        if (lijn == null)
        {
            return NotFound($"We vonden geen actieve bestellijn met Id {id}.");
        }

        return Ok(lijn);
    }

    private Bestellijn? ZoekActief(int id)
    {
        return lijnen.FirstOrDefault(l => l.Id == id && l.IsActief);
    }

    [HttpPost]
    public ActionResult<Bestellijn> VoegToe(Bestellijn nieuw)
    {
        string? fout = Controleer(nieuw);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        nieuw.Id = VolgendId();
        nieuw.IsActief = true;
        lijnen.Add(nieuw);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    private string? Controleer(Bestellijn lijn)
    {
        if (string.IsNullOrWhiteSpace(lijn.Omschrijving))
        {
            return "Een bestellijn moet een omschrijving hebben.";
        }

        if (lijn.Aantal < 1)
        {
            return "Het aantal moet minstens 1 zijn.";
        }

        if (lijn.StukPrijs <= 0)
        {
            return "De stukprijs moet groter zijn dan 0.";
        }

        return null;
    }

    private int VolgendId()
    {
        if (lijnen.Count == 0)
        {
            return 1;
        }

        return lijnen.Max(l => l.Id) + 1;
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Bestellijn gewijzigd)
    {
        Bestellijn? bestaand = ZoekActief(id);

        if (bestaand == null)
        {
            return NotFound($"We vonden geen actieve bestellijn met Id {id}.");
        }

        string? fout = Controleer(gewijzigd);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        bestaand.Omschrijving = gewijzigd.Omschrijving;
        bestaand.Aantal = gewijzigd.Aantal;
        bestaand.StukPrijs = gewijzigd.StukPrijs;
        // IsActief bewust niet overnemen: schrappen en herstellen hebben hun eigen endpoint.

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Schrap(int id)
    {
        Bestellijn? lijn = ZoekActief(id);

        if (lijn == null)
        {
            return NotFound($"Kan bestellijn met Id {id} niet schrappen, omdat deze niet gevonden is.");
        }

        lijn.IsActief = false;

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public ActionResult Herstel(int id)
    {
        Bestellijn? lijn = lijnen.FirstOrDefault(l => l.Id == id);

        if (lijn == null)
        {
            return NotFound($"We vonden geen bestellijn met Id {id}.");
        }

        if (lijn.IsActief)
        {
            return BadRequest("Deze bestellijn is niet geschrapt.");
        }

        lijn.IsActief = true;

        return NoContent();
    }

    [HttpGet("totaal")]
    public ActionResult<decimal> GetTotaal()
    {
        return Ok(Totaal(lijnen.Where(l => l.IsActief).ToList()));
    }

    private decimal Waarde(Bestellijn lijn)
    {
        return lijn.Aantal * lijn.StukPrijs;
    }

    private decimal Totaal(List<Bestellijn> selectie)
    {
        return selectie.Sum(l => Waarde(l));
    }

    [HttpGet("fiche")]
    public ActionResult<BestelFiche> GetFiche()
    {
        return Ok(MaakFiche());
    }

    [HttpDelete]
    public ActionResult<BestelFiche> SchrapAlles()
    {
        List<Bestellijn> actief = lijnen.Where(l => l.IsActief).ToList();

        if (actief.Count == 0)
        {
            return BadRequest("Er zijn geen actieve bestellijnen om te schrappen.");
        }

        foreach (Bestellijn lijn in actief)
        {
            lijn.IsActief = false;
        }

        return Ok(MaakFiche());
    }

    private BestelFiche MaakFiche()
    {
        List<Bestellijn> actief = lijnen.Where(l => l.IsActief).ToList();
        List<Bestellijn> geschrapt = lijnen.Where(l => !l.IsActief).ToList();

        return new BestelFiche
        {
            AantalActieveLijnen = actief.Count,
            AantalGeschrapteLijnen = geschrapt.Count,
            TotaalActief = Totaal(actief),
            TotaalGeschrapt = Totaal(geschrapt),
            DuursteActieveLijn = actief.OrderByDescending(l => Waarde(l)).FirstOrDefault(),
            IsLeeg = actief.Count == 0
        };
    }
}
