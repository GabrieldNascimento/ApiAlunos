using ApiAlunos.Context;

namespace ApiAlunos.Infrastructure.UnitOfWork{
     public class UnitOfWork : IUnitOfWork{
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<bool> CommitAsync()
        {
            var affectedRows = await _context.SaveChangesAsync();
            return affectedRows > 0;

        }

        public void Dispose()
        {
            _context.Dispose();
        }
     }
}