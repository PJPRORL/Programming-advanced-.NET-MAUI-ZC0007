using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/producten")]
public class ProductController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ProductController> _logger;

    public ProductController(IUnitOfWork uow, ILogger<ProductController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAlle()
    {
        _logger.LogInformation("GET /api/producten");

        return Ok((await _uow.ProductRepository.GetAllAsync()).OrderBy(x => x.Id));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        _logger.LogInformation("GET /api/producten/{Id}", id);

        Product? product = await _uow.ProductRepository.GetByIdAsync(id);

        if (product == null)
        {
            _logger.LogWarning("Geen product met Id {Id}", id);
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> VoegToe(Product product)
    {
        product.Id = 0;

        _uow.ProductRepository.Add(product);
        await _uow.SaveChangesAsync();

        _logger.LogInformation("Product aangemaakt met Id {Id}", product.Id);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Product product)
    {
        _logger.LogInformation("PUT /api/producten/{Id}", id);

        if (!await _uow.ProductRepository.ExistsAsync(id))
        {
            _logger.LogWarning("Geen product met Id {Id}", id);
            return NotFound();
        }

        product.Id = id;
        _uow.ProductRepository.Update(product);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /api/producten/{Id}", id);

        Product? product = await _uow.ProductRepository.GetByIdAsync(id);

        if (product == null)
        {
            _logger.LogError("Geen product om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        _uow.ProductRepository.Delete(product);
        await _uow.SaveChangesAsync();

        return NoContent();
    }
}
