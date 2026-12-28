using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("bestellingen")]
public class BestellingController : ControllerBase
{
    private readonly IBestellingRepository _bestellingRepository;

    public BestellingController(IBestellingRepository bestellingRepository)
    {
        _bestellingRepository = bestellingRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Bestelling>>> GetBestellingen()
    {
        return Ok(await _bestellingRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bestelling>> GetBestelling(int id)
    {
        Bestelling? bestelling = await _bestellingRepository.GetByIdAsync(id);

        if (bestelling == null)
        {
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpGet("klant/{klantId}")]
    public async Task<ActionResult<List<Bestelling>>> GetByKlant(int klantId)
    {
        return Ok(await _bestellingRepository.GetByKlantIdAsync(klantId));
    }

    [HttpGet("{id}/orderlijnen")]
    public async Task<ActionResult<List<OrderLijn>>> GetOrderLijnen(int id)
    {
        return Ok(await _bestellingRepository.GetOrderLijnenAsync(id));
    }

    [HttpGet("{id}/prijs")]
    public async Task<ActionResult> GetPrijs(int id)
    {
        double totaalPrijs = await _bestellingRepository.GetTotaalPrijsAsync(id);

        return Ok(new { totaalPrijs });
    }

    [HttpPost]
    public async Task<ActionResult<Bestelling>> PostBestelling(Bestelling bestelling)
    {
        Bestelling nieuw = await _bestellingRepository.CreateAsync(bestelling);

        return CreatedAtAction(nameof(GetBestelling), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> PutBestelling(int id, Bestelling bestelling)
    {
        Bestelling? bestaand = await _bestellingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            return NotFound();
        }

        await _bestellingRepository.UpdateAsync(id, bestelling);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBestelling(int id)
    {
        Bestelling? bestaand = await _bestellingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            return NotFound();
        }

        await _bestellingRepository.DeleteAsync(id);

        return NoContent();
    }
}
