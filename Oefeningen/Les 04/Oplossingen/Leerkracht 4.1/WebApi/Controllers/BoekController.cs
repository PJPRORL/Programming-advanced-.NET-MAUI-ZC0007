using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("boeken")]
public class BoekController : ControllerBase
{
    private readonly BoekCatalogusContext _context;

    public BoekController(BoekCatalogusContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<List<Boek>> GetBoeken()
    {
        return Ok(_context.Boeken.ToList());
    }
}
