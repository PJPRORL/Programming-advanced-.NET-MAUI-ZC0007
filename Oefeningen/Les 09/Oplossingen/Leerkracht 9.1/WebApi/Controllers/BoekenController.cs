using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Boeken;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/boeken")]
public class BoekenController : ControllerBase
{
    private readonly IBoekRepository _boekRepository;
    private readonly ILogger<BoekenController> _logger;

    public BoekenController(IBoekRepository boekRepository, ILogger<BoekenController> logger)
    {
        _boekRepository = boekRepository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<BoekDto>> GetAlle()
    {
        _logger.LogInformation("GET /api/boeken");

        // Adapt kopieert elke property met dezelfde naam
        return Ok(_boekRepository.GetAll().Adapt<List<BoekDto>>());
    }

    [HttpGet("{id}")]
    public ActionResult<BoekDto> GetById(int id)
    {
        _logger.LogInformation("GET /api/boeken/{Id}", id);

        Boek? boek = _boekRepository.GetById(id);

        if (boek == null)
        {
            _logger.LogWarning("Geen boek met Id {Id}", id);
            return NotFound();
        }

        return Ok(boek.Adapt<BoekDto>());
    }
}
