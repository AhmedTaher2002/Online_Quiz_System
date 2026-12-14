using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Domain;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ExaminationSystem.Infrastructure.Repositories
{
    /// <summary>
    /// Shared persistence for the soft-deletable entities of the domain.
    /// The <see cref="Context"/> is injected so that every repository in a request
    /// shares the same unit of work instead of creating its own connection.
    /// </summary>
    public class GeneralRepository<T> : IGeneralRepository<T> where T : BaseModel
    {
        protected readonly Context _context;
        private readonly DbSet<T> _dbSet;

        public GeneralRepository(Context context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        public IQueryable<T> GetAll()
        {
            return _dbSet.Where(x => !x.IsDeleted);
        }

        public IQueryable<T> GetByID(int id)
        {
            return _dbSet.Where(x => x.ID == id);
        }

        public IQueryable<T> Get(Expression<Func<T, bool>> expression)
        {
            return GetAll().Where(expression);
        }

        public Task<T?> GetByIDWithTracking(int id)
        {
            return _dbSet.AsTracking().FirstOrDefaultAsync(x => x.ID == id);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            var entity = await GetByIDWithTracking(id);
            if (entity is null)
            {
                return;
            }

            entity.IsDeleted = true;
            entity.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();
        }

        public async Task HardDeleteAsync(int id)
        {
            var entity = await GetByIDWithTracking(id);
            if (entity is null)
            {
                return;
            }

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public Task<List<T>> GetAllSoftDeleted()
        {
            return _dbSet.Where(x => x.IsDeleted).ToListAsync();
        }

        public async Task<T?> ReturnSoftDeletedObject(int id)
        {
            var entity = await GetSoftDeletedObject(id);
            if (entity is null)
            {
                return null;
            }

            entity.IsDeleted = false;
            entity.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return entity;
        }

        public Task<T?> GetSoftDeletedObject(int id)
        {
            return _dbSet.AsTracking().FirstOrDefaultAsync(x => x.ID == id && x.IsDeleted);
        }

        public bool IsExists(int id)
        {
            return _dbSet.Any(x => x.ID == id && !x.IsDeleted);
        }
    }
}
