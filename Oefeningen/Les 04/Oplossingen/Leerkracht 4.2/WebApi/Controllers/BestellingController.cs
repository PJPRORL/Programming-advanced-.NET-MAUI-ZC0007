using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("bestellingen")]
public class BestellingController : ControllerBase
{
    private readonly BestellingContext _context;

    public BestellingController(BestellingContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<List<Bestelling>> GetBestellingen()
    {
        return Ok(_context.Bestellingen.OrderBy(b => b.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Bestelling> GetBestelling(int id)
    {
        Bestelling? bestelling = _context.Bestellingen.Find(id);

        if (bestelling == null)
        {
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpPost]
    public ActionResult<Bestelling> PostBestelling(Bestelling bestelling)
    {
        // 0 = "nog geen Id": de database kiest het
        bestelling.Id = 0;

        _context.Bestellingen.Add(bestelling);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetBestelling), new { id = bestelling.Id }, bestelling);
    }

    [HttpPut("{id}")]
    public ActionResult PutBestelling(int id, Bestelling bestelling)
    {
        Bestelling? bestaand = _context.Bestellingen.Find(id);

        if (bestaand == null)
        {
            return NotFound();
        }

        bestaand.Naam = bestelling.Naam;
        bestaand.Tafelnummer = bestelling.Tafelnummer;
        bestaand.Gerechten = bestelling.Gerechten;
        bestaand.Status = bestelling.Status;

        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteBestelling(int id)
    {
        Bestelling? bestelling = _context.Bestellingen.Find(id);

        if (bestelling == null)
        {
            return NotFound();
        }

        _context.Bestellingen.Remove(bestelling);
        _context.SaveChanges();

        return NoContent();
    }
}
