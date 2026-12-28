using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VentilatorController : ControllerBase
{
    private static List<Ventilator> ventilatoren = new List<Ventilator>
    {
        new Ventilator { Id = 1, Merk = "Noctua", AfmetingInMm = 120, Verlichting = "geen", Prijs = 29.90m },
        new Ventilator { Id = 2, Merk = "be quiet!", AfmetingInMm = 140, Verlichting = "geen", Prijs = 24.90m },
        new Ventilator { Id = 3, Merk = "Corsair", AfmetingInMm = 120, Verlichting = "RGB", Prijs = 34.90m },
        new Ventilator { Id = 4, Merk = "Arctic", AfmetingInMm = 140, Verlichting = "ARGB", Prijs = 14.90m }
    };
    [HttpGet]
    public ActionResult<List<Ventilator>> GetAlle()
    {
        return Ok(ventilatoren);
    }

    [HttpGet("{id}")]
    public ActionResult<Ventilator> GetById(int id)
    {
        Ventilator? ventilator = ventilatoren.FirstOrDefault(v => v.Id == id);

        if (ventilator == null)
        {
            return NotFound($"We vonden geen ventilator met Id {id}.");
        }

        return Ok(ventilator);
    }

    [HttpPost]
    public ActionResult<Ventilator> VoegToe(Ventilator nieuw)
    {
        string? fout = Controleer(nieuw);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        nieuw.Id = VolgendId();
        ventilatoren.Add(nieuw);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    // Geeft de foutboodschap terug, of null als alles in orde is.
    private string? Controleer(Ventilator ventilator)
    {
        if (string.IsNullOrWhiteSpace(ventilator.Merk))
        {
            return "Een ventilator moet een merk hebben.";
        }

        if (ventilator.AfmetingInMm != 120 && ventilator.AfmetingInMm != 140)
        {
            return "We verkopen enkel ventilatoren van 120 of 140 mm.";
        }

        if (ventilator.Prijs <= 0)
        {
            return "De prijs moet groter zijn dan 0.";
        }

        return null;
    }

    private int VolgendId()
    {
        if (ventilatoren.Count == 0)
        {
            return 1;
        }

        return ventilatoren.Max(v => v.Id) + 1;
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Ventilator gewijzigd)
    {
        Ventilator? bestaand = ventilatoren.FirstOrDefault(v => v.Id == id);

        if (bestaand == null)
        {
            return NotFound($"Kan geen ventilator bijwerken met Id {id}, omdat deze niet bestaat.");
        }

        string? fout = Controleer(gewijzigd);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        bestaand.Merk = gewijzigd.Merk;
        bestaand.AfmetingInMm = gewijzigd.AfmetingInMm;
        bestaand.Verlichting = gewijzigd.Verlichting;
        bestaand.Prijs = gewijzigd.Prijs;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Verwijder(int id)
    {
        Ventilator? ventilator = ventilatoren.FirstOrDefault(v => v.Id == id);

        if (ventilator == null)
        {
            return NotFound($"Kan ventilator met Id {id} niet verwijderen, omdat deze niet gevonden is.");
        }

        ventilatoren.Remove(ventilator);

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public ActionResult<Ventilator> Vervang(int id, Ventilator nieuw)
    {
        // 1. Eerst alles controleren, nog niets veranderen.
        Ventilator? oud = ventilatoren.FirstOrDefault(v => v.Id == id);

        if (oud == null)
        {
            return NotFound($"Kan ventilator met Id {id} niet vervangen, omdat deze niet gevonden is.");
        }

        string? fout = Controleer(nieuw);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        // 2. Pas als alles in orde is, de lijst aanpassen.
        nieuw.Id = VolgendId();
        ventilatoren.Remove(oud);
        ventilatoren.Add(nieuw);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }
}
