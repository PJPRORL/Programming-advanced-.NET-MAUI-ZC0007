using Microsoft.AspNetCore.Mvc;
using ExamenNovember.Models;
using ExamenNovember.Repositories;

namespace ExamenNovember.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentRepository _studentRepository;
    private readonly IKlasRepository _klasRepository;
    private readonly ILogger<StudentController> _logger;

    public StudentController(
        IStudentRepository studentRepository,
        IKlasRepository klasRepository,
        ILogger<StudentController> logger)
    {
        _studentRepository = studentRepository;
        _klasRepository = klasRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Student>>> GetAlle()
    {
        _logger.LogInformation("GET api/Student");

        return Ok(await _studentRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetById(int id)
    {
        _logger.LogInformation("GET api/Student/{Id}", id);

        Student? student = await _studentRepository.GetByIdAsync(id);

        if (student == null)
        {
            return NietGevonden(id);
        }

        return Ok(student);
    }

    [HttpGet("naam/{naam}")]
    public async Task<ActionResult<List<Student>>> GetByNaam(string naam)
    {
        _logger.LogInformation("GET api/Student/naam/{Naam}", naam);

        return Ok(await _studentRepository.GetByNaamAsync(naam));
    }

    [HttpPost]
    public async Task<ActionResult<Student>> VoegToe(Student student)
    {
        _logger.LogInformation("POST api/Student");

        if (await _klasRepository.GetByIdAsync(student.KlasId) == null)
        {
            _logger.LogWarning("Geen klas met Id {Id}", student.KlasId);
            return BadRequest($"We vonden geen klas met Id {student.KlasId}.");
        }

        Student nieuw = await _studentRepository.CreateAsync(student);

        // we haalden de klas net op, en EF Core hing ze eraan: dat hoort niet in het antwoord
        nieuw.Klas = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Student student)
    {
        _logger.LogInformation("PUT api/Student/{Id}", id);

        if (await _studentRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        if (await _klasRepository.GetByIdAsync(student.KlasId) == null)
        {
            _logger.LogWarning("Geen klas met Id {Id}", student.KlasId);
            return BadRequest($"We vonden geen klas met Id {student.KlasId}.");
        }

        await _studentRepository.UpdateAsync(id, student);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Student/{Id}", id);

        if (await _studentRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _studentRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen student met Id {Id}", id);
        return NotFound($"We vonden geen student met Id {id}.");
    }
}
