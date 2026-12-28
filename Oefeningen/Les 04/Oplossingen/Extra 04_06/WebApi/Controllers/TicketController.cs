using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("tickets")]
public class TicketController : ControllerBase
{
    private readonly ConcertzaalContext _context;
    private readonly ILogger<TicketController> _logger;

    public TicketController(ConcertzaalContext context, ILogger<TicketController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Ticket>> GetGeldig()
    {
        _logger.LogInformation("GET /tickets");

        return Ok(_context.Tickets.Where(t => !t.IsGeannuleerd).OrderBy(t => t.Id).ToList());
    }

    [HttpGet("alles")]
    public ActionResult<List<Ticket>> GetAlles()
    {
        _logger.LogInformation("GET /tickets/alles");

        return Ok(_context.Tickets.OrderBy(t => t.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Ticket> GetById(int id)
    {
        _logger.LogInformation("GET /tickets/{Id}", id);

        Ticket? ticket = ZoekGeldig(id);

        if (ticket == null)
        {
            return NietGevonden(id);
        }

        return Ok(ticket);
    }

    [HttpPost]
    public ActionResult<Ticket> Verkoop(Ticket ticket)
    {
        _logger.LogInformation("POST /tickets");

        string? fout = Controleer(ticket, 0);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        ticket.IsGeannuleerd = false;
        ticket.Id = (_context.Tickets.Max(t => (int?)t.Id) ?? 0) + 1;
        _context.Tickets.Add(ticket);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Ticket ticket)
    {
        _logger.LogInformation("PUT /tickets/{Id}", id);

        Ticket? bestaand = ZoekGeldig(id);

        if (bestaand == null)
        {
            return NietGevonden(id);
        }

        // zijn eigen plaats mag hij houden
        string? fout = Controleer(ticket, id);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        bestaand.Naam = ticket.Naam;
        bestaand.Rij = ticket.Rij;
        bestaand.Stoel = ticket.Stoel;
        bestaand.Prijs = ticket.Prijs;
        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Annuleer(int id)
    {
        _logger.LogInformation("DELETE /tickets/{Id}", id);

        Ticket? ticket = ZoekGeldig(id);

        if (ticket == null)
        {
            _logger.LogError("Geen geldig ticket om te annuleren met Id {Id}", id);
            return NotFound();
        }

        ticket.IsGeannuleerd = true;
        _context.SaveChanges();

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public ActionResult Herstel(int id)
    {
        _logger.LogInformation("PUT /tickets/herstel/{Id}", id);

        Ticket? ticket = _context.Tickets.Find(id);

        if (ticket == null)
        {
            return NietGevonden(id);
        }

        if (!ticket.IsGeannuleerd)
        {
            return Geweigerd("Dit ticket is niet geannuleerd.");
        }

        if (IsBezet(ticket.Rij, ticket.Stoel, id))
        {
            return Geweigerd($"Rij {ticket.Rij} stoel {ticket.Stoel} is intussen aan iemand anders verkocht.");
        }

        ticket.IsGeannuleerd = false;
        _context.SaveChanges();

        return NoContent();
    }

    [HttpGet("opbrengst")]
    public ActionResult GetOpbrengst()
    {
        _logger.LogInformation("GET /tickets/opbrengst");

        double som = _context.Tickets.Where(t => !t.IsGeannuleerd).Sum(t => t.Prijs);

        // een klein object: { "opbrengst": 175 }
        return Ok(new { opbrengst = Math.Round(som, 2) });
    }

    [HttpPut("verhuis/{id}/{rij}/{stoel}")]
    public ActionResult Verhuis(int id, int rij, int stoel)
    {
        _logger.LogInformation("PUT /tickets/verhuis/{Id}/{Rij}/{Stoel}", id, rij, stoel);

        Ticket? ticket = ZoekGeldig(id);

        if (ticket == null)
        {
            return NietGevonden(id);
        }

        string? plaatsfout = ControleerPlaats(rij, stoel);
        if (plaatsfout != null)
        {
            return Geweigerd(plaatsfout);
        }

        if (ticket.Rij == rij && ticket.Stoel == stoel)
        {
            return Geweigerd($"Dit ticket zit al op rij {rij} stoel {stoel}.");
        }

        if (IsBezet(rij, stoel, id))
        {
            return Geweigerd($"Rij {rij} stoel {stoel} is al verkocht.");
        }

        ticket.Rij = rij;
        ticket.Stoel = stoel;
        _context.SaveChanges();

        return NoContent();
    }

    private Ticket? ZoekGeldig(int id)
    {
        Ticket? ticket = _context.Tickets.Find(id);

        return ticket == null || ticket.IsGeannuleerd ? null : ticket;
    }

    // eigenId: het ticket dat zijn eigen plaats mag houden. Bij een nieuw ticket is dat 0:
    // geen enkel bestaand ticket heeft Id 0.
    private string? Controleer(Ticket ticket, int eigenId)
    {
        if (string.IsNullOrWhiteSpace(ticket.Naam))
        {
            return "Een ticket moet op naam staan.";
        }

        if (ticket.Naam.Length > 100)
        {
            return "De naam mag hoogstens 100 tekens lang zijn.";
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
        return _context.Tickets.Any(t => !t.IsGeannuleerd
                                      && t.Rij == rij
                                      && t.Stoel == stoel
                                      && t.Id != eigenId);
    }

    // loggen en antwoorden op één plaats
    private NotFoundResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen ticket met Id {Id}", id);
        return NotFound();
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
