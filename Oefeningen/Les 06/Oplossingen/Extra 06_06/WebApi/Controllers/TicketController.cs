using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("tickets")]
public class TicketController : ControllerBase
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IConcertRepository _concertRepository;
    private readonly ILogger<TicketController> _logger;

    public TicketController(ITicketRepository ticketRepository, IConcertRepository concertRepository, ILogger<TicketController> logger)
    {
        _ticketRepository = ticketRepository;
        _concertRepository = concertRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Ticket>>> GetGeldig()
    {
        _logger.LogInformation("GET /tickets");

        return Ok(await _ticketRepository.GetGeldigeAsync());
    }

    [HttpGet("alles")]
    public async Task<ActionResult<List<Ticket>>> GetAlles()
    {
        _logger.LogInformation("GET /tickets/alles");

        return Ok(await _ticketRepository.GetAllesAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Ticket>> GetById(int id)
    {
        _logger.LogInformation("GET /tickets/{Id}", id);

        Ticket? ticket = await ZoekGeldigAsync(id);

        if (ticket == null)
        {
            return NietGevonden(id);
        }

        return Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> Verkoop(Ticket ticket)
    {
        _logger.LogInformation("POST /tickets");

        string? fout = await ControleerAsync(ticket, 0);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        Ticket nieuw = await _ticketRepository.CreateAsync(ticket);

        // EF Core hing het concert er zelf aan: dat hoort niet in het antwoord
        nieuw.Concert = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Ticket ticket)
    {
        _logger.LogInformation("PUT /tickets/{Id}", id);

        Ticket? bestaand = await ZoekGeldigAsync(id);

        if (bestaand == null)
        {
            return NietGevonden(id);
        }

        // een ticket blijft bij zijn concert, wat de client ook meestuurt
        ticket.ConcertId = bestaand.ConcertId;

        // zijn eigen plaats mag hij houden
        string? fout = await ControleerAsync(ticket, id);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        await _ticketRepository.UpdateAsync(id, ticket);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Annuleer(int id)
    {
        _logger.LogInformation("DELETE /tickets/{Id}", id);

        Ticket? ticket = await ZoekGeldigAsync(id);

        if (ticket == null)
        {
            _logger.LogError("Geen geldig ticket om te annuleren met Id {Id}", id);
            return NotFound();
        }

        await _ticketRepository.AnnuleerAsync(id);

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public async Task<ActionResult> Herstel(int id)
    {
        _logger.LogInformation("PUT /tickets/herstel/{Id}", id);

        Ticket? ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket == null)
        {
            return NietGevonden(id);
        }

        if (!ticket.IsGeannuleerd)
        {
            return Geweigerd("Dit ticket is niet geannuleerd.");
        }

        if (await _ticketRepository.IsPlaatsBezetAsync(ticket.ConcertId, ticket.Rij, ticket.Stoel, id))
        {
            return Geweigerd($"Rij {ticket.Rij} stoel {ticket.Stoel} is intussen aan iemand anders verkocht.");
        }

        await _ticketRepository.HerstelAsync(id);

        return NoContent();
    }

    [HttpGet("opbrengst")]
    public async Task<ActionResult> GetOpbrengst()
    {
        _logger.LogInformation("GET /tickets/opbrengst");

        double opbrengst = await _ticketRepository.GetOpbrengstAsync();

        return Ok(new { opbrengst });
    }

    [HttpPut("verhuis/{id}/{rij}/{stoel}")]
    public async Task<ActionResult> Verhuis(int id, int rij, int stoel)
    {
        _logger.LogInformation("PUT /tickets/verhuis/{Id}/{Rij}/{Stoel}", id, rij, stoel);

        Ticket? ticket = await ZoekGeldigAsync(id);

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

        if (await _ticketRepository.IsPlaatsBezetAsync(ticket.ConcertId, rij, stoel, id))
        {
            return Geweigerd($"Rij {rij} stoel {stoel} is al verkocht.");
        }

        await _ticketRepository.VerhuisAsync(id, rij, stoel);

        return NoContent();
    }

    [HttpGet("rij/{rij}")]
    public async Task<ActionResult<List<Ticket>>> GetPerRij(int rij)
    {
        _logger.LogInformation("GET /tickets/rij/{Rij}", rij);

        return Ok(await _ticketRepository.GetByRijAsync(rij));
    }

    [HttpGet("tellen/rij/{rij}")]
    public async Task<ActionResult> CountPerRij(int rij)
    {
        _logger.LogInformation("GET /tickets/tellen/rij/{Rij}", rij);

        int count = await _ticketRepository.CountByRijAsync(rij);

        return Ok(new { count });
    }

    [HttpGet("prijs/gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET /tickets/prijs/gemiddelde");

        double gemiddelde = await _ticketRepository.GetGemiddeldePrijsAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("sorteren/prijs")]
    public async Task<ActionResult<List<Ticket>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /tickets/sorteren/prijs, descending: {Descending}", descending);

        return Ok(await _ticketRepository.GetSortedByPrijsAsync(descending));
    }

    private async Task<Ticket?> ZoekGeldigAsync(int id)
    {
        Ticket? ticket = await _ticketRepository.GetByIdAsync(id);

        return ticket == null || ticket.IsGeannuleerd ? null : ticket;
    }

    // eigenId: het ticket dat zijn eigen plaats mag houden. Bij een nieuw ticket is dat 0:
    // geen enkel bestaand ticket heeft Id 0.
    private async Task<string?> ControleerAsync(Ticket ticket, int eigenId)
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

        if (await _concertRepository.GetByIdAsync(ticket.ConcertId) == null)
        {
            return $"We vonden geen concert met Id {ticket.ConcertId}.";
        }

        if (await _ticketRepository.IsPlaatsBezetAsync(ticket.ConcertId, ticket.Rij, ticket.Stoel, eigenId))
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
