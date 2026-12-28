using ExamenKookatelier.Models;

namespace ExamenKookatelier.Repositories;

public interface IDeelnemerRepository
{
    Task<List<Deelnemer>> GetAllAsync();
    Task<Deelnemer?> GetByIdAsync(int id);
    Task<Deelnemer> CreateAsync(Deelnemer deelnemer);
    Task UpdateAsync(int id, Deelnemer deelnemer);
    Task DeleteAsync(int id);
    Task<List<Deelnemer>> GetByNaamAsync(string naam);
}
