using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FietsController : ControllerBase
{
    private readonly IFietsRepository _fietsRepository;
    private readonly IVerhuringRepository _verhuringRepository;
    private readonly ILogger<FietsController> _logger;

    public FietsController(
        IFietsRepository fietsRepository,
        IVerhuringRepository verhuringRepository,
        ILogger<FietsController> logger)
    {
        _fietsRepository = fietsRepository;
        _verhuringRepository = verhuringRepository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Fiets>> GetAlle()
    {
        _logger.LogInformation("GET api/fiets");

        return Ok(_fietsRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Fiets> GetById(int id)
    {
        _logger.LogInformation("GET api/fiets/{Id}", id);

        Fiets? fiets = _fietsRepository.GetById(id);

        if (fiets == null)
        {
            return NietGevonden($"We vonden geen fiets met Id {id}.");
        }

        return Ok(fiets);
    }

    [HttpPost]
    public ActionResult<Fiets> VoegToe(Fiets fiets)
    {
        _logger.LogInformation("POST api/fiets");

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        fiets.IsBeschikbaar = true;
        Fiets nieuw = _fietsRepository.Create(fiets);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Fiets fiets)
    {
        _logger.LogInformation("PUT api/fiets/{Id}", id);

        Fiets? bestaand = _fietsRepository.GetById(id);

        if (bestaand == null)
        {
            return NietGevonden($"Kan geen fiets bijwerken met Id {id}, omdat deze niet bestaat.");
        }

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        // verhuurd of niet verandert enkel via verhuren en terugbrengen
        fiets.IsBeschikbaar = bestaand.IsBeschikbaar;
        _fietsRepository.Update(id, fiets);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/fiets/{Id}", id);

        Fiets? fiets = _fietsRepository.GetById(id);

        if (fiets == null)
        {
            return NietGevonden($"Kan fiets met Id {id} niet verwijderen, omdat deze niet gevonden is.");
        }

        if (!fiets.IsBeschikbaar)
        {
            return Geweigerd("Een verhuurde fiets kan je niet uit de vloot halen.");
        }

        _fietsRepository.Delete(id);

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public ActionResult<Fiets> Vervang(int id, Fiets fiets)
    {
        _logger.LogInformation("PUT api/fiets/vervang/{Id}", id);

        Fiets? oud = _fietsRepository.GetById(id);

        if (oud == null)
        {
            return NietGevonden($"Kan fiets met Id {id} niet vervangen, omdat deze niet gevonden is.");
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

        fiets.IsBeschikbaar = true;
        Fiets nieuw = _fietsRepository.Create(fiets);
        _fietsRepository.Delete(id);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("verhuur/{id}")]
    public ActionResult Verhuur(int id)
    {
        _logger.LogInformation("PUT api/fiets/verhuur/{Id}", id);

        Fiets? fiets = _fietsRepository.GetById(id);

        if (fiets == null)
        {
            return NietGevonden($"We vonden geen fiets met Id {id}.");
        }

        if (!fiets.IsBeschikbaar)
        {
            return Geweigerd("Deze fiets is al verhuurd.");
        }

        fiets.IsBeschikbaar = false;
        _fietsRepository.Update(id, fiets);
        _verhuringRepository.Create(new Verhuring { Actie = "verhuurd", FietsId = id });

        return NoContent();
    }

    [HttpPut("terug/{id}")]
    public ActionResult BrengTerug(int id)
    {
        _logger.LogInformation("PUT api/fiets/terug/{Id}", id);

        Fiets? fiets = _fietsRepository.GetById(id);

        if (fiets == null)
        {
            return NietGevonden($"We vonden geen fiets met Id {id}.");
        }

        if (fiets.IsBeschikbaar)
        {
            return Geweigerd("Deze fiets is niet verhuurd.");
        }

        fiets.IsBeschikbaar = true;
        _fietsRepository.Update(id, fiets);
        _verhuringRepository.Create(new Verhuring { Actie = "teruggebracht", FietsId = id });

        return NoContent();
    }

    [HttpGet("verhuringen")]
    public ActionResult<List<Verhuring>> GetVerhuringen()
    {
        _logger.LogInformation("GET api/fiets/verhuringen");

        return Ok(_verhuringRepository.GetAll());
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

    private string? Controleer(Fiets fiets)
    {
        if (string.IsNullOrWhiteSpace(fiets.Type))
        {
            return "Een fiets moet een type hebben.";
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
