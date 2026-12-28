using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryFilmRepository : IFilmRepository
{
    private readonly List<Film> _films = new List<Film>
    {
        new Film { Id = 1, Titel = "The Shawshank Redemption", Regisseur = "Frank Darabont", Genre = "Drama", Speelduur = 142 },
        new Film { Id = 2, Titel = "Inception", Regisseur = "Christopher Nolan", Genre = "Sci-Fi", Speelduur = 148 },
        new Film { Id = 3, Titel = "De Ontdekking van de Hemel", Regisseur = "Jeroen Krabbé", Genre = "Drama", Speelduur = 165 },
        new Film { Id = 4, Titel = "Interstellar", Regisseur = "Christopher Nolan", Genre = "Sci-Fi", Speelduur = 169 },
        new Film { Id = 5, Titel = "De Avonturen van Pi", Regisseur = "Ang Lee", Genre = "Avontuur", Speelduur = 127 }
    };

    public List<Film> GetAll()
    {
        return _films;
    }

    public Film? GetById(int id)
    {
        return _films.FirstOrDefault(x => x.Id == id);
    }

    public List<Film>? GetByGenre(string genre)
    {
        return _films
            .Where(x => x.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
