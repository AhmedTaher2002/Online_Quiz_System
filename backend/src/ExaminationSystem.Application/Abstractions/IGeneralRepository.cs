using ExaminationSystem.Domain;
using System.Linq.Expressions;

namespace ExaminationSystem.Application.Abstractions
{
    /// <summary>
    /// The persistence operations every soft-deletable entity supports.
    /// </summary>
    public interface IGeneralRepository<T> where T : BaseModel
    {
        IQueryable<T> GetAll();

        IQueryable<T> GetByID(int id);

        IQueryable<T> Get(Expression<Func<T, bool>> expression);

        Task<T?> GetByIDWithTracking(int id);

        Task AddAsync(T entity);

        Task UpdateAsync(T entity);

        Task SoftDeleteAsync(int id);

        Task HardDeleteAsync(int id);

        Task<List<T>> GetAllSoftDeleted();

        Task<T?> ReturnSoftDeletedObject(int id);

        Task<T?> GetSoftDeletedObject(int id);

        bool IsExists(int id);
    }
}
