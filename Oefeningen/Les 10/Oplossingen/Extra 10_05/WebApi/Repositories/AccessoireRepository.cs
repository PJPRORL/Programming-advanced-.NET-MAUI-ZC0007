using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class AccessoireRepository : GenericRepository<Accessoire>, IAccessoireRepository
{
    public AccessoireRepository(FietsverhuurContext context) : base(context)
    {
    }

    public async Task<Accessoire?> GetAccessoireMetFietsenAsync(int id)
    {
        return await _context.Accessoires
            .Include(x => x.FietsAccessoires!)
                .ThenInclude(fa => fa.Fiets)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
