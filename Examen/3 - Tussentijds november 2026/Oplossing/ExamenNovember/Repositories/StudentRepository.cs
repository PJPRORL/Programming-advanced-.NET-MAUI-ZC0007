using Microsoft.EntityFrameworkCore;
using ExamenNovember.Data;
using ExamenNovember.Models;

namespace ExamenNovember.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly SchoolContext _context;

    public StudentRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<List<Student>> GetAllAsync()
    {
        return await _context.Studenten
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _context.Studenten.FindAsync(id);
    }

    public async Task<Student> CreateAsync(Student student)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        student.Id = 0;

        _context.Studenten.Add(student);
        await _context.SaveChangesAsync();

        return student;
    }

    public async Task UpdateAsync(int id, Student student)
    {
        Student? bestaand = await _context.Studenten.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = student.Naam;
        bestaand.Voornaam = student.Voornaam;
        bestaand.Email = student.Email;
        bestaand.Geboortedatum = student.Geboortedatum;
        bestaand.KlasId = student.KlasId;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Student? bestaand = await _context.Studenten.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Studenten.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Student>> GetByNaamAsync(string naam)
    {
        return await _context.Studenten
            .Where(x => x.Naam.ToLower() == naam.ToLower())
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}
