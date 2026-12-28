using ExamenMuziekschool.Models;

namespace ExamenMuziekschool.Repositories;

public interface IInstrumentRepository
{
    Task<List<Instrument>> GetAllAsync();
    Task<Instrument?> GetByIdAsync(int id);
    Task<Instrument> CreateAsync(Instrument instrument);
    Task UpdateAsync(int id, Instrument instrument);
    Task DeleteAsync(int id);
    Task<bool> HeeftLeerlingenAsync(int id);
}
