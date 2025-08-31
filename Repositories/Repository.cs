using FitnessTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Repositories
{
    /// <summary>
    /// Generic repository implementation for managing entities
    /// </summary>
    /// <typeparam name="T">The type of entity to manage</typeparam>
    /// <typeparam name="TId">The type of the entity's ID (int or string)</typeparam>
    public class Repository<T, TId> : IRepository<T, TId> where T : class
    {
        protected readonly ApplicationDbContext _context;
        private readonly DbSet<T> _entities;

        public Repository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _entities = context.Set<T>();
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _entities.ToListAsync();
        }

        public virtual async Task<T> GetByIdAsync(TId id)
        {
            return await _entities.FindAsync(id);
        }

        public virtual async Task AddAsync(T entity)
        {
            await _entities.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task UpdateAsync(T entity)
        {
            _entities.Update(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(TId id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _entities.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }

    /// <summary>
    /// Repository implementation for entities with integer IDs
    /// </summary>
    public class Repository<T> : Repository<T, int>, IRepository<T> where T : class
    {
        public Repository(ApplicationDbContext context) : base(context)
        {
        }
    }
}