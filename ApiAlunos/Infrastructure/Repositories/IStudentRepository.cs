using ApiAlunos.Application.Pagination;
using ApiAlunos.Models.Entities;
using ApiAlunos.Models.Enums;

namespace ApiAlunos.Infrastructure.Repositories
{
    public interface IStudentRepository : IRepository<Student>
    {
        Task<Student?> GetByNameAsync(string name);

        Task<bool> NameExistsAsync(string name);

        Task<PagedResult<Student>> GetAllAsync(
           PageRequest pagination);

        Task<PagedResult<Student>> GetByAgeAsync(int age, PageRequest pagination);

        Task<PagedResult<Student>> GetByCourseAsync(Course course, PageRequest pagination);

    }
}
