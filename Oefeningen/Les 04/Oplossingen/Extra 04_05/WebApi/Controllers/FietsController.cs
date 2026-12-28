using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("fietsen")]
public class FietsController : ControllerBase
{
    private readonly FietsverhuurContext _context;
    private readonly ILogger<FietsController> _logger;

    public FietsController(
        FietsverhuurContext context,
        ILogger<FietsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Fiets>> GetAlle()
    {
        _logger.LogInformation("GET /fietsen");

        return Ok(_context.Fietsen.OrderBy(x => x.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Fiets> GetById(int id)
    {
        _logger.LogInformation("GET /fietsen/{Id}", id);

        Fiets? fiets = _context.Fietsen.Find(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        return Ok(fiets);
    }

    [HttpPost]
    public ActionResult<Fiets> VoegToe(Fiets fiets)
    {
        _logger.LogInformation("POST /fietsen");

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        fiets.IsBeschikbaar = true;
        fiets.Id = VolgendFietsId();
        _context.Fietsen.Add(fiets);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = fiets.Id }, fiets);
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Fiets fiets)
    {
        _logger.LogInformation("PUT /fietsen/{Id}", id);

        Fiets? bestaand = _context.Fietsen.Find(id);

        if (bestaand == null)
        {
            return NietGevonden(id);
        }

        string? fout = Controleer(fiets);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        // verhuurd of niet verandert enkel via verhuren en terugbrengen
        bestaand.Type = fiets.Type;
        bestaand.Framemaat = fiets.Framemaat;
        bestaand.PrijsPerDag = fiets.PrijsPerDag;
        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Verwijder(int id)
    {
        _logger.LogInformation("DELETE /fietsen/{Id}", id);

        Fiets? fiets = _context.Fietsen.Find(id);

        if (fiets == null)
        {
            _logger.LogError("Geen fiets om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (!fiets.IsBeschikbaar)
        {
            return Geweigerd("Een verhuurde fiets kan je niet uit de vloot halen.");
        }

        _context.Fietsen.Remove(fiets);
        _context.SaveChanges();

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public ActionResult<Fiets> Vervang(int id, Fiets fiets)
    {
        _logger.LogInformation("PUT /fietsen/vervang/{Id}", id);

        Fiets? oud = _context.Fietsen.Find(id);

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

        fiets.IsBeschikbaar = true;
        fiets.Id = VolgendFietsId();
        _context.Fietsen.Add(fiets);
        _context.Fietsen.Remove(oud);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = fiets.Id }, fiets);
    }

    [HttpPut("verhuur/{id}")]
    public ActionResult Verhuur(int id)
    {
        _logger.LogInformation("PUT /fietsen/verhuur/{Id}", id);

        Fiets? fiets = _context.Fietsen.Find(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        if (!fiets.IsBeschikbaar)
        {
            return Geweigerd("Deze fiets is al verhuurd.");
        }

        fiets.IsBeschikbaar = false;
        Bewaar("verhuurd", id);

        return NoContent();
    }

    [HttpPut("terug/{id}")]
    public ActionResult BrengTerug(int id)
    {
        _logger.LogInformation("PUT /fietsen/terug/{Id}", id);

        Fiets? fiets = _context.Fietsen.Find(id);

        if (fiets == null)
        {
            return NietGevonden(id);
        }

        if (fiets.IsBeschikbaar)
        {
            return Geweigerd("Deze fiets is niet verhuurd.");
        }

        fiets.IsBeschikbaar = true;
        Bewaar("teruggebracht", id);

        return NoContent();
    }

    [HttpGet("verhuringen")]
    public ActionResult<List<Verhuring>> GetVerhuringen()
    {
        _logger.LogInformation("GET /fietsen/verhuringen");

        return Ok(_context.Verhuringen.OrderBy(x => x.Id).ToList());
    }

    // één SaveChanges bewaart de fiets én de verhuring
    private void Bewaar(string actie, int fietsId)
    {
        int volgendId = (_context.Verhuringen.Max(v => (int?)v.Id) ?? 0) + 1;

        _context.Verhuringen.Add(new Verhuring { Id = volgendId, Actie = actie, FietsId = fietsId });
        _context.SaveChanges();
    }

    // het hoogste Id + 1, of 1 in een lege tabel
    private int VolgendFietsId()
    {
        return (_context.Fietsen.Max(f => (int?)f.Id) ?? 0) + 1;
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
