using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("bestellingen")]
public class BestellingController : ControllerBase
{
    private static List<Bestelling> _bestellingen = new List<Bestelling>
    {
        new Bestelling { Id = 1, Naam = "Anna Jansen", Tafelnummer = 4, Gerechten = "Lasagne-Salade", Status = "Gereed" },
        new Bestelling { Id = 2, Naam = "Youssef Benali", Tafelnummer = 7, Gerechten = "Risotto-Gegrilde Groenten", Status = "Bereiden" },
        new Bestelling { Id = 3, Naam = "Maria De Smet", Tafelnummer = 2, Gerechten = "Pasta Carbonara", Status = "Gereed" }
    };

    [HttpGet]
    public ActionResult<List<Bestelling>> GetBestellingen()
    {
        return Ok(_bestellingen);
    }

    [HttpGet("{id}")]
    public ActionResult<Bestelling> GetBestelling(int id)
    {
        Bestelling? bestelling = _bestellingen.FirstOrDefault(b => b.Id == id);

        if (bestelling == null)
        {
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpPut("{id}")]
    public ActionResult PutBestelling(int id, Bestelling bestelling)
    {
        Bestelling? bestaand = _bestellingen.FirstOrDefault(b => b.Id == id);

        if (bestaand == null)
        {
            return NotFound();
        }

        // alles overschrijven, behalve het Id
        bestaand.Naam = bestelling.Naam;
        bestaand.Tafelnummer = bestelling.Tafelnummer;
        bestaand.Gerechten = bestelling.Gerechten;
        bestaand.Status = bestelling.Status;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteBestelling(int id)
    {
        Bestelling? bestelling = _bestellingen.FirstOrDefault(b => b.Id == id);

        if (bestelling == null)
        {
            return NotFound();
        }

        _bestellingen.Remove(bestelling);

        return NoContent();
    }
}
