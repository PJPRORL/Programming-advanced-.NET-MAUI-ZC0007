using WebApi.Models;

namespace WebApi.Repositories;

public interface IOpleidingRepository
{
    List<Cursus> GetCursussen();
    Cursus? GetCursusById(int id);
    Deelnemer? GetDeelnemerById(int id);
    Inschrijving SchrijfIn(Deelnemer deelnemer, Cursus cursus, int aantalPlaatsen);
}
