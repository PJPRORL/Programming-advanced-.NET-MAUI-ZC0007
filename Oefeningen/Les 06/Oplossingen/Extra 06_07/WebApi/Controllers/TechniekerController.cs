using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("techniekers")]
public class TechniekerController : ControllerBase
{
    private readonly HerstelplaatsContext _context;

    public TechniekerController(HerstelplaatsContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Technieker>>> GetTechniekers()
    {
        return Ok(await _context.Techniekers.OrderBy(t => t.Id).ToListAsync());
    }
}
