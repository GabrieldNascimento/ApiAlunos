using ApiAlunos.Application.Commom;
using ApiAlunos.Context;
using ApiAlunos.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiAlunos.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : Entity
    {
        protected readonly AppDbContext _context;

        public Repository(AppDbContext context) {
            _context = context;
        }

        public void Add(T entity) {
            Guard.AgainstNull(entity);
            _context.Set<T>().Add(entity);
        }

        public async Task<bool> ExistsAsync(Guid id) {
            return await _context.Set<T>().AnyAsync(e => e.Id == id);
        }


        public async Task<T?> GetByIdAsync(Guid id) {
            var entity = Guard.AgainstNull(
                await _context.Set<T>().FindAsync(id)
            );
            return entity;
        }

        public async Task RemoveAsync(Guid id) {
            var entity = Guard.AgainstNull(
                await _context.Set<T>().FindAsync(id)
            );

            _context.Remove(entity);
        }

        public async Task UpdateAsync(Guid id, T entity)
        {
            Guard.AgainstNull(entity);

            var trackedEntity = Guard.AgainstNull(
                await _context.Set<T>().FindAsync(id)
            );
            //Só marca como modified o que mudou, não a entidade inteira, como seria no código abaixo(comentado)
            _context.Entry(trackedEntity).CurrentValues.SetValues(entity);
            // _context.Entry(trackedEntity).State = EntityState.Modified;
        }

        
    }
}
