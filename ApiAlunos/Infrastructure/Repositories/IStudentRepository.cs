using ApiAlunos.Application.Pagination;
using ApiAlunos.Models.Entities;
using ApiAlunos.Models.Enums;

namespace ApiAlunos.Infrastructure.Repositories
{
    /// <summary>
    /// Provides data access operations specific to students.
    /// </summary>
    public interface IStudentRepository : IRepository<Student>
    {
        /// <summary>
        /// Retrieves a student by name.
        /// </summary>
        /// <param name="name">Student name.</param>
        /// <returns>The student if found; otherwise, null.</returns>
        Task<Student?> GetByNameAsync(string name);

        /// <summary>
        /// Determines whether a student with the specified name exists.
        /// </summary>
        /// <param name="name">Student name.</param>
        /// <returns>True if a student with the name exists; otherwise, false.</returns>
        Task<bool> NameExistsAsync(string name);

        /// <summary>
        /// Retrieves all students using pagination.
        /// </summary>
        /// <param name="pagination">Pagination parameters.</param>
        /// <returns>A paginated list of students.</returns>
        Task<PagedResult<Student>> GetAllAsync(PageRequest pagination);

        /// <summary>
        /// Retrieves students filtered by age using pagination.
        /// </summary>
        /// <param name="age">Student age.</param>
        /// <param name="pagination">Pagination parameters.</param>
        /// <returns>A paginated list of students matching the age.</returns>
        Task<PagedResult<Student>> GetByAgeAsync(int age, PageRequest pagination);

        /// <summary>
        /// Retrieves students filtered by course using pagination.
        /// </summary>
        /// <param name="course">Course filter.</param>
        /// <param name="pagination">Pagination parameters.</param>
        /// <returns>A paginated list of students enrolled in the specified course.</returns>
        Task<PagedResult<Student>> GetByCourseAsync(Course course, PageRequest pagination);
    }

}
