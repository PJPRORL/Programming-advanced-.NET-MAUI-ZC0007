using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class VerhuringRepository : IVerhuringRepository
{
    private readonly FietsverhuurContext _context;

    public VerhuringRepository(FietsverhuurContext context)
    {
        _context = context;
    }

    public async Task<Verhuring> CreateAsync(Verhuring verhuring)
    {
        verhuring.Id = (await _context.Verhuringen.MaxAsync(x => (int?)x.Id) ?? 0) + 1;

        _context.Verhuringen.Add(verhuring);
        await _context.SaveChangesAsync();

        return verhuring;
    }

    public async Task<List<Verhuring>> GetAllAsync()
    {
        return await _context.Verhuringen
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<int> CountByFietsAsync(int fietsId)
    {
        return await _context.Verhuringen.CountAsync(x => x.FietsId == fietsId);
    }
}
