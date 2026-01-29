namespace ApiAlunos.Infrastructure.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id);

        Task<bool> ExistsAsync(Guid id);

        Task RemoveAsync(Guid id);
        Task UpdateAsync(Guid id, T entity);
        void Add(T entity);
    }
}
