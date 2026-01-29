using ApiAlunos.Application.DTOs;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Models.Enums;

namespace ApiAlunos.Application.Services
{
    public interface IStudentService
    {
        // Checks
        Task<bool> ExistsAsync(Guid id);
        Task<bool> NameExistsAsync(string name);

        // Queries with pagination
        Task<PagedResult<StudentResponse>> GetAllAsync(PageRequest pagination);
        Task<PagedResult<StudentResponse>> GetByCourseAsync(Course course, PageRequest pagination);
        Task<PagedResult<StudentResponse>> GetByAgeAsync(int age, PageRequest pagination);

        // Query by unique identifier
        Task<StudentResponse?> GetByNameAsync(string name);

        // Business operations
        Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request, Course course);
        Task<StudentResponse> UpdateStudentAsync(Guid id, UpdateStudentRequest request);
        Task<StudentResponse> ChangeStudentCourseAsync(Guid id, Course newCourse);
    }


}
