using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryBoekRepository : IBoekRepository
{
    private readonly List<Boek> _boeken = new List<Boek>
    {
        new Boek { Id = 1, Titel = "De Ontdekking van de Hemel", Auteur = "Harry Mulisch", Uitgeverij = "De Arbeiderspers", Jaartal = 1992 },
        new Boek { Id = 2, Titel = "Het Dagboek van Anne Frank", Auteur = "Anne Frank", Uitgeverij = "Contact", Jaartal = 1947 },
        new Boek { Id = 3, Titel = "De Avonturen van Pi", Auteur = "Yann Martel", Uitgeverij = "De Bezige Bij", Jaartal = 2001 }
    };

    public List<Boek> GetAll()
    {
        return _boeken;
    }

    public Boek? GetById(int id)
    {
        return _boeken.FirstOrDefault(x => x.Id == id);
    }

    public Boek Create(Boek boek)
    {
        boek.Id = _boeken.Count == 0 ? 1 : _boeken.Max(x => x.Id) + 1;
        _boeken.Add(boek);

        return boek;
    }
}
