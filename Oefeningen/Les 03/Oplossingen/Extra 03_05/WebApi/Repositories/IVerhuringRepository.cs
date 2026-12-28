using WebApi.Models;

namespace WebApi.Repositories;

public interface IVerhuringRepository
{
    void Create(Verhuring verhuring);
    List<Verhuring> GetAll();
}
