using ExamenRijschool.Models;

namespace ExamenRijschool.Repositories;

public interface IGenericRepository<TEntity> where TEntity : class, IModel
{
    // C - Create
    void Add(TEntity entity);

    // R - Read
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity?> GetByIdAsync(int id);

    // U - Update
    void Update(TEntity entity);

    // D - Delete
    void Delete(TEntity entity);

    // bestaat er een rij met dit Id?
    Task<bool> ExistsAsync(int id);

    // alle Id's die er zijn
    Task<int[]> GetExistingIdsAsync();
}
