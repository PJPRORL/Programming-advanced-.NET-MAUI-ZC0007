using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("films")]
public class FilmController : ControllerBase
{
    private readonly FilmCatalogusContext _context;

    public FilmController(FilmCatalogusContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<List<Film>> GetFilms()
    {
        return Ok(_context.Films.OrderBy(f => f.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Film> GetFilm(int id)
    {
        Film? film = _context.Films.Find(id);

        if (film == null)
        {
            return NotFound();
        }

        return Ok(film);
    }

    [HttpGet("genre/{genre}")]
    public ActionResult<List<Film>> GetFilmsByGenre(string genre)
    {
        // ToLower() aan beide kanten: dat kan de database uitvoeren
        List<Film> films = _context.Films
            .Where(f => f.Genre.ToLower() == genre.ToLower())
            .OrderBy(f => f.Id)
            .ToList();

        return Ok(films);
    }
}
