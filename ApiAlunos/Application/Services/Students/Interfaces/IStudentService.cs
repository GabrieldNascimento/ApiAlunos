using ApiAlunos.Application.DTOs.Students;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Exceptions.InvalidUse;
using ApiAlunos.Models.Enums;

namespace ApiAlunos.Application.Services.Students.Interfaces
{
    /// <summary>
    /// Defines business operations related to student management,
    /// including queries, pagination, and domain operations.
    /// </summary>
    public interface IStudentService
    {
        // Queries with pagination

        /// <summary>
        /// Retrieves all students using pagination parameters.
        /// </summary>
        /// <param name="pagination">Pagination configuration including page number and page size.</param>
        /// <returns>
        /// A paginated result containing a collection of <see cref="StudentResponse"/>.
        /// </returns>
        Task<PagedResult<StudentResponse>> GetAllAsync(PageRequest pagination);

        /// <summary>
        /// Retrieves students filtered by course using pagination parameters.
        /// </summary>
        /// <param name="course">The course used to filter students.</param>
        /// <param name="pagination">Pagination configuration including page number and page size.</param>
        /// <returns>
        /// A paginated result containing students enrolled in the specified course.
        /// </returns>
        /// <exception cref="InvalidStudentCourseException">
        /// Thrown when the specified course is invalid.
        /// </exception>
        Task<PagedResult<StudentResponse>> GetByCourseAsync(Course course, PageRequest pagination);

        /// <summary>
        /// Retrieves students filtered by age using pagination parameters.
        /// </summary>
        /// <param name="age">The age used to filter students. Must be between 0 and 130.</param>
        /// <param name="pagination">Pagination configuration including page number and page size.</param>
        /// <returns>
        /// A paginated result containing students with the specified age.
        /// </returns>
        /// <exception cref="InvalidStudentDateOfBirthException">
        /// Thrown when the provided age is outside the valid range.
        /// </exception>
        Task<PagedResult<StudentResponse>> GetByAgeAsync(int age, PageRequest pagination);

        // Query by unique identifier

        /// <summary>
        /// Retrieves a student by their unique name.
        /// </summary>
        /// <param name="name">The student's unique name.</param>
        /// <returns>
        /// The corresponding <see cref="StudentResponse"/> if found; otherwise, null.
        /// </returns>
        Task<StudentResponse?> GetByNameAsync(string name);

        /// <summary>
        /// Retrieves a student by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the student.</param>
        /// <returns>
        /// The corresponding <see cref="StudentResponse"/> if found; otherwise, null.
        /// </returns>
        Task<StudentResponse?> GetByIdAsync(Guid id);

        // Business operations

        /// <summary>
        /// Creates a new student in the system.
        /// </summary>
        /// <param name="request">The data required to create the student.</param>
        /// <param name="course">The course in which the student will be enrolled.</param>
        /// <returns>The created student representation.</returns>
        /// <exception cref="InvalidStudentNameException">
        /// Thrown when a student with the same name already exists.
        /// </exception>
        /// <exception cref="InvalidStudentCourseException">
        /// Thrown when the specified course is invalid.
        /// </exception>
        Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request, Course course);

        /// <summary>
        /// Applies partial updates to an existing student.
        /// </summary>
        /// <param name="id">The unique identifier of the student.</param>
        /// <param name="request">The partial update data.</param>
        /// <returns>The updated student representation.</returns>
        /// <exception cref="StudentNotFoundException">
        /// Thrown when the student does not exist.
        /// </exception>
        Task<StudentResponse> PatchStudentAsync(Guid id, PatchStudentRequest request);

        /// <summary>
        /// Changes the course of an existing student.
        /// </summary>
        /// <param name="id">The unique identifier of the student.</param>
        /// <param name="newCourse">The new course to assign.</param>
        /// <returns>The updated student representation.</returns>
        /// <exception cref="StudentNotFoundException">
        /// Thrown when the student does not exist.
        /// </exception>
        /// <exception cref="InvalidStudentCourseException">
        /// Thrown when the specified course is invalid.
        /// </exception>
        Task<StudentResponse> ChangeStudentCourseAsync(Guid id, Course newCourse);

        /// <summary>
        /// Removes a student entity from the system.
        /// </summary>
        /// <param name="id">The unique identifier of the student to remove.</param>
        /// <returns>
        /// True if the entity was successfully removed; otherwise, false.
        /// </returns>
        Task<bool> RemoveEntityAsync(Guid id);
    }
}
