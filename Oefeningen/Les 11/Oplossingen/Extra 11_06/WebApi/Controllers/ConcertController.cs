using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.Configuration;
using WebApi.DTOs.Concerten;
using WebApi.DTOs.Tickets;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("concerten")]
public class ConcertController : ControllerBase
{
    private const int Zaalcapaciteit = 600;

    private readonly IUnitOfWork _uow;
    private readonly IPlaatsService _plaatsService;
    private readonly ILogger<ConcertController> _logger;

    public ConcertController(IUnitOfWork uow, IPlaatsService plaatsService, ILogger<ConcertController> logger)
    {
        _uow = uow;
        _plaatsService = plaatsService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<ConcertDto>>> GetAlle()
    {
        _logger.LogInformation("GET /concerten");

        return Ok((await _uow.ConcertRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<ConcertDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ConcertDto>> GetById(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}", id);

        Concert? concert = await _uow.ConcertRepository.GetByIdAsync(id);

        if (concert == null)
        {
            return NietGevonden(id);
        }

        return Ok(concert.Adapt<ConcertDto>());
    }

    [HttpPost]
    public async Task<ActionResult<ConcertDto>> VoegToe(ConcertCreateDto dto)
    {
        _logger.LogInformation("POST /concerten");

        ControleerDatum(dto);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Concert concert = dto.Adapt<Concert>();

        int[] ids = await _uow.ConcertRepository.GetExistingIdsAsync();
        concert.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.ConcertRepository.Add(concert);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = concert.Id }, concert.Adapt<ConcertDto>());
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /concerten/{Id}", id);

        Concert? concert = await _uow.ConcertRepository.GetByIdAsync(id);

        if (concert == null)
        {
            _logger.LogError("Geen concert om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (await _uow.ConcertRepository.HeeftTicketsAsync(id))
        {
            return Geweigerd("Dit concert heeft nog tickets.");
        }

        _uow.ConcertRepository.Delete(concert);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/tickets")]
    public async Task<ActionResult<List<TicketDto>>> GetTickets(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/tickets", id);

        return Ok((await _uow.ConcertRepository.GetTicketsAsync(id)).Adapt<List<TicketDto>>());
    }

    [HttpGet("{id}/opbrengst")]
    public async Task<ActionResult> GetOpbrengst(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/opbrengst", id);

        double opbrengst = await _uow.ConcertRepository.GetOpbrengstAsync(id);

        return Ok(new { opbrengst });
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<ConcertDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/details", id);

        Concert? concert = await _uow.ConcertRepository.GetConcertMetTicketsAsync(id);

        if (concert == null)
        {
            return NietGevonden(id);
        }

        return Ok(concert.Adapt<ConcertDetailsDto>());
    }

    [HttpGet("jaar/{jaar}")]
    public async Task<ActionResult<JaarOverzichtDto>> GetPerJaar(int jaar)
    {
        _logger.LogInformation("GET /concerten/jaar/{Jaar}", jaar);

        List<Concert> concerten = await _uow.ConcertRepository.GetConcertenVanJaarAsync(jaar);

        // alle tickets van alle concerten in één lijst
        List<Ticket> tickets = concerten.SelectMany(c => c.Tickets!).ToList();

        return Ok(new JaarOverzichtDto
        {
            Jaar = jaar,
            AantalConcerten = concerten.Count,
            Opbrengst = MapperProfile.Opbrengst(tickets),
            Tickets = tickets.Adapt<List<JaarTicketDto>>()
        });
    }

    private NotFoundResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen concert met Id {Id}", id);
        return NotFound();
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }

    // een DateTime is nooit leeg: zonder datum is het 1 januari van het jaar 1
    private void ControleerDatum(ConcertCreateDto? dto)
    {
        if (dto != null && dto.Datum == default)
        {
            ModelState.AddModelError(nameof(dto.Datum), "Een concert moet een datum hebben.");
        }
    }

    [HttpGet("{id}/plaatsen/{aantal}")]
    public async Task<ActionResult<PlaatsResultaat>> GetPlaatsen(int id, int aantal)
    {
        _logger.LogInformation("GET /concerten/{Id}/plaatsen/{Aantal}", id, aantal);

        if (!await _uow.ConcertRepository.ExistsAsync(id))
        {
            return NietGevonden(id);
        }

        if (aantal <= 0)
        {
            _logger.LogWarning("Ongeldig aantal plaatsen: {Aantal}", aantal);
            return BadRequest("Vraag minstens één plaats.");
        }

        return Ok(await _plaatsService.BeoordeelAsync(id, Zaalcapaciteit, aantal));
    }
}
