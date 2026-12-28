using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/laptops")]
public class LaptopController : ControllerBase
{
    private readonly ILaptopRepository _laptopRepository;
    private readonly ILogger<LaptopController> _logger;

    public LaptopController(ILaptopRepository laptopRepository, ILogger<LaptopController> logger)
    {
        _laptopRepository = laptopRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Laptop>>> GetAlle()
    {
        _logger.LogInformation("GET /api/laptops");

        // geërfd van GenericRepository
        return Ok((await _laptopRepository.GetAllAsync()).OrderBy(l => l.Id));
    }

    [HttpGet("merk/{merk}")]
    public async Task<ActionResult<List<Laptop>>> GetPerMerk(string merk)
    {
        _logger.LogInformation("GET /api/laptops/merk/{Merk}", merk);

        return Ok(await _laptopRepository.GetLaptopsByMerkAsync(merk));
    }

    [HttpGet("ram/{ramInGB}")]
    public async Task<ActionResult<List<Laptop>>> GetPerRam(int ramInGB)
    {
        _logger.LogInformation("GET /api/laptops/ram/{Ram}", ramInGB);

        return Ok(await _laptopRepository.GetLaptopsByRamInGBAsync(ramInGB));
    }

    [HttpGet("sorteren/prijs")]
    public async Task<ActionResult<List<Laptop>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /api/laptops/sorteren/prijs, descending: {Descending}", descending);

        return Ok(await _laptopRepository.GetLaptopsSortedByPrijsAsync(descending));
    }

    [HttpGet("tellen/merk/{merk}")]
    public async Task<ActionResult> CountPerMerk(string merk)
    {
        _logger.LogInformation("GET /api/laptops/tellen/merk/{Merk}", merk);

        int count = await _laptopRepository.CountLaptopsByMerkAsync(merk);

        return Ok(new { count });
    }
}
