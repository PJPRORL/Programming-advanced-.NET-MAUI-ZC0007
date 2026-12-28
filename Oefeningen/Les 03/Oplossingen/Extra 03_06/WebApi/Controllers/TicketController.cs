using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController : ControllerBase
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ILogger<TicketController> _logger;

    public TicketController(ITicketRepository ticketRepository, ILogger<TicketController> logger)
    {
        _ticketRepository = ticketRepository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Ticket>> GetGeldig()
    {
        _logger.LogInformation("GET api/ticket");

        return Ok(_ticketRepository.GetGeldig());
    }

    [HttpGet("alles")]
    public ActionResult<List<Ticket>> GetAlles()
    {
        _logger.LogInformation("GET api/ticket/alles");

        return Ok(_ticketRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Ticket> GetById(int id)
    {
        _logger.LogInformation("GET api/ticket/{Id}", id);

        Ticket? ticket = ZoekGeldig(id);

        if (ticket == null)
        {
            return NietGevonden($"We vonden geen geldig ticket met Id {id}.");
        }

        return Ok(ticket);
    }

    [HttpPost]
    public ActionResult<Ticket> Verkoop(Ticket ticket)
    {
        _logger.LogInformation("POST api/ticket");

        string? fout = Controleer(ticket, 0);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        ticket.IsGeannuleerd = false;
        Ticket nieuw = _ticketRepository.Create(ticket);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Ticket ticket)
    {
        _logger.LogInformation("PUT api/ticket/{Id}", id);

        if (ZoekGeldig(id) == null)
        {
            return NietGevonden($"We vonden geen geldig ticket met Id {id}.");
        }

        // zijn eigen plaats mag hij houden
        string? fout = Controleer(ticket, id);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        ticket.IsGeannuleerd = false;
        _ticketRepository.Update(id, ticket);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Annuleer(int id)
    {
        _logger.LogInformation("DELETE api/ticket/{Id}", id);

        Ticket? ticket = ZoekGeldig(id);

        if (ticket == null)
        {
            return NietGevonden($"Kan ticket met Id {id} niet annuleren, omdat het niet gevonden is.");
        }

        ticket.IsGeannuleerd = true;
        _ticketRepository.Update(id, ticket);

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public ActionResult Herstel(int id)
    {
        _logger.LogInformation("PUT api/ticket/herstel/{Id}", id);

        Ticket? ticket = _ticketRepository.GetById(id);

        if (ticket == null)
        {
            return NietGevonden($"We vonden geen ticket met Id {id}.");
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
        _ticketRepository.Update(id, ticket);

        return NoContent();
    }

    [HttpGet("opbrengst")]
    public ActionResult<decimal> GetOpbrengst()
    {
        _logger.LogInformation("GET api/ticket/opbrengst");

        return Ok(_ticketRepository.GetGeldig().Sum(t => t.Prijs));
    }

    [HttpPut("verhuis/{id}/{rij}/{stoel}")]
    public ActionResult Verhuis(int id, int rij, int stoel)
    {
        _logger.LogInformation("PUT api/ticket/verhuis/{Id}/{Rij}/{Stoel}", id, rij, stoel);

        Ticket? ticket = ZoekGeldig(id);

        if (ticket == null)
        {
            return NietGevonden($"We vonden geen geldig ticket met Id {id}.");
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
        _ticketRepository.Update(id, ticket);

        return NoContent();
    }

    private Ticket? ZoekGeldig(int id)
    {
        Ticket? ticket = _ticketRepository.GetById(id);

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
        return _ticketRepository.GetGeldig().Any(t => t.Rij == rij
                             && t.Stoel == stoel
                             && t.Id != eigenId);
    }

    // loggen en antwoorden op één plaats
    private NotFoundObjectResult NietGevonden(string reden)
    {
        _logger.LogWarning("404: {Reden}", reden);
        return NotFound(reden);
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
