using Microsoft.EntityFrameworkCore;
using ExamenRijschool.Data;
using ExamenRijschool.Models;

namespace ExamenRijschool.Repositories;

public class VoertuigRepository : GenericRepository<Voertuig>, IVoertuigRepository
{
    public VoertuigRepository(RijschoolContext context) : base(context)
    {
    }

    public async Task<bool> WordtGebruiktAsync(int id)
    {
        return await _context.InstructeurVoertuigen.AnyAsync(iv => iv.VoertuigId == id);
    }
}
