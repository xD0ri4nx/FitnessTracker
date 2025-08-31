/*
namespace FitnessTracker.Repositories
{
    /// <summary>
    /// Generic repository interface for managing entities
    /// </summary>
    /// <typeparam name="T">The type of entity to manage</typeparam>
    /// <typeparam name="TId">The type of the entity's ID (int or string)</typeparam>
    public interface IRepository<T, TId> where T : class
    {
        /// <summary>
        /// Retrieves all entities
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Retrieves an entity by its ID
        /// </summary>
        Task<T> GetByIdAsync(TId id);

        /// <summary>
        /// Adds a new entity
        /// </summary>
        Task AddAsync(T entity);

        /// <summary>
        /// Updates an existing entity
        /// </summary>
        Task UpdateAsync(T entity);

        /// <summary>
        /// Deletes an entity by its ID
        /// </summary>
        Task DeleteAsync(TId id);
    }

    /// <summary>
    /// Repository interface for entities with integer IDs
    /// </summary>
    public interface IRepository<T> : IRepository<T, int> where T : class
    {
    }
}
*/