using Microsoft.AspNetCore.Mvc;

namespace PakketApi;

[ApiController]
[Route("api/pakketten")]
public class PakkettenController : ControllerBase
{
    private readonly IPakketRepository _pakketRepository;

    public PakkettenController(IPakketRepository pakketRepository)
    {
        _pakketRepository = pakketRepository;
    }

    [HttpGet("{id}/status")]
    public async Task<ActionResult<string>> GetStatus(int id)
    {
        Pakket? pakket = await _pakketRepository.ZoekOpIdAsync(id);

        if (pakket == null)
        {
            return NotFound();
        }

        return Ok(pakket.Status);
    }
}
