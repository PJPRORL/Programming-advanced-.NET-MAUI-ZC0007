using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("evenementen")]
public class EvenementController : ControllerBase
{
    private static List<Evenement> _evenementen = new List<Evenement>
    {
        new Evenement { Id = 1, Naam = "Summer Music Festival", Locatie = "Antwerpen", Datum = "15-07-2026", MaxDeelnemers = 5000, GeregistreerdeDeelnemers = 3200 },
        new Evenement { Id = 2, Naam = "Culinaire Dagen", Locatie = "Brugge", Datum = "22-08-2026", MaxDeelnemers = 200, GeregistreerdeDeelnemers = 145 },
        new Evenement { Id = 3, Naam = "Tech Conference", Locatie = "Gent", Datum = "10-09-2026", MaxDeelnemers = 300, GeregistreerdeDeelnemers = 300 }
    };

    [HttpGet]
    public ActionResult<List<Evenement>> GetEvenementen()
    {
        return Ok(_evenementen);
    }

    [HttpGet("{id}")]
    public ActionResult<Evenement> GetEvenement(int id)
    {
        Evenement? evenement = _evenementen.FirstOrDefault(e => e.Id == id);

        if (evenement == null)
        {
            return NotFound();
        }

        return Ok(evenement);
    }

    [HttpPost]
    public ActionResult<Evenement> PostEvenement(Evenement evenement)
    {
        evenement.Id = _evenementen.Count == 0 ? 1 : _evenementen.Max(e => e.Id) + 1;
        _evenementen.Add(evenement);

        return CreatedAtAction(nameof(GetEvenement), new { id = evenement.Id }, evenement);
    }

    [HttpPut("{id}")]
    public ActionResult PutEvenement(int id, Evenement evenement)
    {
        Evenement? bestaand = _evenementen.FirstOrDefault(e => e.Id == id);

        if (bestaand == null)
        {
            return NotFound();
        }

        bestaand.Naam = evenement.Naam;
        bestaand.Locatie = evenement.Locatie;
        bestaand.Datum = evenement.Datum;
        bestaand.MaxDeelnemers = evenement.MaxDeelnemers;
        bestaand.GeregistreerdeDeelnemers = evenement.GeregistreerdeDeelnemers;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteEvenement(int id)
    {
        Evenement? evenement = _evenementen.FirstOrDefault(e => e.Id == id);

        if (evenement == null)
        {
            return NotFound();
        }

        _evenementen.Remove(evenement);

        return NoContent();
    }
}
