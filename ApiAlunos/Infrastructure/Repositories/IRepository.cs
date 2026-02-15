namespace ApiAlunos.Infrastructure.Repositories
{
    /// <summary>
    /// Defines generic data access operations for an entity.
    /// </summary>
    /// <typeparam name="T">Entity type.</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Retrieves an entity by its unique identifier.
        /// </summary>
        /// <param name="id">Entity unique identifier.</param>
        /// <returns>The entity if found; otherwise, null.</returns>
        Task<T?> GetByIdAsync(Guid id);

        /// <summary>
        /// Determines whether an entity exists.
        /// </summary>
        /// <param name="id">Entity unique identifier.</param>
        /// <returns>True if the entity exists; otherwise, false.</returns>
        Task<bool> ExistsAsync(Guid id);

        /// <summary>
        /// Removes an entity by its unique identifier.
        /// </summary>
        /// <param name="id">Entity unique identifier.</param>
        Task RemoveAsync(Guid id);

        /// <summary>
        /// Updates an existing entity.
        /// </summary>
        /// <param name="id">Entity unique identifier.</param>
        /// <param name="entity">Updated entity instance.</param>
        Task UpdateAsync(Guid id, T entity);

        /// <summary>
        /// Adds a new entity to the data store.
        /// </summary>
        /// <param name="entity">Entity instance to add.</param>
        void Add(T entity);
    }

}
