namespace ApiAlunos.Infrastructure.UnitOfWork
{
    /// <summary>
    /// Defines a unit of work that coordinates transactions
    /// and ensures that changes are committed as a single operation.
    /// </summary>
    /// <remarks>
    /// Implements the Unit of Work pattern to manage
    /// transactional consistency across multiple repositories.
    /// </remarks>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Persists all pending changes to the data store.
        /// </summary>
        /// <returns>
        /// True if at least one change was successfully committed;
        /// otherwise, false.
        /// </returns>
        Task<bool> CommitAsync();
    }

}
