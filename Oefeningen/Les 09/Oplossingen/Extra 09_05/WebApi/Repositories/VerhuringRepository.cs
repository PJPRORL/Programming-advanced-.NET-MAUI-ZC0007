using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class VerhuringRepository : GenericRepository<Verhuring>, IVerhuringRepository
{
    public VerhuringRepository(FietsverhuurContext context) : base(context)
    {
    }

    public async Task<int> CountByFietsAsync(int fietsId)
    {
        return await _context.Verhuringen.CountAsync(x => x.FietsId == fietsId);
    }

    public async Task<List<Verhuring>> GetHistoriekAsync()
    {
        return await _context.Verhuringen
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}
