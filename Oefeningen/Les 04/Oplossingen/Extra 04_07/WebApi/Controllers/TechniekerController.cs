using Microsoft.AspNetCore.Mvc;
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
    public ActionResult<List<Technieker>> GetTechniekers()
    {
        return Ok(_context.Techniekers.OrderBy(t => t.Id).ToList());
    }
}
