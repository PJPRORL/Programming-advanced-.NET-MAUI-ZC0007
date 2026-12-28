using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FietsController : ControllerBase
{
    private static List<Fiets> fietsen = new List<Fiets>
    {
        new Fiets { Id = 1, Type = "stadsfiets", Framemaat = 53, PrijsPerDag = 12.00m, IsBeschikbaar = true },
        new Fiets { Id = 2, Type = "e-bike", Framemaat = 56, PrijsPerDag = 29.50m, IsBeschikbaar = true },
        new Fiets { Id = 3, Type = "racefiets", Framemaat = 58, PrijsPerDag = 22.00m, IsBeschikbaar = false },
        new Fiets { Id = 4, Type = "mountainbike", Framemaat = 48, PrijsPerDag = 18.00m, IsBeschikbaar = true }
    };
    [HttpGet]
    public ActionResult<List<Fiets>> GetAlle()
    {
        return Ok(fietsen);
    }

    [HttpGet("{id}")]
    public ActionResult<Fiets> GetById(int id)
    {
        Fiets? fiets = fietsen.FirstOrDefault(f => f.Id == id);

        if (fiets == null)
        {
            return NotFound($"We vonden geen fiets met Id {id}.");
        }

        return Ok(fiets);
    }

    [HttpPost]
    public ActionResult<Fiets> VoegToe(Fiets nieuw)
    {
        string? fout = Controleer(nieuw);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        nieuw.Id = VolgendId();
        fietsen.Add(nieuw);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    // Geeft de foutboodschap terug, of null als alles in orde is.
    private string? Controleer(Fiets fiets)
    {
        if (string.IsNullOrWhiteSpace(fiets.Type))
        {
            return "Een fiets moet een type hebben.";
        }

        if (fiets.Framemaat < 44 || fiets.Framemaat > 62)
        {
            return "De framemaat moet tussen 44 en 62 liggen.";
        }

        if (fiets.PrijsPerDag <= 0)
        {
            return "De prijs per dag moet groter zijn dan 0.";
        }

        return null;
    }

    private int VolgendId()
    {
        if (fietsen.Count == 0)
        {
            return 1;
        }

        return fietsen.Max(f => f.Id) + 1;
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Fiets gewijzigd)
    {
        Fiets? bestaand = fietsen.FirstOrDefault(f => f.Id == id);

        if (bestaand == null)
        {
            return NotFound($"Kan geen fiets bijwerken met Id {id}, omdat deze niet bestaat.");
        }

        string? fout = Controleer(gewijzigd);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        bestaand.Type = gewijzigd.Type;
        bestaand.Framemaat = gewijzigd.Framemaat;
        bestaand.PrijsPerDag = gewijzigd.PrijsPerDag;
        bestaand.IsBeschikbaar = gewijzigd.IsBeschikbaar;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Verwijder(int id)
    {
        Fiets? fiets = fietsen.FirstOrDefault(f => f.Id == id);

        if (fiets == null)
        {
            return NotFound($"Kan fiets met Id {id} niet verwijderen, omdat deze niet gevonden is.");
        }

        fietsen.Remove(fiets);

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public ActionResult<Fiets> Vervang(int id, Fiets nieuw)
    {
        // 1. Eerst alles controleren, nog niets veranderen.
        Fiets? oud = fietsen.FirstOrDefault(f => f.Id == id);

        if (oud == null)
        {
            return NotFound($"Kan fiets met Id {id} niet vervangen, omdat deze niet gevonden is.");
        }

        string? fout = Controleer(nieuw);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        // 2. Pas als alles in orde is, de lijst aanpassen.
        nieuw.Id = VolgendId();
        fietsen.Remove(oud);
        fietsen.Add(nieuw);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }
}
