using ApiAlunos.Application.Commom;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Context;
using ApiAlunos.Models.Entities;
using ApiAlunos.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ApiAlunos.Infrastructure.Repositories
{
    public class StudentRepository : Repository<Student>, IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExistsAsync(Guid id) =>
            await _context.Students.AnyAsync(x => x.Id == id);

        public async Task<PagedResult<Student>> GetAllAsync(PageRequest pagination) {
            var query = _context.Students.AsNoTracking().OrderBy(s => s.Name);
            return await PaginateAsync(query, pagination);
        }

        public async Task<PagedResult<Student>> GetByAgeAsync(int age, PageRequest pagination) {
            var today = DateTime.Today;
            var maxBirthDate = today.AddYears(-age);
            var minBirthDate = today.AddYears(-(age + 1)).AddDays(1);

            var query = _context.Students
                .AsNoTracking()
                .Where(s => s.DateOfBirth >= minBirthDate && s.DateOfBirth <= maxBirthDate)
                .OrderBy(s => s.DateOfBirth);

            return await PaginateAsync(query, pagination);
        }

        public async Task<PagedResult<Student>> GetByCourseAsync(Course course, PageRequest pagination) {
            var query = _context.Students
                .AsNoTracking()
                .Where(s => s.StudentCourse == course)
                .OrderBy(s => s.Name);

            return await PaginateAsync(query, pagination);
        }

        public async Task<Student?> GetByNameAsync(string name) =>
            Guard.AgainstNull(await _context.Students.FirstOrDefaultAsync(s => s.Name == name));

        public async Task<bool> NameExistsAsync(string name) =>
            await _context.Students.AnyAsync(s => s.Name == name);

        // Auxiliar de paginação
        private async Task<PagedResult<Student>> PaginateAsync(IQueryable<Student> query, PageRequest pagination) {
            var totalItems = await query.CountAsync();

            var items = await query
                .Skip(pagination.Offset)
                .Take(pagination.PageSize)
                .ToListAsync();

            return PagedResult<Student>.Create(
                items,
                pagination.Page,
                pagination.PageSize,
                totalItems
            );
        }
    }
}