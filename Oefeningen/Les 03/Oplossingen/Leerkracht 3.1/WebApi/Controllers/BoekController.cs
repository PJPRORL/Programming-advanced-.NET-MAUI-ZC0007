using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("boeken")]
public class BoekController : ControllerBase
{
    private readonly IBoekRepository _boekRepository;

    public BoekController(IBoekRepository boekRepository)
    {
        _boekRepository = boekRepository;
    }

    [HttpGet]
    public ActionResult<List<Boek>> GetBoeken()
    {
        return Ok(_boekRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Boek> GetBoek(int id)
    {
        Boek? boek = _boekRepository.GetById(id);

        if (boek == null)
        {
            return NotFound();
        }

        return Ok(boek);
    }
}
