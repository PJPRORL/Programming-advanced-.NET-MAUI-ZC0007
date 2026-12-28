using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.FietsAccessoires;
using WebApi.DTOs.Fietsen;
using WebApi.DTOs.Verhuringen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("fietsen")]
public class FietsController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<FietsController> _logger;

    public FietsController(IUnitOfWork uow, ILogger<FietsController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<FietsDto>>> GetAlle()
    {
        _logger.LogInformation("GET /fietsen");

        return Ok((await _uow.FietsRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<FietsDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FietsDto>> GetById(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}", id);

        Fiets? fiets = await _uow.FietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        return Ok(fiets.Adapt<FietsDto>());
    }

    [HttpPost]
    public async Task<ActionResult<FietsDto>> VoegToe(FietsWriteDto dto)
    {
        _logger.LogInformation("POST /fietsen");

        Fiets fiets = dto.Adapt<Fiets>();

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        int[] ids = await _uow.FietsRepository.GetExistingIdsAsync();
        fiets.Id = ids.DefaultIfEmpty().Max() + 1;
        fiets.IsBeschikbaar = true;
        _uow.FietsRepository.Add(fiets);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = fiets.Id }, fiets.Adapt<FietsDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, FietsWriteDto dto)
    {
        _logger.LogInformation("PUT /fietsen/{Id}", id);

        Fiets? bestaand = await _uow.FietsRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            return NietGevonden(id);
        }

        Fiets fiets = dto.Adapt<Fiets>();

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        // IsBeschikbaar staat niet in de DTO: Adapt raakt het niet aan
        dto.Adapt(bestaand);

        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /fietsen/{Id}", id);

        Fiets? fiets = await _uow.FietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            _logger.LogError("Geen fiets om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (!fiets.IsBeschikbaar)
        {
            return Geweigerd("Een verhuurde fiets kan je niet uit de vloot halen.");
        }

        if (await _uow.FietsAccessoireRepository.HeeftKoppelingenAsync(id))
        {
            return Geweigerd("Deze fiets heeft nog accessoires.");
        }

        _uow.FietsRepository.Delete(fiets);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public async Task<ActionResult<FietsDto>> Vervang(int id, FietsWriteDto dto)
    {
        _logger.LogInformation("PUT /fietsen/vervang/{Id}", id);

        Fiets? oud = await _uow.FietsRepository.GetByIdAsync(id);

        if (oud == null)
        {
            return NietGevonden(id);
        }

        if (!oud.IsBeschikbaar)
        {
            return Geweigerd("Een verhuurde fiets kan je niet uit de vloot halen.");
        }

        Fiets fiets = dto.Adapt<Fiets>();

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        int[] ids = await _uow.FietsRepository.GetExistingIdsAsync();
        fiets.Id = ids.DefaultIfEmpty().Max() + 1;
        fiets.IsBeschikbaar = true;

        // wij kennen het nieuwe Id al: dus kan alles in één keer
        _uow.FietsRepository.Add(fiets);
        await _uow.FietsAccessoireRepository.VerplaatsAsync(id, fiets.Id);
        _uow.FietsRepository.Delete(oud);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = fiets.Id }, fiets.Adapt<FietsDto>());
    }

    [HttpPut("verhuur/{id}")]
    public async Task<ActionResult> Verhuur(int id)
    {
        _logger.LogInformation("PUT /fietsen/verhuur/{Id}", id);

        Fiets? fiets = await _uow.FietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        if (!fiets.IsBeschikbaar)
        {
            return Geweigerd("Deze fiets is al verhuurd.");
        }

        await _uow.FietsRepository.SetBeschikbaarAsync(id, false);
        await NoteerAsync("verhuurd", id);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("terug/{id}")]
    public async Task<ActionResult> BrengTerug(int id)
    {
        _logger.LogInformation("PUT /fietsen/terug/{Id}", id);

        Fiets? fiets = await _uow.FietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        if (fiets.IsBeschikbaar)
        {
            return Geweigerd("Deze fiets is niet verhuurd.");
        }

        await _uow.FietsRepository.SetBeschikbaarAsync(id, true);
        await NoteerAsync("teruggebracht", id);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("verhuringen")]
    public async Task<ActionResult<List<VerhuringDto>>> GetVerhuringen()
    {
        _logger.LogInformation("GET /fietsen/verhuringen");

        return Ok((await _uow.VerhuringRepository.GetHistoriekAsync()).Adapt<List<VerhuringDto>>());
    }

    [HttpGet("beschikbaar")]
    public async Task<ActionResult<List<FietsDto>>> GetBeschikbaar()
    {
        _logger.LogInformation("GET /fietsen/beschikbaar");

        return Ok((await _uow.FietsRepository.GetBeschikbaarAsync()).Adapt<List<FietsDto>>());
    }

    [HttpGet("types")]
    public async Task<ActionResult<List<string>>> GetTypes()
    {
        _logger.LogInformation("GET /fietsen/types");

        return Ok(await _uow.FietsRepository.GetTypesAsync());
    }

    [HttpGet("sorteren/prijs")]
    public async Task<ActionResult<List<FietsDto>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /fietsen/sorteren/prijs, descending: {Descending}", descending);

        return Ok((await _uow.FietsRepository.GetSortedByPrijsAsync(descending)).Adapt<List<FietsDto>>());
    }

    [HttpGet("tellen/beschikbaar")]
    public async Task<ActionResult> CountBeschikbaar()
    {
        _logger.LogInformation("GET /fietsen/tellen/beschikbaar");

        int count = await _uow.FietsRepository.CountBeschikbaarAsync();

        return Ok(new { count });
    }

    [HttpGet("prijs/gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET /fietsen/prijs/gemiddelde");

        double gemiddelde = await _uow.FietsRepository.GetGemiddeldePrijsAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("prijs/grenzen")]
    public async Task<ActionResult> GetGrenzen()
    {
        _logger.LogInformation("GET /fietsen/prijs/grenzen");

        return Ok(new
        {
            laagste = await _uow.FietsRepository.GetLaagstePrijsAsync(),
            hoogste = await _uow.FietsRepository.GetHoogstePrijsAsync()
        });
    }

    [HttpGet("{id}/verhuringen/tellen")]
    public async Task<ActionResult> CountVerhuringen(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}/verhuringen/tellen", id);

        int count = await _uow.VerhuringRepository.CountByFietsAsync(id);

        return Ok(new { count });
    }

    [HttpGet("{id}/accessoires")]
    public async Task<ActionResult<List<FietsAccessoireDto>>> GetAccessoires(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}/accessoires", id);

        return Ok((await _uow.FietsAccessoireRepository.GetByFietsIdAsync(id)).Adapt<List<FietsAccessoireDto>>());
    }

    [HttpGet("{id}/uitrustingsprijs")]
    public async Task<ActionResult> GetUitrustingsPrijs(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}/uitrustingsprijs", id);

        double totaalPrijs = await _uow.FietsAccessoireRepository.GetUitrustingsPrijsAsync(id);

        return Ok(new { totaalPrijs });
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<FietsDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}/details", id);

        Fiets? fiets = await _uow.FietsRepository.GetFietsMetUitrustingAsync(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        return Ok(fiets.Adapt<FietsDetailsDto>());
    }

    // klaarzetten: de verhuring gaat mee met de volgende SaveChangesAsync
    private async Task NoteerAsync(string actie, int fietsId)
    {
        int[] ids = await _uow.VerhuringRepository.GetExistingIdsAsync();

        _uow.VerhuringRepository.Add(new Verhuring
        {
            Id = ids.DefaultIfEmpty().Max() + 1,
            Actie = actie,
            FietsId = fietsId
        });
    }

    // loggen en antwoorden op één plaats
    private NotFoundResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen fiets met Id {Id}", id);
        return NotFound();
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }

    private string? Controleer(Fiets fiets)
    {
        if (string.IsNullOrWhiteSpace(fiets.Type))
        {
            return "Een fiets moet een type hebben.";
        }

        if (fiets.Type.Length > 30)
        {
            return "Het type mag hoogstens 30 tekens lang zijn.";
        }

        if (fiets.Framemaat < 44 || fiets.Framemaat > 62)
        {
            return "De framemaat moet tussen 44 en 62 liggen.";
        }

        if (fiets.PrijsPerDag <= 0)
        {
            return "De prijs per dag moet groter zijn dan 0.";
        }

        return null;
    }
}
