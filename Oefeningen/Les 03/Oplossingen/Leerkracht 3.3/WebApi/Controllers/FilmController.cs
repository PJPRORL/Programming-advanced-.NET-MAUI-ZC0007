using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("films")]
public class FilmController : ControllerBase
{
    private readonly IFilmRepository _filmRepository;

    public FilmController(IFilmRepository filmRepository)
    {
        _filmRepository = filmRepository;
    }

    [HttpGet]
    public ActionResult<List<Film>> GetFilms()
    {
        return Ok(_filmRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Film> GetFilm(int id)
    {
        Film? film = _filmRepository.GetById(id);

        if (film == null)
        {
            return NotFound();
        }

        return Ok(film);
    }

    [HttpGet("genre/{genre}")]
    public ActionResult<List<Film>> GetFilmsByGenre(string genre)
    {
        // null of een lege lijst wordt allebei []
        List<Film> films = _filmRepository.GetByGenre(genre) ?? new List<Film>();

        return Ok(films);
    }
}
