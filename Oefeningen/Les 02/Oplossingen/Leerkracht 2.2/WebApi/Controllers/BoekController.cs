using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("boeken")]
public class BoekController : ControllerBase
{
    // static: de lijst blijft bestaan tussen twee verzoeken
    private static List<Boek> _boeken = new List<Boek>
    {
        new Boek { Id = 1, Titel = "De Ontdekking van de Hemel", Auteur = "Harry Mulisch", Uitgeverij = "De Arbeiderspers", Jaartal = 1992 },
        new Boek { Id = 2, Titel = "Het Dagboek van Anne Frank", Auteur = "Anne Frank", Uitgeverij = "Contact", Jaartal = 1947 },
        new Boek { Id = 3, Titel = "De Avonturen van Pi", Auteur = "Yann Martel", Uitgeverij = "De Bezige Bij", Jaartal = 2001 }
    };

    [HttpGet]
    public ActionResult<List<Boek>> GetBoeken()
    {
        return Ok(_boeken);
    }

    [HttpGet("{id}")]
    public ActionResult<Boek> GetBoek(int id)
    {
        Boek? boek = _boeken.FirstOrDefault(b => b.Id == id);

        if (boek == null)
        {
            return NotFound();
        }

        return Ok(boek);
    }

    [HttpPost]
    public ActionResult<Boek> PostBoek(Boek boek)
    {
        // het hoogste Id + 1, of 1 als de lijst leeg is
        boek.Id = _boeken.Count == 0 ? 1 : _boeken.Max(b => b.Id) + 1;

        _boeken.Add(boek);

        return CreatedAtAction(nameof(GetBoek), new { id = boek.Id }, boek);
    }
}
