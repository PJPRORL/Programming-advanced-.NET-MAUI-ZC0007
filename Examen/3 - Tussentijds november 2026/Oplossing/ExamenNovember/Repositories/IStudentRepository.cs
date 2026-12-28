using ExamenNovember.Models;

namespace ExamenNovember.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<Student> CreateAsync(Student student);
    Task UpdateAsync(int id, Student student);
    Task DeleteAsync(int id);
    Task<List<Student>> GetByNaamAsync(string naam);
}
