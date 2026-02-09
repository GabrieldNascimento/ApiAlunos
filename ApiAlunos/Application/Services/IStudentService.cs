using ApiAlunos.Application.DTOs.Students;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Models.Enums;

namespace ApiAlunos.Application.Services
{
    public interface IStudentService
    {

        // Queries with pagination
        Task<PagedResult<StudentResponse>> GetAllAsync(PageRequest pagination);
        Task<PagedResult<StudentResponse>> GetByCourseAsync(Course course, PageRequest pagination);
        Task<PagedResult<StudentResponse>> GetByAgeAsync(int age, PageRequest pagination);

        // Query by unique identifier
        Task<StudentResponse?> GetByNameAsync(string name);
        Task<StudentResponse?> GetByIdAsync(Guid id);
        
        // Business operations
        Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request, Course course);
        Task<StudentResponse> PatchStudentAsync(Guid id, PatchStudentRequest request);
        Task<StudentResponse> ChangeStudentCourseAsync(Guid id, Course newCourse);
        Task<bool> RemoveEntityAsync(Guid id);
    }
}
