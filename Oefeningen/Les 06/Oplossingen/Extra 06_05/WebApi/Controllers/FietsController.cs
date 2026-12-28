using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("fietsen")]
public class FietsController : ControllerBase
{
    private readonly IFietsRepository _fietsRepository;
    private readonly IVerhuringRepository _verhuringRepository;
    private readonly IFietsAccessoireRepository _fietsAccessoireRepository;
    private readonly ILogger<FietsController> _logger;

    public FietsController(
        IFietsRepository fietsRepository,
        IVerhuringRepository verhuringRepository,
        IFietsAccessoireRepository fietsAccessoireRepository,
        ILogger<FietsController> logger)
    {
        _fietsRepository = fietsRepository;
        _verhuringRepository = verhuringRepository;
        _fietsAccessoireRepository = fietsAccessoireRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Fiets>>> GetAlle()
    {
        _logger.LogInformation("GET /fietsen");

        return Ok(await _fietsRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Fiets>> GetById(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}", id);

        Fiets? fiets = await _fietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        return Ok(fiets);
    }

    [HttpPost]
    public async Task<ActionResult<Fiets>> VoegToe(Fiets fiets)
    {
        _logger.LogInformation("POST /fietsen");

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        Fiets nieuw = await _fietsRepository.CreateAsync(fiets);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Fiets fiets)
    {
        _logger.LogInformation("PUT /fietsen/{Id}", id);

        Fiets? bestaand = await _fietsRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            return NietGevonden(id);
        }

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        // Update raakt IsBeschikbaar niet aan
        await _fietsRepository.UpdateAsync(id, fiets);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /fietsen/{Id}", id);

        Fiets? fiets = await _fietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            _logger.LogError("Geen fiets om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (!fiets.IsBeschikbaar)
        {
            return Geweigerd("Een verhuurde fiets kan je niet uit de vloot halen.");
        }

        if (await _fietsAccessoireRepository.HeeftKoppelingenAsync(id))
        {
            return Geweigerd("Deze fiets heeft nog accessoires.");
        }

        await _fietsRepository.DeleteAsync(id);

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public async Task<ActionResult<Fiets>> Vervang(int id, Fiets fiets)
    {
        _logger.LogInformation("PUT /fietsen/vervang/{Id}", id);

        Fiets? oud = await _fietsRepository.GetByIdAsync(id);

        if (oud == null)
        {
            return NietGevonden(id);
        }

        if (!oud.IsBeschikbaar)
        {
            return Geweigerd("Een verhuurde fiets kan je niet uit de vloot halen.");
        }

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        // toevoegen, de koppelingen verhuizen, en dan pas verwijderen
        Fiets nieuw = await _fietsRepository.CreateAsync(fiets);
        await _fietsAccessoireRepository.VerplaatsAsync(id, nieuw.Id);
        await _fietsRepository.DeleteAsync(id);

        // na de laatste SaveChanges: EF Core hing de koppelingen er zelf aan
        nieuw.FietsAccessoires = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("verhuur/{id}")]
    public async Task<ActionResult> Verhuur(int id)
    {
        _logger.LogInformation("PUT /fietsen/verhuur/{Id}", id);

        Fiets? fiets = await _fietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        if (!fiets.IsBeschikbaar)
        {
            return Geweigerd("Deze fiets is al verhuurd.");
        }

        await _fietsRepository.SetBeschikbaarAsync(id, false);
        await _verhuringRepository.CreateAsync(new Verhuring { Actie = "verhuurd", FietsId = id });

        return NoContent();
    }

    [HttpPut("terug/{id}")]
    public async Task<ActionResult> BrengTerug(int id)
    {
        _logger.LogInformation("PUT /fietsen/terug/{Id}", id);

        Fiets? fiets = await _fietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        if (fiets.IsBeschikbaar)
        {
            return Geweigerd("Deze fiets is niet verhuurd.");
        }

        await _fietsRepository.SetBeschikbaarAsync(id, true);
        await _verhuringRepository.CreateAsync(new Verhuring { Actie = "teruggebracht", FietsId = id });

        return NoContent();
    }

    [HttpGet("verhuringen")]
    public async Task<ActionResult<List<Verhuring>>> GetVerhuringen()
    {
        _logger.LogInformation("GET /fietsen/verhuringen");

        return Ok(await _verhuringRepository.GetAllAsync());
    }

    [HttpGet("beschikbaar")]
    public async Task<ActionResult<List<Fiets>>> GetBeschikbaar()
    {
        _logger.LogInformation("GET /fietsen/beschikbaar");

        return Ok(await _fietsRepository.GetBeschikbaarAsync());
    }

    [HttpGet("types")]
    public async Task<ActionResult<List<string>>> GetTypes()
    {
        _logger.LogInformation("GET /fietsen/types");

        return Ok(await _fietsRepository.GetTypesAsync());
    }

    [HttpGet("sorteren/prijs")]
    public async Task<ActionResult<List<Fiets>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /fietsen/sorteren/prijs, descending: {Descending}", descending);

        return Ok(await _fietsRepository.GetSortedByPrijsAsync(descending));
    }

    [HttpGet("tellen/beschikbaar")]
    public async Task<ActionResult> CountBeschikbaar()
    {
        _logger.LogInformation("GET /fietsen/tellen/beschikbaar");

        int count = await _fietsRepository.CountBeschikbaarAsync();

        return Ok(new { count });
    }

    [HttpGet("prijs/gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET /fietsen/prijs/gemiddelde");

        double gemiddelde = await _fietsRepository.GetGemiddeldePrijsAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("prijs/grenzen")]
    public async Task<ActionResult> GetGrenzen()
    {
        _logger.LogInformation("GET /fietsen/prijs/grenzen");

        return Ok(new
        {
            laagste = await _fietsRepository.GetLaagstePrijsAsync(),
            hoogste = await _fietsRepository.GetHoogstePrijsAsync()
        });
    }

    [HttpGet("{id}/verhuringen/tellen")]
    public async Task<ActionResult> CountVerhuringen(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}/verhuringen/tellen", id);

        int count = await _verhuringRepository.CountByFietsAsync(id);

        return Ok(new { count });
    }

    [HttpGet("{id}/accessoires")]
    public async Task<ActionResult<List<FietsAccessoire>>> GetAccessoires(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}/accessoires", id);

        return Ok(await _fietsAccessoireRepository.GetByFietsIdAsync(id));
    }

    [HttpGet("{id}/uitrustingsprijs")]
    public async Task<ActionResult> GetUitrustingsPrijs(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}/uitrustingsprijs", id);

        double totaalPrijs = await _fietsAccessoireRepository.GetUitrustingsPrijsAsync(id);

        return Ok(new { totaalPrijs });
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
