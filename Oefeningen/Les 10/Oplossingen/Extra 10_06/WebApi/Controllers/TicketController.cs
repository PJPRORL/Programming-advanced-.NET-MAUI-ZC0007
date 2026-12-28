using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Tickets;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("tickets")]
public class TicketController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<TicketController> _logger;

    public TicketController(IUnitOfWork uow, ILogger<TicketController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<TicketDto>>> GetGeldig()
    {
        _logger.LogInformation("GET /tickets");

        return Ok((await _uow.TicketRepository.GetGeldigeAsync()).Adapt<List<TicketDto>>());
    }

    [HttpGet("alles")]
    public async Task<ActionResult<List<TicketDto>>> GetAlles()
    {
        _logger.LogInformation("GET /tickets/alles");

        return Ok((await _uow.TicketRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<TicketDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketDto>> GetById(int id)
    {
        _logger.LogInformation("GET /tickets/{Id}", id);

        Ticket? ticket = await _uow.TicketRepository.GetGeldigByIdAsync(id);

        if (ticket == null)
        {
            return NietGevonden(id);
        }

        return Ok(ticket.Adapt<TicketDto>());
    }

    [HttpPost]
    public async Task<ActionResult<TicketDto>> Verkoop(TicketCreateDto dto)
    {
        _logger.LogInformation("POST /tickets");

        // faalde een Data Annotation, dan zoeken we niets meer op
        if (ModelState.IsValid)
        {
            int[] concertIds = await _uow.ConcertRepository.GetExistingIdsAsync();
            await ControleerTicketAsync(dto, concertIds, "");
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Ticket ticket = dto.Adapt<Ticket>();

        int[] ids = await _uow.TicketRepository.GetExistingIdsAsync();
        ticket.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.TicketRepository.Add(ticket);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket.Adapt<TicketDto>());
    }

    [HttpPost("groep")]
    public async Task<ActionResult<List<TicketDto>>> VerkoopGroep(List<TicketCreateDto> dtos)
    {
        _logger.LogInformation("POST /tickets/groep");

        if (ModelState.IsValid)
        {
            await ControleerGroepAsync(dtos);
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        List<Ticket> tickets = dtos.Adapt<List<Ticket>>();

        int[] ids = await _uow.TicketRepository.GetExistingIdsAsync();
        int id = ids.DefaultIfEmpty().Max();

        foreach (Ticket ticket in tickets)
        {
            id++;
            ticket.Id = id;
            _uow.TicketRepository.Add(ticket);
        }

        // één keer bewaren, na de lus
        await _uow.SaveChangesAsync();

        return Ok(tickets.Adapt<List<TicketDto>>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, TicketUpdateDto dto)
    {
        _logger.LogInformation("PUT /tickets/{Id}", id);

        // 1. bestaat het? Anders 404, wat er ook in de body staat
        Ticket? bestaand = await _uow.TicketRepository.GetGeldigByIdAsync(id);

        if (bestaand == null)
        {
            return NietGevonden(id);
        }

        // 2. klopt de body? Zijn eigen stoel mag het ticket houden: daarom geven we zijn Id mee
        if (ModelState.IsValid && await _uow.TicketRepository.IsPlaatsBezetAsync(bestaand.ConcertId, dto.Rij, dto.Stoel, id))
        {
            ModelState.AddModelError(nameof(dto.Stoel), $"Rij {dto.Rij} stoel {dto.Stoel} is al verkocht.");
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        // 3. pas dan veranderen
        dto.Adapt(bestaand);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Annuleer(int id)
    {
        _logger.LogInformation("DELETE /tickets/{Id}", id);

        Ticket? ticket = await _uow.TicketRepository.GetGeldigByIdAsync(id);

        if (ticket == null)
        {
            _logger.LogError("Geen geldig ticket om te annuleren met Id {Id}", id);
            return NotFound();
        }

        await _uow.TicketRepository.AnnuleerAsync(id);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public async Task<ActionResult> Herstel(int id)
    {
        _logger.LogInformation("PUT /tickets/herstel/{Id}", id);

        Ticket? ticket = await _uow.TicketRepository.GetByIdAsync(id);

        if (ticket == null)
        {
            return NietGevonden(id);
        }

        if (!ticket.IsGeannuleerd)
        {
            return Geweigerd("Dit ticket is niet geannuleerd.");
        }

        if (await _uow.TicketRepository.IsPlaatsBezetAsync(ticket.ConcertId, ticket.Rij, ticket.Stoel, id))
        {
            return Geweigerd($"Rij {ticket.Rij} stoel {ticket.Stoel} is intussen aan iemand anders verkocht.");
        }

        await _uow.TicketRepository.HerstelAsync(id);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("opbrengst")]
    public async Task<ActionResult> GetOpbrengst()
    {
        _logger.LogInformation("GET /tickets/opbrengst");

        double opbrengst = await _uow.TicketRepository.GetOpbrengstAsync();

        return Ok(new { opbrengst });
    }

    [HttpPut("verhuis/{id}/{rij}/{stoel}")]
    public async Task<ActionResult> Verhuis(int id, int rij, int stoel)
    {
        _logger.LogInformation("PUT /tickets/verhuis/{Id}/{Rij}/{Stoel}", id, rij, stoel);

        Ticket? ticket = await _uow.TicketRepository.GetGeldigByIdAsync(id);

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

        if (await _uow.TicketRepository.IsPlaatsBezetAsync(ticket.ConcertId, rij, stoel, id))
        {
            return Geweigerd($"Rij {rij} stoel {stoel} is al verkocht.");
        }

        await _uow.TicketRepository.VerhuisAsync(id, rij, stoel);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("rij/{rij}")]
    public async Task<ActionResult<List<TicketDto>>> GetPerRij(int rij)
    {
        _logger.LogInformation("GET /tickets/rij/{Rij}", rij);

        return Ok((await _uow.TicketRepository.GetByRijAsync(rij)).Adapt<List<TicketDto>>());
    }

    [HttpGet("tellen/rij/{rij}")]
    public async Task<ActionResult> CountPerRij(int rij)
    {
        _logger.LogInformation("GET /tickets/tellen/rij/{Rij}", rij);

        int count = await _uow.TicketRepository.CountByRijAsync(rij);

        return Ok(new { count });
    }

    [HttpGet("prijs/gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET /tickets/prijs/gemiddelde");

        double gemiddelde = await _uow.TicketRepository.GetGemiddeldePrijsAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("sorteren/prijs")]
    public async Task<ActionResult<List<TicketDto>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /tickets/sorteren/prijs, descending: {Descending}", descending);

        return Ok((await _uow.TicketRepository.GetSortedByPrijsAsync(descending)).Adapt<List<TicketDto>>());
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<TicketDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET /tickets/{Id}/details", id);

        Ticket? ticket = await _uow.TicketRepository.GetGeldigTicketMetConcertAsync(id);

        if (ticket == null)
        {
            return NietGevonden(id);
        }

        return Ok(ticket.Adapt<TicketDetailsDto>());
    }

    // plaats: waar het ticket in de body staat. "" bij één ticket, "[1]." bij het tweede van een groep
    private async Task ControleerTicketAsync(TicketCreateDto dto, int[] concertIds, string plaats)
    {
        if (!concertIds.Contains(dto.ConcertId))
        {
            ModelState.AddModelError(plaats + nameof(dto.ConcertId), $"We vonden geen concert met Id {dto.ConcertId}.");
        }
        else if (await _uow.TicketRepository.IsPlaatsBezetAsync(dto.ConcertId, dto.Rij, dto.Stoel, 0))
        {
            ModelState.AddModelError(plaats + nameof(dto.Stoel), $"Rij {dto.Rij} stoel {dto.Stoel} is al verkocht.");
        }
    }

    private async Task ControleerGroepAsync(List<TicketCreateDto> dtos)
    {
        if (dtos.Count == 0)
        {
            ModelState.AddModelError("Groep", "Een groep moet minstens één ticket bevatten.");
            return;
        }

        // alle concerten in één query, en niet één query per ticket
        int[] concertIds = await _uow.ConcertRepository.GetExistingIdsAsync();

        // een HashSet neemt dezelfde plaats maar één keer aan: de tweede keer geeft Add false
        HashSet<(int, int, int)> plaatsen = new HashSet<(int, int, int)>();

        for (int i = 0; i < dtos.Count; i++)
        {
            TicketCreateDto dto = dtos[i];

            if (!plaatsen.Add((dto.ConcertId, dto.Rij, dto.Stoel)))
            {
                ModelState.AddModelError($"[{i}].Stoel", $"Rij {dto.Rij} stoel {dto.Stoel} komt twee keer voor in deze groep.");
            }

            await ControleerTicketAsync(dto, concertIds, $"[{i}].");
        }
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
