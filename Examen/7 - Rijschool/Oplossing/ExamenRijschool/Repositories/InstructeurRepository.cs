using Microsoft.EntityFrameworkCore;
using ExamenRijschool.Data;
using ExamenRijschool.Models;

namespace ExamenRijschool.Repositories;

public class InstructeurRepository : GenericRepository<Instructeur>, IInstructeurRepository
{
    public InstructeurRepository(RijschoolContext context) : base(context)
    {
    }

    // één query: de instructeur, zijn leerlingen, en zijn voertuigen via de tussentabel
    public async Task<Instructeur?> GetMetDetailsAsync(int id)
    {
        return await _context.Instructeurs
            .Include(i => i.Leerlingen)
            .Include(i => i.InstructeurVoertuigen!)
                .ThenInclude(iv => iv.Voertuig)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<int> CountLeerlingenAsync(int id)
    {
        return await _context.Leerlingen.CountAsync(l => l.InstructeurId == id);
    }
}
