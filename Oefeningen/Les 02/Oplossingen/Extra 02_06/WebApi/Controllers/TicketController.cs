using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController : ControllerBase
{
    private static List<Ticket> tickets = new List<Ticket>
    {
        new Ticket { Id = 1, Naam = "Anna Peeters", Rij = 1, Stoel = 4, Prijs = 45.00m, IsGeannuleerd = false },
        new Ticket { Id = 2, Naam = "Bram Claes", Rij = 1, Stoel = 5, Prijs = 45.00m, IsGeannuleerd = false },
        new Ticket { Id = 3, Naam = "Chloé Maes", Rij = 2, Stoel = 5, Prijs = 38.00m, IsGeannuleerd = false },
        new Ticket { Id = 4, Naam = "Daan Wouters", Rij = 3, Stoel = 1, Prijs = 32.00m, IsGeannuleerd = true },
        new Ticket { Id = 5, Naam = "Eva Jacobs", Rij = 4, Stoel = 8, Prijs = 32.00m, IsGeannuleerd = false }
    };
    [HttpGet]
    public ActionResult<List<Ticket>> GetGeldig()
    {
        return Ok(tickets.Where(t => !t.IsGeannuleerd).ToList());
    }

    [HttpGet("alles")]
    public ActionResult<List<Ticket>> GetAlles()
    {
        return Ok(tickets);
    }

    [HttpGet("{id}")]
    public ActionResult<Ticket> GetById(int id)
    {
        Ticket? ticket = ZoekGeldig(id);

        if (ticket == null)
        {
            return NotFound($"We vonden geen geldig ticket met Id {id}.");
        }

        return Ok(ticket);
    }

    private Ticket? ZoekGeldig(int id)
    {
        return tickets.FirstOrDefault(t => t.Id == id && !t.IsGeannuleerd);
    }

    [HttpPost]
    public ActionResult<Ticket> Verkoop(Ticket nieuw)
    {
        string? fout = Controleer(nieuw, 0);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        nieuw.Id = VolgendId();
        nieuw.IsGeannuleerd = false;
        tickets.Add(nieuw);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    // eigenId: het ticket dat zijn eigen plaats mag houden. Bij een nieuw ticket is dat 0:
    // geen enkel bestaand ticket heeft Id 0.
    private string? Controleer(Ticket ticket, int eigenId)
    {
        if (string.IsNullOrWhiteSpace(ticket.Naam))
        {
            return "Een ticket moet op naam staan.";
        }

        string? plaatsfout = ControleerPlaats(ticket.Rij, ticket.Stoel);
        if (plaatsfout != null)
        {
            return plaatsfout;
        }

        if (ticket.Prijs <= 0)
        {
            return "De prijs moet groter zijn dan 0.";
        }

        if (IsBezet(ticket.Rij, ticket.Stoel, eigenId))
        {
            return $"Rij {ticket.Rij} stoel {ticket.Stoel} is al verkocht.";
        }

        return null;
    }

    private string? ControleerPlaats(int rij, int stoel)
    {
        if (rij < 1)
        {
            return "De rij moet minstens 1 zijn.";
        }

        if (stoel < 1)
        {
            return "De stoel moet minstens 1 zijn.";
        }

        return null;
    }

    // Zit er op deze plaats een geldig ticket, ander dan het ticket met eigenId?
    private bool IsBezet(int rij, int stoel, int eigenId)
    {
        return tickets.Any(t => !t.IsGeannuleerd
                             && t.Rij == rij
                             && t.Stoel == stoel
                             && t.Id != eigenId);
    }

    private int VolgendId()
    {
        if (tickets.Count == 0)
        {
            return 1;
        }

        return tickets.Max(t => t.Id) + 1;
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Ticket gewijzigd)
    {
        Ticket? bestaand = ZoekGeldig(id);

        if (bestaand == null)
        {
            return NotFound($"We vonden geen geldig ticket met Id {id}.");
        }

        string? fout = Controleer(gewijzigd, id);
        if (fout != null)
        {
            return BadRequest(fout);
        }

        bestaand.Naam = gewijzigd.Naam;
        bestaand.Rij = gewijzigd.Rij;
        bestaand.Stoel = gewijzigd.Stoel;
        bestaand.Prijs = gewijzigd.Prijs;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Annuleer(int id)
    {
        Ticket? ticket = ZoekGeldig(id);

        if (ticket == null)
        {
            return NotFound($"Kan ticket met Id {id} niet annuleren, omdat het niet gevonden is.");
        }

        ticket.IsGeannuleerd = true;

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public ActionResult Herstel(int id)
    {
        Ticket? ticket = tickets.FirstOrDefault(t => t.Id == id);

        if (ticket == null)
        {
            return NotFound($"We vonden geen ticket met Id {id}.");
        }

        if (!ticket.IsGeannuleerd)
        {
            return BadRequest("Dit ticket is niet geannuleerd.");
        }

        if (IsBezet(ticket.Rij, ticket.Stoel, ticket.Id))
        {
            return BadRequest($"Rij {ticket.Rij} stoel {ticket.Stoel} is intussen aan iemand anders verkocht.");
        }

        ticket.IsGeannuleerd = false;

        return NoContent();
    }

    [HttpGet("opbrengst")]
    public ActionResult<decimal> GetOpbrengst()
    {
        return Ok(tickets.Where(t => !t.IsGeannuleerd).Sum(t => t.Prijs));
    }

    [HttpPut("verhuis/{id}/{rij}/{stoel}")]
    public ActionResult Verhuis(int id, int rij, int stoel)
    {
        Ticket? ticket = ZoekGeldig(id);

        if (ticket == null)
        {
            return NotFound($"We vonden geen geldig ticket met Id {id}.");
        }

        string? plaatsfout = ControleerPlaats(rij, stoel);
        if (plaatsfout != null)
        {
            return BadRequest(plaatsfout);
        }

        if (ticket.Rij == rij && ticket.Stoel == stoel)
        {
            return BadRequest($"Dit ticket zit al op rij {rij} stoel {stoel}.");
        }

        if (IsBezet(rij, stoel, ticket.Id))
        {
            return BadRequest($"Rij {rij} stoel {stoel} is al verkocht.");
        }

        ticket.Rij = rij;
        ticket.Stoel = stoel;

        return NoContent();
    }
}
